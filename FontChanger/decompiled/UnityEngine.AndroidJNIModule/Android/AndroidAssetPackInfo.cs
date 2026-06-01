using System;

namespace UnityEngine.Android
{
	// Token: 0x02000013 RID: 19
	public class AndroidAssetPackInfo
	{
		// Token: 0x0600021A RID: 538 RVA: 0x00009512 File Offset: 0x00007712
		internal AndroidAssetPackInfo(string name, AndroidAssetPackStatus status, ulong size, ulong bytesDownloaded, float transferProgress, AndroidAssetPackError error)
		{
			this.name = name;
			this.status = status;
			this.size = size;
			this.bytesDownloaded = bytesDownloaded;
			this.transferProgress = transferProgress;
			this.error = error;
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00009549 File Offset: 0x00007749
		public string name { get; }

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600021C RID: 540 RVA: 0x00009551 File Offset: 0x00007751
		public AndroidAssetPackStatus status { get; }

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600021D RID: 541 RVA: 0x00009559 File Offset: 0x00007759
		public ulong size { get; }

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600021E RID: 542 RVA: 0x00009561 File Offset: 0x00007761
		public ulong bytesDownloaded { get; }

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00009569 File Offset: 0x00007769
		public float transferProgress { get; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00009571 File Offset: 0x00007771
		public AndroidAssetPackError error { get; }
	}
}
