using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000132 RID: 306
	public class ISteamMatchmakingPingResponse
	{
		// Token: 0x060006C4 RID: 1732 RVA: 0x00008A50 File Offset: 0x00006C50
		public ISteamMatchmakingPingResponse(ISteamMatchmakingPingResponse.ServerResponded onServerResponded, ISteamMatchmakingPingResponse.ServerFailedToRespond onServerFailedToRespond)
		{
			if (onServerResponded == null || onServerFailedToRespond == null)
			{
				throw new ArgumentNullException();
			}
			this.m_ServerResponded = onServerResponded;
			this.m_ServerFailedToRespond = onServerFailedToRespond;
			this.m_VTable = new ISteamMatchmakingPingResponse.VTable
			{
				m_VTServerResponded = new ISteamMatchmakingPingResponse.InternalServerResponded(this.InternalOnServerResponded),
				m_VTServerFailedToRespond = new ISteamMatchmakingPingResponse.InternalServerFailedToRespond(this.InternalOnServerFailedToRespond)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingPingResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingPingResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060006C5 RID: 1733 RVA: 0x00008AF0 File Offset: 0x00006CF0
		~ISteamMatchmakingPingResponse()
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

		// Token: 0x060006C6 RID: 1734 RVA: 0x00008B4C File Offset: 0x00006D4C
		private void InternalOnServerResponded(IntPtr thisptr, gameserveritem_t server)
		{
			this.m_ServerResponded(server);
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00008B5A File Offset: 0x00006D5A
		private void InternalOnServerFailedToRespond(IntPtr thisptr)
		{
			this.m_ServerFailedToRespond();
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00008B67 File Offset: 0x00006D67
		public static explicit operator IntPtr(ISteamMatchmakingPingResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x04000746 RID: 1862
		private ISteamMatchmakingPingResponse.VTable m_VTable;

		// Token: 0x04000747 RID: 1863
		private IntPtr m_pVTable;

		// Token: 0x04000748 RID: 1864
		private GCHandle m_pGCHandle;

		// Token: 0x04000749 RID: 1865
		private ISteamMatchmakingPingResponse.ServerResponded m_ServerResponded;

		// Token: 0x0400074A RID: 1866
		private ISteamMatchmakingPingResponse.ServerFailedToRespond m_ServerFailedToRespond;

		// Token: 0x02000171 RID: 369
		// (Invoke) Token: 0x060008E8 RID: 2280
		public delegate void ServerResponded(gameserveritem_t server);

		// Token: 0x02000172 RID: 370
		// (Invoke) Token: 0x060008EC RID: 2284
		public delegate void ServerFailedToRespond();

		// Token: 0x02000173 RID: 371
		// (Invoke) Token: 0x060008F0 RID: 2288
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerResponded(IntPtr thisptr, gameserveritem_t server);

		// Token: 0x02000174 RID: 372
		// (Invoke) Token: 0x060008F4 RID: 2292
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		private delegate void InternalServerFailedToRespond(IntPtr thisptr);

		// Token: 0x02000175 RID: 373
		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			// Token: 0x040007BC RID: 1980
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPingResponse.InternalServerResponded m_VTServerResponded;

			// Token: 0x040007BD RID: 1981
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPingResponse.InternalServerFailedToRespond m_VTServerFailedToRespond;
		}
	}
}
