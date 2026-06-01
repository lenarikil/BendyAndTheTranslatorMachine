using System;

namespace System.Data
{
	// Token: 0x02000105 RID: 261
	public interface IDbDataAdapter : IDataAdapter
	{
		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000F64 RID: 3940
		// (set) Token: 0x06000F65 RID: 3941
		IDbCommand SelectCommand { get; set; }

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x06000F66 RID: 3942
		// (set) Token: 0x06000F67 RID: 3943
		IDbCommand InsertCommand { get; set; }

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x06000F68 RID: 3944
		// (set) Token: 0x06000F69 RID: 3945
		IDbCommand UpdateCommand { get; set; }

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x06000F6A RID: 3946
		// (set) Token: 0x06000F6B RID: 3947
		IDbCommand DeleteCommand { get; set; }
	}
}
