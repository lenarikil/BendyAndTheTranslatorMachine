using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003D1 RID: 977
	public class ListSortDescriptionCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06001F84 RID: 8068 RVA: 0x0006D608 File Offset: 0x0006B808
		public ListSortDescriptionCollection()
		{
		}

		// Token: 0x06001F85 RID: 8069 RVA: 0x0006D61C File Offset: 0x0006B81C
		public ListSortDescriptionCollection(ListSortDescription[] sorts)
		{
			if (sorts != null)
			{
				for (int i = 0; i < sorts.Length; i++)
				{
					this._sorts.Add(sorts[i]);
				}
			}
		}

		// Token: 0x1700066B RID: 1643
		public ListSortDescription this[int index]
		{
			get
			{
				return (ListSortDescription)this._sorts[index];
			}
			set
			{
				throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001F88 RID: 8072 RVA: 0x0000390E File Offset: 0x00001B0E
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001F89 RID: 8073 RVA: 0x0000390E File Offset: 0x00001B0E
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700066E RID: 1646
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
			}
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x0006D66D File Offset: 0x0006B86D
		int IList.Add(object value)
		{
			throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0006D66D File Offset: 0x0006B86D
		void IList.Clear()
		{
			throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x0006D682 File Offset: 0x0006B882
		public bool Contains(object value)
		{
			return ((IList)this._sorts).Contains(value);
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x0006D690 File Offset: 0x0006B890
		public int IndexOf(object value)
		{
			return ((IList)this._sorts).IndexOf(value);
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x0006D66D File Offset: 0x0006B86D
		void IList.Insert(int index, object value)
		{
			throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x0006D66D File Offset: 0x0006B86D
		void IList.Remove(object value)
		{
			throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x0006D66D File Offset: 0x0006B86D
		void IList.RemoveAt(int index)
		{
			throw new InvalidOperationException("Once a ListSortDescriptionCollection has been created it can't be modified.");
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06001F93 RID: 8083 RVA: 0x0006D69E File Offset: 0x0006B89E
		public int Count
		{
			get
			{
				return this._sorts.Count;
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06001F94 RID: 8084 RVA: 0x0000390E File Offset: 0x00001B0E
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06001F95 RID: 8085 RVA: 0x000075E1 File Offset: 0x000057E1
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x0006D6AB File Offset: 0x0006B8AB
		public void CopyTo(Array array, int index)
		{
			this._sorts.CopyTo(array, index);
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x0006D6BA File Offset: 0x0006B8BA
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._sorts.GetEnumerator();
		}

		// Token: 0x04000F6D RID: 3949
		private ArrayList _sorts = new ArrayList();
	}
}
