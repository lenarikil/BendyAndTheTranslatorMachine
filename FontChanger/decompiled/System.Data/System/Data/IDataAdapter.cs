using System;

namespace System.Data
{
	// Token: 0x020000FE RID: 254
	public interface IDataAdapter
	{
		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000F0A RID: 3850
		// (set) Token: 0x06000F0B RID: 3851
		MissingMappingAction MissingMappingAction { get; set; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000F0C RID: 3852
		// (set) Token: 0x06000F0D RID: 3853
		MissingSchemaAction MissingSchemaAction { get; set; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000F0E RID: 3854
		ITableMappingCollection TableMappings { get; }

		// Token: 0x06000F0F RID: 3855
		DataTable[] FillSchema(DataSet dataSet, SchemaType schemaType);

		// Token: 0x06000F10 RID: 3856
		int Fill(DataSet dataSet);

		// Token: 0x06000F11 RID: 3857
		IDataParameter[] GetFillParameters();

		// Token: 0x06000F12 RID: 3858
		int Update(DataSet dataSet);
	}
}
