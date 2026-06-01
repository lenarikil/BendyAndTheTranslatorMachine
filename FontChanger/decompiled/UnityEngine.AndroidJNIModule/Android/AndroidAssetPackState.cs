using System;

namespace UnityEngine.Android
{
	// Token: 0x02000014 RID: 20
	public class AndroidAssetPackState
	{
		// Token: 0x06000221 RID: 545 RVA: 0x00009579 File Offset: 0x00007779
		internal AndroidAssetPackState(string name, AndroidAssetPackStatus status, AndroidAssetPackError error)
		{
			this.name = name;
			this.status = status;
			this.error = error;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00009598 File Offset: 0x00007798
		public string name { get; }

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000223 RID: 547 RVA: 0x000095A0 File Offset: 0x000077A0
		public AndroidAssetPackStatus status { get; }

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000224 RID: 548 RVA: 0x000095A8 File Offset: 0x000077A8
		public AndroidAssetPackError error { get; }
	}
}
