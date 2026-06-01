using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x02000162 RID: 354
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbDataReader : DbDataReader
	{
		// Token: 0x0600132B RID: 4907 RVA: 0x0005AD85 File Offset: 0x00058F85
		internal OleDbDataReader()
		{
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int Depth
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int FieldCount
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool HasRows
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool IsClosed
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int RecordsAffected
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001331 RID: 4913 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int VisibleFieldCount
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Close()
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool GetBoolean(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override byte GetByte(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override long GetBytes(int ordinal, long dataIndex, byte[] buffer, int bufferIndex, int length)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override char GetChar(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override long GetChars(int ordinal, long dataIndex, char[] buffer, int bufferIndex, int length)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public new OleDbDataReader GetData(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbDataReader GetDbDataReader(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string GetDataTypeName(int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133B RID: 4923 RVA: 0x0005AD90 File Offset: 0x00058F90
		public override DateTime GetDateTime(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133C RID: 4924 RVA: 0x0005ADA4 File Offset: 0x00058FA4
		public override decimal GetDecimal(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133D RID: 4925 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override double GetDouble(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133E RID: 4926 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override IEnumerator GetEnumerator()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600133F RID: 4927 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override Type GetFieldType(int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001340 RID: 4928 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override float GetFloat(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001341 RID: 4929 RVA: 0x0005ADB8 File Offset: 0x00058FB8
		public override Guid GetGuid(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001342 RID: 4930 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override short GetInt16(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001343 RID: 4931 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int GetInt32(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001344 RID: 4932 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override long GetInt64(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001345 RID: 4933 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string GetName(int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001346 RID: 4934 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int GetOrdinal(string name)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override DataTable GetSchemaTable()
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string GetString(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x0005ADCC File Offset: 0x00058FCC
		public TimeSpan GetTimeSpan(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override object GetValue(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int GetValues(object[] values)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool IsDBNull(int ordinal)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool NextResult()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool Read()
		{
			throw ADP.OleDb();
		}

		// Token: 0x17000331 RID: 817
		public override object this[int index]
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000332 RID: 818
		public override object this[string name]
		{
			get
			{
				throw ADP.OleDb();
			}
		}
	}
}
