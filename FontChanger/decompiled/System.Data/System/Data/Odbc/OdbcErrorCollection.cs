using System;
using System.Collections;

namespace System.Data.Odbc
{
	// Token: 0x020002E8 RID: 744
	[Serializable]
	public sealed class OdbcErrorCollection : ICollection, IEnumerable
	{
		// Token: 0x06002102 RID: 8450 RVA: 0x0009A54A File Offset: 0x0009874A
		internal OdbcErrorCollection()
		{
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x00005696 File Offset: 0x00003896
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06002104 RID: 8452 RVA: 0x00006D64 File Offset: 0x00004F64
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06002105 RID: 8453 RVA: 0x0009A55D File Offset: 0x0009875D
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x170005EA RID: 1514
		public OdbcError this[int i]
		{
			get
			{
				return (OdbcError)this._items[i];
			}
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0009A57D File Offset: 0x0009877D
		internal void Add(OdbcError error)
		{
			this._items.Add(error);
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0009A58C File Offset: 0x0009878C
		public void CopyTo(Array array, int i)
		{
			this._items.CopyTo(array, i);
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0009A58C File Offset: 0x0009878C
		public void CopyTo(OdbcError[] array, int i)
		{
			this._items.CopyTo(array, i);
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0009A59B File Offset: 0x0009879B
		public IEnumerator GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x0009A5A8 File Offset: 0x000987A8
		internal void SetSource(string Source)
		{
			foreach (object obj in this._items)
			{
				((OdbcError)obj).SetSource(Source);
			}
		}

		// Token: 0x040017BA RID: 6074
		private ArrayList _items = new ArrayList();
	}
}
