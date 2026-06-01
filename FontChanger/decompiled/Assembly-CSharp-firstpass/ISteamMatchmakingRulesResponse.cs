using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000134 RID: 308
	public class ISteamMatchmakingRulesResponse
	{
		// Token: 0x060006CF RID: 1743 RVA: 0x00008CCC File Offset: 0x00006ECC
		public ISteamMatchmakingRulesResponse(ISteamMatchmakingRulesResponse.RulesResponded onRulesResponded, ISteamMatchmakingRulesResponse.RulesFailedToRespond onRulesFailedToRespond, ISteamMatchmakingRulesResponse.RulesRefreshComplete onRulesRefreshComplete)
		{
			if (onRulesResponded == null || onRulesFailedToRespond == null || onRulesRefreshComplete == null)
			{
				throw new ArgumentNullException();
			}
			this.m_RulesResponded = onRulesResponded;
			this.m_RulesFailedToRespond = onRulesFailedToRespond;
			this.m_RulesRefreshComplete = onRulesRefreshComplete;
			this.m_VTable = new ISteamMatchmakingRulesResponse.VTable
			{
				m_VTRulesResponded = new ISteamMatchmakingRulesResponse.InternalRulesResponded(this.InternalOnRulesResponded),
				m_VTRulesFailedToRespond = new ISteamMatchmakingRulesResponse.InternalRulesFailedToRespond(this.InternalOnRulesFailedToRespond),
				m_VTRulesRefreshComplete = new ISteamMatchmakingRulesResponse.InternalRulesRefreshComplete(this.InternalOnRulesRefreshComplete)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingRulesResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingRulesResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00008D88 File Offset: 0x00006F88
		~ISteamMatchmakingRulesResponse()
		{
			if (this.m_pVTable != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(this.m_pVTable);
			}
			if (this.m_pGCHandle.IsAllocated)
			{
				this.m_pGCHandle.Free();
			}
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x00008DE4 File Offset: 0x00006FE4
		private void InternalOnRulesResponded(IntPtr thisptr, IntPtr pchRule, IntPtr pchValue)
		{
			this.m_RulesResponded(InteropHelp.PtrToStringUTF8(pchRule), InteropHelp.PtrToStringUTF8(pchValue));
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x00008DFD File Offset: 0x00006FFD
		private void InternalOnRulesFailedToRespond(IntPtr thisptr)
		{
			this.m_RulesFailedToRespond();
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x00008E0A File Offset: 0x0000700A
		private void InternalOnRulesRefreshComplete(IntPtr thisptr)
		{
			this.m_RulesRefreshComplete();
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x00008E17 File Offset: 0x00007017
		public static explicit operator IntPtr(ISteamMatchmakingRulesResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000751 RID: 1873
		private ISteamMatchmakingRulesResponse.VTable m_VTable;

		// Token: 0x04000752 RID: 1874
		private IntPtr m_pVTable;

		// Token: 0x04000753 RID: 1875
		private GCHandle m_pGCHandle;

		// Token: 0x04000754 RID: 1876
		private ISteamMatchmakingRulesResponse.RulesResponded m_RulesResponded;

		// Token: 0x04000755 RID: 1877
		private ISteamMatchmakingRulesResponse.RulesFailedToRespond m_RulesFailedToRespond;

		// Token: 0x04000756 RID: 1878
		private ISteamMatchmakingRulesResponse.RulesRefreshComplete m_RulesRefreshComplete;

		// Token: 0x0200017D RID: 381
		// (Invoke) Token: 0x06000912 RID: 2322
		public delegate void RulesResponded(string pchRule, string pchValue);

		// Token: 0x0200017E RID: 382
		// (Invoke) Token: 0x06000916 RID: 2326
		public delegate void RulesFailedToRespond();

		// Token: 0x0200017F RID: 383
		// (Invoke) Token: 0x0600091A RID: 2330
		public delegate void RulesRefreshComplete();

		// Token: 0x02000180 RID: 384
		// (Invoke) Token: 0x0600091E RID: 2334
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesResponded(IntPtr thisptr, IntPtr pchRule, IntPtr pchValue);

		// Token: 0x02000181 RID: 385
		// (Invoke) Token: 0x06000922 RID: 2338
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesFailedToRespond(IntPtr thisptr);

		// Token: 0x02000182 RID: 386
		// (Invoke) Token: 0x06000926 RID: 2342
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalRulesRefreshComplete(IntPtr thisptr);

		// Token: 0x02000183 RID: 387
		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			// Token: 0x040007C1 RID: 1985
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesResponded m_VTRulesResponded;

			// Token: 0x040007C2 RID: 1986
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesFailedToRespond m_VTRulesFailedToRespond;

			// Token: 0x040007C3 RID: 1987
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingRulesResponse.InternalRulesRefreshComplete m_VTRulesRefreshComplete;
		}
	}
}
