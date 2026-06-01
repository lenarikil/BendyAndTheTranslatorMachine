using System;

namespace System.Data
{
	// Token: 0x02000106 RID: 262
	public interface IDbDataParameter : IDataParameter
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000F6C RID: 3948
		// (set) Token: 0x06000F6D RID: 3949
		byte Precision { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000F6E RID: 3950
		// (set) Token: 0x06000F6F RID: 3951
		byte Scale { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000F70 RID: 3952
		// (set) Token: 0x06000F71 RID: 3953
		int Size { get; set; }
	}
}
