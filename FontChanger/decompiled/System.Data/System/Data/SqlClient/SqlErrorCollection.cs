using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Data.SqlClient
{
	// Token: 0x02000201 RID: 513
	[Serializable]
	public sealed class SqlErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x060018E2 RID: 6370 RVA: 0x00073F5F File Offset: 0x0007215F
		internal SqlErrorCollection()
		{
		}

		// Token: 0x060018E3 RID: 6371 RVA: 0x00073F72 File Offset: 0x00072172
		public void CopyTo(Array array, int index)
		{
			((ICollection)this._errors).CopyTo(array, index);
		}

		// Token: 0x060018E4 RID: 6372 RVA: 0x00073F84 File Offset: 0x00072184
		public void CopyTo(SqlError[] array, int index)
		{
			this._errors.CopyTo(array, index);
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x00073FA0 File Offset: 0x000721A0
		public int Count
		{
			get
			{
				return this._errors.Count;
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x060018E6 RID: 6374 RVA: 0x00005696 File Offset: 0x00003896
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x00006D64 File Offset: 0x00004F64
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700047C RID: 1148
		public SqlError this[int index]
		{
			get
			{
				return (SqlError)this._errors[index];
			}
		}

		// Token: 0x060018E9 RID: 6377 RVA: 0x00073FC0 File Offset: 0x000721C0
		public IEnumerator GetEnumerator()
		{
			return this._errors.GetEnumerator();
		}

		// Token: 0x060018EA RID: 6378 RVA: 0x00073FD2 File Offset: 0x000721D2
		internal void Add(SqlError error)
		{
			this._errors.Add(error);
		}

		// Token: 0x04001036 RID: 4150
		private readonly List<object> _errors = new List<object>();
	}
}
