using System;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200016D RID: 365
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbParameter : DbParameter, IDataParameter, IDbDataParameter, ICloneable
	{
		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600137A RID: 4986 RVA: 0x00007EED File Offset: 0x000060ED
		public override DbType DbType
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x00007EED File Offset: 0x000060ED
		public override ParameterDirection Direction
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600137E RID: 4990 RVA: 0x00007EED File Offset: 0x000060ED
		public override bool IsNullable
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001380 RID: 4992 RVA: 0x00007EED File Offset: 0x000060ED
		public int Offset
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001382 RID: 4994 RVA: 0x00007EED File Offset: 0x000060ED
		public OleDbType OleDbType
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001384 RID: 4996 RVA: 0x00007EED File Offset: 0x000060ED
		public override string ParameterName
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001386 RID: 4998 RVA: 0x00007EED File Offset: 0x000060ED
		public new byte Precision
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001388 RID: 5000 RVA: 0x00007EED File Offset: 0x000060ED
		public new byte Scale
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001389 RID: 5001 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600138A RID: 5002 RVA: 0x00007EED File Offset: 0x000060ED
		public override int Size
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x0600138B RID: 5003 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600138C RID: 5004 RVA: 0x00007EED File Offset: 0x000060ED
		public override string SourceColumn
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x0600138D RID: 5005 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x0600138E RID: 5006 RVA: 0x00007EED File Offset: 0x000060ED
		public override bool SourceColumnNullMapping
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x0600138F RID: 5007 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001390 RID: 5008 RVA: 0x00007EED File Offset: 0x000060ED
		public override DataRowVersion SourceVersion
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06001391 RID: 5009 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		// (set) Token: 0x06001392 RID: 5010 RVA: 0x00007EED File Offset: 0x000060ED
		public override object Value
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x06001393 RID: 5011 RVA: 0x0005ADFB File Offset: 0x00058FFB
		public OleDbParameter()
		{
		}

		// Token: 0x06001394 RID: 5012 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string name, OleDbType dataType)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001395 RID: 5013 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string name, OleDbType dataType, int size)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001396 RID: 5014 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string parameterName, OleDbType dbType, int size, ParameterDirection direction, bool isNullable, byte precision, byte scale, string srcColumn, DataRowVersion srcVersion, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001397 RID: 5015 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string parameterName, OleDbType dbType, int size, ParameterDirection direction, byte precision, byte scale, string sourceColumn, DataRowVersion sourceVersion, bool sourceColumnNullMapping, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001398 RID: 5016 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string name, OleDbType dataType, int size, string srcColumn)
		{
			throw ADP.OleDb();
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0005AE03 File Offset: 0x00059003
		public OleDbParameter(string name, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void ResetDbType()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override string ToString()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		object ICloneable.Clone()
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void ResetOleDbType()
		{
			throw ADP.OleDb();
		}
	}
}
