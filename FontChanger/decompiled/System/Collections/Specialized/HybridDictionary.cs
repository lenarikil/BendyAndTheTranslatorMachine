using System;

namespace System.Collections.Specialized
{
	// Token: 0x020004A5 RID: 1189
	[Serializable]
	public class HybridDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x0600262D RID: 9773 RVA: 0x0000219B File Offset: 0x0000039B
		public HybridDictionary()
		{
		}

		// Token: 0x0600262E RID: 9774 RVA: 0x00085B5B File Offset: 0x00083D5B
		public HybridDictionary(int initialSize)
			: this(initialSize, false)
		{
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x00085B65 File Offset: 0x00083D65
		public HybridDictionary(bool caseInsensitive)
		{
			this.caseInsensitive = caseInsensitive;
		}

		// Token: 0x06002630 RID: 9776 RVA: 0x00085B74 File Offset: 0x00083D74
		public HybridDictionary(int initialSize, bool caseInsensitive)
		{
			this.caseInsensitive = caseInsensitive;
			if (initialSize >= 6)
			{
				if (caseInsensitive)
				{
					this.hashtable = new Hashtable(initialSize, StringComparer.OrdinalIgnoreCase);
					return;
				}
				this.hashtable = new Hashtable(initialSize);
			}
		}

		// Token: 0x170007AC RID: 1964
		public object this[object key]
		{
			get
			{
				ListDictionary listDictionary = this.list;
				if (this.hashtable != null)
				{
					return this.hashtable[key];
				}
				if (listDictionary != null)
				{
					return listDictionary[key];
				}
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return null;
			}
			set
			{
				if (this.hashtable != null)
				{
					this.hashtable[key] = value;
					return;
				}
				if (this.list == null)
				{
					this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
					this.list[key] = value;
					return;
				}
				if (this.list.Count >= 8)
				{
					this.ChangeOver();
					this.hashtable[key] = value;
					return;
				}
				this.list[key] = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x00085C6F File Offset: 0x00083E6F
		private ListDictionary List
		{
			get
			{
				if (this.list == null)
				{
					this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
				}
				return this.list;
			}
		}

		// Token: 0x06002634 RID: 9780 RVA: 0x00085C9C File Offset: 0x00083E9C
		private void ChangeOver()
		{
			IDictionaryEnumerator enumerator = this.list.GetEnumerator();
			Hashtable hashtable;
			if (this.caseInsensitive)
			{
				hashtable = new Hashtable(13, StringComparer.OrdinalIgnoreCase);
			}
			else
			{
				hashtable = new Hashtable(13);
			}
			while (enumerator.MoveNext())
			{
				hashtable.Add(enumerator.Key, enumerator.Value);
			}
			this.hashtable = hashtable;
			this.list = null;
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002635 RID: 9781 RVA: 0x00085D00 File Offset: 0x00083F00
		public int Count
		{
			get
			{
				ListDictionary listDictionary = this.list;
				if (this.hashtable != null)
				{
					return this.hashtable.Count;
				}
				if (listDictionary != null)
				{
					return listDictionary.Count;
				}
				return 0;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002636 RID: 9782 RVA: 0x00085D33 File Offset: 0x00083F33
		public ICollection Keys
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Keys;
				}
				return this.List.Keys;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002637 RID: 9783 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002638 RID: 9784 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002639 RID: 9785 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x0600263A RID: 9786 RVA: 0x000075E1 File Offset: 0x000057E1
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600263B RID: 9787 RVA: 0x00085D54 File Offset: 0x00083F54
		public ICollection Values
		{
			get
			{
				if (this.hashtable != null)
				{
					return this.hashtable.Values;
				}
				return this.List.Values;
			}
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x00085D78 File Offset: 0x00083F78
		public void Add(object key, object value)
		{
			if (this.hashtable != null)
			{
				this.hashtable.Add(key, value);
				return;
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
				this.list.Add(key, value);
				return;
			}
			if (this.list.Count + 1 >= 9)
			{
				this.ChangeOver();
				this.hashtable.Add(key, value);
				return;
			}
			this.list.Add(key, value);
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x00085DFE File Offset: 0x00083FFE
		public void Clear()
		{
			if (this.hashtable != null)
			{
				Hashtable hashtable = this.hashtable;
				this.hashtable = null;
				hashtable.Clear();
			}
			if (this.list != null)
			{
				ListDictionary listDictionary = this.list;
				this.list = null;
				listDictionary.Clear();
			}
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x00085E34 File Offset: 0x00084034
		public bool Contains(object key)
		{
			ListDictionary listDictionary = this.list;
			if (this.hashtable != null)
			{
				return this.hashtable.Contains(key);
			}
			if (listDictionary != null)
			{
				return listDictionary.Contains(key);
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return false;
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x00085E77 File Offset: 0x00084077
		public void CopyTo(Array array, int index)
		{
			if (this.hashtable != null)
			{
				this.hashtable.CopyTo(array, index);
				return;
			}
			this.List.CopyTo(array, index);
		}

		// Token: 0x06002640 RID: 9792 RVA: 0x00085E9C File Offset: 0x0008409C
		public IDictionaryEnumerator GetEnumerator()
		{
			if (this.hashtable != null)
			{
				return this.hashtable.GetEnumerator();
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
			}
			return this.list.GetEnumerator();
		}

		// Token: 0x06002641 RID: 9793 RVA: 0x00085EEC File Offset: 0x000840EC
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this.hashtable != null)
			{
				return this.hashtable.GetEnumerator();
			}
			if (this.list == null)
			{
				this.list = new ListDictionary(this.caseInsensitive ? StringComparer.OrdinalIgnoreCase : null);
			}
			return this.list.GetEnumerator();
		}

		// Token: 0x06002642 RID: 9794 RVA: 0x00085F3B File Offset: 0x0008413B
		public void Remove(object key)
		{
			if (this.hashtable != null)
			{
				this.hashtable.Remove(key);
				return;
			}
			if (this.list != null)
			{
				this.list.Remove(key);
				return;
			}
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
		}

		// Token: 0x040014E4 RID: 5348
		private const int CutoverPoint = 9;

		// Token: 0x040014E5 RID: 5349
		private const int InitialHashtableSize = 13;

		// Token: 0x040014E6 RID: 5350
		private const int FixedSizeCutoverPoint = 6;

		// Token: 0x040014E7 RID: 5351
		private ListDictionary list;

		// Token: 0x040014E8 RID: 5352
		private Hashtable hashtable;

		// Token: 0x040014E9 RID: 5353
		private readonly bool caseInsensitive;
	}
}
