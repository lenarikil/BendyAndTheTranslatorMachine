using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000129 RID: 297
	public sealed class CallResult<T> : IDisposable
	{
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600069E RID: 1694 RVA: 0x0000830C File Offset: 0x0000650C
		// (remove) Token: 0x0600069F RID: 1695 RVA: 0x00008344 File Offset: 0x00006544
		private event CallResult<T>.APIDispatchDelegate m_Func;

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x00008379 File Offset: 0x00006579
		public SteamAPICall_t Handle
		{
			get
			{
				return this.m_hAPICall;
			}
		}

		// Token: 0x060006A1 RID: 1697 RVA: 0x00008381 File Offset: 0x00006581
		public static CallResult<T> Create(CallResult<T>.APIDispatchDelegate func = null)
		{
			return new CallResult<T>(func);
		}

		// Token: 0x060006A2 RID: 1698 RVA: 0x00008389 File Offset: 0x00006589
		public CallResult(CallResult<T>.APIDispatchDelegate func = null)
		{
			this.m_Func = func;
			this.BuildCCallbackBase();
		}

		// Token: 0x060006A3 RID: 1699 RVA: 0x000083CC File Offset: 0x000065CC
		~CallResult()
		{
			this.Dispose();
		}

		// Token: 0x060006A4 RID: 1700 RVA: 0x000083F8 File Offset: 0x000065F8
		public void Dispose()
		{
			if (this.m_bDisposed)
			{
				return;
			}
			GC.SuppressFinalize(this);
			this.Cancel();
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

		// Token: 0x060006A5 RID: 1701 RVA: 0x00008458 File Offset: 0x00006658
		public void Set(SteamAPICall_t hAPICall, CallResult<T>.APIDispatchDelegate func = null)
		{
			if (func != null)
			{
				this.m_Func = func;
			}
			if (this.m_Func == null)
			{
				throw new Exception("CallResult function was null, you must either set it in the CallResult Constructor or in Set()");
			}
			if (this.m_hAPICall != SteamAPICall_t.Invalid)
			{
				NativeMethods.SteamAPI_UnregisterCallResult(this.m_pCCallbackBase.AddrOfPinnedObject(), (ulong)this.m_hAPICall);
			}
			this.m_hAPICall = hAPICall;
			if (hAPICall != SteamAPICall_t.Invalid)
			{
				NativeMethods.SteamAPI_RegisterCallResult(this.m_pCCallbackBase.AddrOfPinnedObject(), (ulong)hAPICall);
			}
		}

		// Token: 0x060006A6 RID: 1702 RVA: 0x000084D9 File Offset: 0x000066D9
		public bool IsActive()
		{
			return this.m_hAPICall != SteamAPICall_t.Invalid;
		}

		// Token: 0x060006A7 RID: 1703 RVA: 0x000084EB File Offset: 0x000066EB
		public void Cancel()
		{
			if (this.m_hAPICall != SteamAPICall_t.Invalid)
			{
				NativeMethods.SteamAPI_UnregisterCallResult(this.m_pCCallbackBase.AddrOfPinnedObject(), (ulong)this.m_hAPICall);
				this.m_hAPICall = SteamAPICall_t.Invalid;
			}
		}

		// Token: 0x060006A8 RID: 1704 RVA: 0x00008525 File Offset: 0x00006725
		public void SetGameserverFlag()
		{
			CCallbackBase ccallbackBase = this.m_CCallbackBase;
			ccallbackBase.m_nCallbackFlags |= 2;
		}

		// Token: 0x060006A9 RID: 1705 RVA: 0x0000853C File Offset: 0x0000673C
		private void OnRunCallback(IntPtr thisptr, IntPtr pvParam)
		{
			this.m_hAPICall = SteamAPICall_t.Invalid;
			try
			{
				this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))), false);
			}
			catch (Exception ex)
			{
				CallbackDispatcher.ExceptionHandler(ex);
			}
		}

		// Token: 0x060006AA RID: 1706 RVA: 0x00008590 File Offset: 0x00006790
		private void OnRunCallResult(IntPtr thisptr, IntPtr pvParam, bool bFailed, ulong hSteamAPICall_)
		{
			if ((SteamAPICall_t)hSteamAPICall_ == this.m_hAPICall)
			{
				this.m_hAPICall = SteamAPICall_t.Invalid;
				try
				{
					this.m_Func((T)((object)Marshal.PtrToStructure(pvParam, typeof(T))), bFailed);
				}
				catch (Exception ex)
				{
					CallbackDispatcher.ExceptionHandler(ex);
				}
			}
		}

		// Token: 0x060006AB RID: 1707 RVA: 0x000085F8 File Offset: 0x000067F8
		private int OnGetCallbackSizeBytes(IntPtr thisptr)
		{
			return this.m_size;
		}

		// Token: 0x060006AC RID: 1708 RVA: 0x00008600 File Offset: 0x00006800
		private void BuildCCallbackBase()
		{
			this.VTable = new CCallbackBaseVTable
			{
				m_RunCallback = new CCallbackBaseVTable.RunCBDel(this.OnRunCallback),
				m_RunCallResult = new CCallbackBaseVTable.RunCRDel(this.OnRunCallResult),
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

		// Token: 0x0400072C RID: 1836
		private CCallbackBaseVTable VTable;

		// Token: 0x0400072D RID: 1837
		private IntPtr m_pVTable = IntPtr.Zero;

		// Token: 0x0400072E RID: 1838
		private CCallbackBase m_CCallbackBase;

		// Token: 0x0400072F RID: 1839
		private GCHandle m_pCCallbackBase;

		// Token: 0x04000731 RID: 1841
		private SteamAPICall_t m_hAPICall = SteamAPICall_t.Invalid;

		// Token: 0x04000732 RID: 1842
		private readonly int m_size = Marshal.SizeOf(typeof(T));

		// Token: 0x04000733 RID: 1843
		private bool m_bDisposed;

		// Token: 0x02000164 RID: 356
		// (Invoke) Token: 0x060008BA RID: 2234
		public delegate void APIDispatchDelegate(T param, bool bIOFailure);
	}
}
