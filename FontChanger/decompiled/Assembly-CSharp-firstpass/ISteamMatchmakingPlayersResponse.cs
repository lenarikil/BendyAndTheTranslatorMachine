using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x02000133 RID: 307
	public class ISteamMatchmakingPlayersResponse
	{
		// Token: 0x060006C9 RID: 1737 RVA: 0x00008B74 File Offset: 0x00006D74
		public ISteamMatchmakingPlayersResponse(ISteamMatchmakingPlayersResponse.AddPlayerToList onAddPlayerToList, ISteamMatchmakingPlayersResponse.PlayersFailedToRespond onPlayersFailedToRespond, ISteamMatchmakingPlayersResponse.PlayersRefreshComplete onPlayersRefreshComplete)
		{
			if (onAddPlayerToList == null || onPlayersFailedToRespond == null || onPlayersRefreshComplete == null)
			{
				throw new ArgumentNullException();
			}
			this.m_AddPlayerToList = onAddPlayerToList;
			this.m_PlayersFailedToRespond = onPlayersFailedToRespond;
			this.m_PlayersRefreshComplete = onPlayersRefreshComplete;
			this.m_VTable = new ISteamMatchmakingPlayersResponse.VTable
			{
				m_VTAddPlayerToList = new ISteamMatchmakingPlayersResponse.InternalAddPlayerToList(this.InternalOnAddPlayerToList),
				m_VTPlayersFailedToRespond = new ISteamMatchmakingPlayersResponse.InternalPlayersFailedToRespond(this.InternalOnPlayersFailedToRespond),
				m_VTPlayersRefreshComplete = new ISteamMatchmakingPlayersResponse.InternalPlayersRefreshComplete(this.InternalOnPlayersRefreshComplete)
			};
			this.m_pVTable = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(ISteamMatchmakingPlayersResponse.VTable)));
			Marshal.StructureToPtr<ISteamMatchmakingPlayersResponse.VTable>(this.m_VTable, this.m_pVTable, false);
			this.m_pGCHandle = GCHandle.Alloc(this.m_pVTable, GCHandleType.Pinned);
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00008C30 File Offset: 0x00006E30
		~ISteamMatchmakingPlayersResponse()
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

		// Token: 0x060006CB RID: 1739 RVA: 0x00008C8C File Offset: 0x00006E8C
		private void InternalOnAddPlayerToList(IntPtr thisptr, IntPtr pchName, int nScore, float flTimePlayed)
		{
			this.m_AddPlayerToList(InteropHelp.PtrToStringUTF8(pchName), nScore, flTimePlayed);
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00008CA2 File Offset: 0x00006EA2
		private void InternalOnPlayersFailedToRespond(IntPtr thisptr)
		{
			this.m_PlayersFailedToRespond();
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00008CAF File Offset: 0x00006EAF
		private void InternalOnPlayersRefreshComplete(IntPtr thisptr)
		{
			this.m_PlayersRefreshComplete();
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00008CBC File Offset: 0x00006EBC
		public static explicit operator IntPtr(ISteamMatchmakingPlayersResponse that)
		{
			return that.m_pGCHandle.AddrOfPinnedObject();
		}

		// Token: 0x0400074B RID: 1867
		private ISteamMatchmakingPlayersResponse.VTable m_VTable;

		// Token: 0x0400074C RID: 1868
		private IntPtr m_pVTable;

		// Token: 0x0400074D RID: 1869
		private GCHandle m_pGCHandle;

		// Token: 0x0400074E RID: 1870
		private ISteamMatchmakingPlayersResponse.AddPlayerToList m_AddPlayerToList;

		// Token: 0x0400074F RID: 1871
		private ISteamMatchmakingPlayersResponse.PlayersFailedToRespond m_PlayersFailedToRespond;

		// Token: 0x04000750 RID: 1872
		private ISteamMatchmakingPlayersResponse.PlayersRefreshComplete m_PlayersRefreshComplete;

		// Token: 0x02000176 RID: 374
		// (Invoke) Token: 0x060008F9 RID: 2297
		public delegate void AddPlayerToList(string pchName, int nScore, float flTimePlayed);

		// Token: 0x02000177 RID: 375
		// (Invoke) Token: 0x060008FD RID: 2301
		public delegate void PlayersFailedToRespond();

		// Token: 0x02000178 RID: 376
		// (Invoke) Token: 0x06000901 RID: 2305
		public delegate void PlayersRefreshComplete();

		// Token: 0x02000179 RID: 377
		// (Invoke) Token: 0x06000905 RID: 2309
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalAddPlayerToList(IntPtr thisptr, IntPtr pchName, int nScore, float flTimePlayed);

		// Token: 0x0200017A RID: 378
		// (Invoke) Token: 0x06000909 RID: 2313
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalPlayersFailedToRespond(IntPtr thisptr);

		// Token: 0x0200017B RID: 379
		// (Invoke) Token: 0x0600090D RID: 2317
		[UnmanagedFunctionPointer(CallingConvention.ThisCall)]
		public delegate void InternalPlayersRefreshComplete(IntPtr thisptr);

		// Token: 0x0200017C RID: 380
		[StructLayout(LayoutKind.Sequential)]
		private class VTable
		{
			// Token: 0x040007BE RID: 1982
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPlayersResponse.InternalAddPlayerToList m_VTAddPlayerToList;

			// Token: 0x040007BF RID: 1983
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPlayersResponse.InternalPlayersFailedToRespond m_VTPlayersFailedToRespond;

			// Token: 0x040007C0 RID: 1984
			[NonSerialized]
			[MarshalAs(UnmanagedType.FunctionPtr)]
			public ISteamMatchmakingPlayersResponse.InternalPlayersRefreshComplete m_VTPlayersRefreshComplete;
		}
	}
}
