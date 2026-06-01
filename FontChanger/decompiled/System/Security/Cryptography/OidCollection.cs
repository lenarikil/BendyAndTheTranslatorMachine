using System;
using System.Collections;
using System.Collections.Generic;
using Internal.Cryptography;

namespace System.Security.Cryptography
{
	// Token: 0x020002B6 RID: 694
	public sealed class OidCollection : ICollection, IEnumerable
	{
		// Token: 0x060015CF RID: 5583 RVA: 0x00057762 File Offset: 0x00055962
		public OidCollection()
		{
			this._list = new List<Oid>();
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x00057775 File Offset: 0x00055975
		public int Add(Oid oid)
		{
			int count = this._list.Count;
			this._list.Add(oid);
			return count;
		}

		// Token: 0x17000415 RID: 1045
		public Oid this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		// Token: 0x17000416 RID: 1046
		public Oid this[string oid]
		{
			get
			{
				string text = OidLookup.ToOid(oid, OidGroup.All, false);
				if (text == null)
				{
					text = oid;
				}
				foreach (Oid oid2 in this._list)
				{
					if (oid2.Value == text)
					{
						return oid2;
					}
				}
				return null;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060015D3 RID: 5587 RVA: 0x0005780C File Offset: 0x00055A0C
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x00057819 File Offset: 0x00055A19
		public OidEnumerator GetEnumerator()
		{
			return new OidEnumerator(this);
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x00057821 File Offset: 0x00055A21
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x0005782C File Offset: 0x00055A2C
		void ICollection.CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException("Only single dimensional arrays are supported for the requested action.");
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			if (index + this.Count > array.Length)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000578B7 File Offset: 0x00055AB7
		public void CopyTo(Oid[] array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0 || index >= array.Length)
			{
				throw new ArgumentOutOfRangeException("index", "Index was out of range. Must be non-negative and less than the size of the collection.");
			}
			this._list.CopyTo(array, index);
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060015D8 RID: 5592 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060015D9 RID: 5593 RVA: 0x000075E1 File Offset: 0x000057E1
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000C35 RID: 3125
		private readonly List<Oid> _list;
	}
}
