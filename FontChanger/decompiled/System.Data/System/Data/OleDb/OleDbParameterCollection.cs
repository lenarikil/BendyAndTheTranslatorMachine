using System;
using System.Collections;
using System.ComponentModel;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x0200016E RID: 366
	[MonoTODO("OleDb is not implemented.")]
	public class OleDbParameterCollection : DbParameterCollection
	{
		// Token: 0x0600139E RID: 5022 RVA: 0x0005AE10 File Offset: 0x00059010
		internal OleDbParameterCollection()
		{
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter Add(OleDbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int Add(object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A1 RID: 5025 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter Add(string parameterName, OleDbType oleDbType)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter Add(string parameterName, OleDbType oleDbType, int size)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter Add(string parameterName, OleDbType oleDbType, int size, string sourceColumn)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter Add(string parameterName, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void AddRange(Array values)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void AddRange(OleDbParameter[] values)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public OleDbParameter AddWithValue(string parameterName, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Clear()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public bool Contains(OleDbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool Contains(object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool Contains(string value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void CopyTo(Array array, int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void CopyTo(OleDbParameter[] array, int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override IEnumerator GetEnumerator()
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbParameter GetParameter(int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override DbParameter GetParameter(string parameterName)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public int IndexOf(OleDbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int IndexOf(object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int IndexOf(string parameterName)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void Insert(int index, OleDbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Insert(int index, object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void Remove(OleDbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void Remove(object value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void RemoveAt(int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override void RemoveAt(string parameterName)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void SetParameter(int index, DbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		protected override void SetParameter(string parameterName, DbParameter value)
		{
			throw ADP.OleDb();
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override int Count
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool IsFixedSize
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool IsReadOnly
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override bool IsSynchronized
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000352 RID: 850
		public OleDbParameter this[int index]
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000353 RID: 851
		public OleDbParameter this[string parameterName]
		{
			get
			{
				throw ADP.OleDb();
			}
			set
			{
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060013C4 RID: 5060 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public override object SyncRoot
		{
			get
			{
				throw ADP.OleDb();
			}
		}
	}
}
