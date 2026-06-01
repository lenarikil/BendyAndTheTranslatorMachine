using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000128 RID: 296
	public sealed class Callback<T> : IDisposable
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000690 RID: 1680 RVA: 0x00007FDC File Offset: 0x000061DC
		// (remove) Token: 0x06000691 RID: 1681 RVA: 0x00008014 File Offset: 0x00006214
		private event Callback<T>.DispatchDelegate m_Func;

		// Token: 0x06000692 RID: 1682 RVA: 0x00008049 File Offset: 0x00006249
		public static Callback<T> Create(Callback<T>.DispatchDelegate func)
		{
			return new Callback<T>(func, false);
		}

		// Token: 0x06000693 RID: 1683 RVA: 0x00008052 File Offset: 0x00006252
		public static Callback<T> CreateGameServer(Callback<T>.DispatchDelegate func)
		{
			return new Callback<T>(func, true);
		}

		// Token: 0x06000694 RID: 1684 RVA: 0x0000805B File Offset: 0x0000625B
		public Callback(Callback<T>.DispatchDelegate func, bool bGameServer = false)
		{
			this.m_bGameServer = bGameServer;
			this.BuildCCallbackBase();
			this.Register(func);
		}

		// Token: 0x06000695 RID: 1685 RVA: 0x00008098 File Offset: 0x00006298
		~Callback()
		{
			this.Dispose();
		}

		// Token: 0x06000696 RID: 1686 RVA: 0x000080C4 File Offset: 0x000062C4
		public void Dispose()
		{
			if (this.m_bDisposed)
			{
				return;
			}
			GC.SuppressFinalize(this);
			this.Unregister();
			if (this.m_pVTable != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pVTable);
			}
			if (this.m_pCCallbackBase.IsAllocated)
			{
				this.m_pCCallbackBase.Free();
			}
			this.m_bDisposed = true;
		}

		// Token: 0x06000697 RID: 1687 RVA: 0x00008124 File Offset: 0x00006324
		public void Register(Callback<T>.DispatchDelegate func)
		{
			if (func == null)
			{
				throw new Exception("Callback function must not be null.");
			}
			if ((this.m_CCallbackBase.m_nCallbackFlags & 1) == 1)
			{
				this.Unregister();
			}
			if (this.m_bGameServer)
			{
				this.SetGameserverFlag();
			}
			this.m_Func = func;
			NativeMethods.SteamAPI_RegisterCallback(this.m_pCCallbackBase.AddrOfPinnedObject(), CallbackIdentities.GetCallbackIdentity(typeof(T)));
		}

		// Token: 0x06000698 RID: 1688 RVA: 0x00008189 File Offset: 0x00006389
		public void Unregister()
		{
			NativeMethods.SteamAPI_UnregisterCallback(this.m_pCCallbackBase.AddrOfPinnedObject());
		}

		// Token: 0x06000699 RID: 1689 RVA: 0x0000819B File Offset: 0x0000639B
		public void SetGameserverFlag()
		{
			CCallbackBase ccallbackBase = this.m_CCallbackBase;
			ccallbackBase.m_nCallbackFlags |= 2;
		}

		// Token: 0x0600069A RID: 1690 RVA: 0x000081B4 File Offset: 0x000063B4
		private void OnRunCallback(IntPtr thisptr, IntPtr pvParam)
		{
			try
			{
				this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))));
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x0600069B RID: 1691 RVA: 0x000081FC File Offset: 0x000063FC
		private void OnRunCallResult(IntPtr thisptr, IntPtr pvParam, bool bFailed, ulong hSteamAPICall)
		{
			try
			{
				this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))));
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x0600069C RID: 1692 RVA: 0x00008244 File Offset: 0x00006444
		private int OnGetCallbackSizeBytes(IntPtr thisptr)
		{
			return this.m_size;
		}

		// Token: 0x0600069D RID: 1693 RVA: 0x0000824C File Offset: 0x0000644C
		private void BuildCCallbackBase()
		{
			this.VTable = new CCallbackBaseVTable
			{
				m_RunCallResult = new CCallbackBaseVTable.RunCRDel(this.OnRunCallResult),
				m_RunCallback = new CCallbackBaseVTable.RunCBDel(this.OnRunCallback),
				m_GetCallbackSizeBytes = new CCallbackBaseVTable.GetCallbackSizeBytesDel(this.OnGetCallbackSizeBytes)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(CCallbackBaseVTable)));
			Marshal.StructureToPtr<CCallbackBaseVTable>(this.VTable, this.m_pVTable, false);
			this.m_CCallbackBase = new CCallbackBase
			{
				m_vfptr = this.m_pVTable,
				m_nCallbackFlags = 0,
				m_iCallback = CallbackIdentities.GetCallbackIdentity(typeof(T))
			};
			this.m_pCCallbackBase = GCHandle.Alloc(this.m_CCallbackBase, GCHandleType.Pinned);
		}

		// Token: 0x04000724 RID: 1828
		private CCallbackBaseVTable VTable;

		// Token: 0x04000725 RID: 1829
		private IntPtr m_pVTable = IntPtr.Zero;

		// Token: 0x04000726 RID: 1830
		private CCallbackBase m_CCallbackBase;

		// Token: 0x04000727 RID: 1831
		private GCHandle m_pCCallbackBase;

		// Token: 0x04000729 RID: 1833
		private bool m_bGameServer;

		// Token: 0x0400072A RID: 1834
		private readonly int m_size = Marshal.SizeOf(typeof(T));

		// Token: 0x0400072B RID: 1835
		private bool m_bDisposed;

		// Token: 0x02000163 RID: 355
		// (Invoke) Token: 0x060008B6 RID: 2230
		public delegate void DispatchDelegate(T param);
	}
}
