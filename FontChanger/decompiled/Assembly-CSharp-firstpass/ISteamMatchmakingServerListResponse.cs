using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000131 RID: 305
	public class ISteamMatchmakingServerListResponse
	{
		// Token: 0x060006BE RID: 1726 RVA: 0x000088FC File Offset: 0x00006AFC
		public ISteamMatchmakingServerListResponse(ISteamMatchmakingServerListResponse.ServerResponded onServerResponded, ISteamMatchmakingServerListResponse.ServerFailedToRespond onServerFailedToRespond, ISteamMatchmakingServerListResponse.RefreshComplete onRefreshComplete)
		{
			if (onServerResponded == null || onServerFailedToRespond == null || onRefreshComplete == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ServerResponded = onServerResponded;
			this.m_ServerFailedToRespond = onServerFailedToRespond;
			this.m_RefreshComplete = onRefreshComplete;
			this.m_VTable = new ISteamMatchmakingServerListResponse.VTable
			{
				m_VTServerResponded = new ISteamMatchmakingServerListResponse.InternalServerResponded(this.InternalOnServerResponded),
				m_VTServerFailedToRespond = new ISteamMatchmakingServerListResponse.InternalServerFailedToRespond(this.InternalOnServerFailedToRespond),
				m_VTRefreshComplete = new ISteamMatchmakingServerListResponse.InternalRefreshComplete(this.InternalOnRefreshComplete)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingServerListResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingServerListResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000089B8 File Offset: 0x00006BB8
		~ISteamMatchmakingServerListResponse()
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

		// Token: 0x060006C0 RID: 1728 RVA: 0x00008A14 File Offset: 0x00006C14
		private void InternalOnServerResponded(IntPtr thisptr, HServerListRequest hRequest, int iServer)
		{
			this.m_ServerResponded(hRequest, iServer);
		}

		// Token: 0x060006C1 RID: 1729 RVA: 0x00008A23 File Offset: 0x00006C23
		private void InternalOnServerFailedToRespond(IntPtr thisptr, HServerListRequest hRequest, int iServer)
		{
			this.m_ServerFailedToRespond(hRequest, iServer);
		}

		// Token: 0x060006C2 RID: 1730 RVA: 0x00008A32 File Offset: 0x00006C32
		private void InternalOnRefreshComplete(IntPtr thisptr, HServerListRequest hRequest, EMatchMakingServerResponse response)
		{
			this.m_RefreshComplete(hRequest, response);
		}

		// Token: 0x060006C3 RID: 1731 RVA: 0x00008A41 File Offset: 0x00006C41
		public static explicit operator IntPtr(ISteamMatchmakingServerListResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000740 RID: 1856
		private ISteamMatchmakingServerListResponse.VTable m_VTable;

		// Token: 0x04000741 RID: 1857
		private IntPtr m_pVTable;

		// Token: 0x04000742 RID: 1858
		private GCHandle m_pGCHandle;

		// Token: 0x04000743 RID: 1859
		private ISteamMatchmakingServerListResponse.ServerResponded m_ServerResponded;

		// Token: 0x04000744 RID: 1860
		private ISteamMatchmakingServerListResponse.ServerFailedToRespond m_ServerFailedToRespond;

		// Token: 0x04000745 RID: 1861
		private ISteamMatchmakingServerListResponse.RefreshComplete m_RefreshComplete;

		// Token: 0x0200016A RID: 362
		// (Invoke) Token: 0x060008CF RID: 2255
		public delegate void ServerResponded(HServerListRequest hRequest, int iServer);

		// Token: 0x0200016B RID: 363
		// (Invoke) Token: 0x060008D3 RID: 2259
		public delegate void ServerFailedToRespond(HServerListRequest hRequest, int iServer);

		// Token: 0x0200016C RID: 364
		// (Invoke) Token: 0x060008D7 RID: 2263
		public delegate void RefreshComplete(HServerListRequest hRequest, EMatchMakingServerResponse response);

		// Token: 0x0200016D RID: 365
		// (Invoke) Token: 0x060008DB RID: 2267
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerResponded(IntPtr thisptr, HServerListRequest hRequest, int iServer);

		// Token: 0x0200016E RID: 366
		// (Invoke) Token: 0x060008DF RID: 2271
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerFailedToRespond(IntPtr thisptr, HServerListRequest hRequest, int iServer);

		// Token: 0x0200016F RID: 367
		// (Invoke) Token: 0x060008E3 RID: 2275
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalRefreshComplete(IntPtr thisptr, HServerListRequest hRequest, EMatchMakingServerResponse response);

		// Token: 0x02000170 RID: 368
		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			// Token: 0x040007B9 RID: 1977
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalServerResponded m_VTServerResponded;

			// Token: 0x040007BA RID: 1978
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalServerFailedToRespond m_VTServerFailedToRespond;

			// Token: 0x040007BB RID: 1979
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingServerListResponse.InternalRefreshComplete m_VTRefreshComplete;
		}
	}
}
