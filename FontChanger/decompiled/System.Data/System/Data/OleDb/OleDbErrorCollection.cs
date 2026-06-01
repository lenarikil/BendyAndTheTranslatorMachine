using System;
using System.Collections;
using System.Data.Common;

namespace System.Data.OleDb
{
	// Token: 0x02000165 RID: 357
	[MonoTODO("OleDb is not implemented.")]
	public sealed class OleDbErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x0600135B RID: 4955 RVA: 0x00003D93 File Offset: 0x00001F93
		internal OleDbErrorCollection()
		{
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600135C RID: 4956 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public int Count
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void CopyTo(Array array, int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public void CopyTo(OleDbError[] array, int index)
		{
			throw ADP.OleDb();
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		public IEnumerator GetEnumerator()
		{
			throw ADP.OleDb();
		}

		// Token: 0x17000338 RID: 824
		public OleDbError this[int index]
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		bool ICollection.IsSynchronized
		{
			get
			{
				throw ADP.OleDb();
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x0005ABF4 File Offset: 0x00058DF4
		object ICollection.SyncRoot
		{
			get
			{
				throw ADP.OleDb();
			}
		}
	}
}
