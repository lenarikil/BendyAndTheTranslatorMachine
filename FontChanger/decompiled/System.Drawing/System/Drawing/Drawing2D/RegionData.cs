using System;
using Unity;

namespace System.Drawing.Drawing2D
{
	// Token: 0x0200014F RID: 335
	public sealed class RegionData
	{
		// Token: 0x06000E4B RID: 3659 RVA: 0x000206F1 File Offset: 0x0001E8F1
		internal RegionData(byte[] data)
		{
			this.Data = data;
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x00020700 File Offset: 0x0001E900
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x00020708 File Offset: 0x0001E908
		public byte[] Data { get; set; }

		// Token: 0x06000E4E RID: 3662 RVA: 0x00005B7D File Offset: 0x00003D7D
		internal RegionData()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
