using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Security.Cryptography
{
	// Token: 0x020002B3 RID: 691
	public sealed class AsnEncodedDataCollection : ICollection, IEnumerable
	{
		// Token: 0x060015B2 RID: 5554 RVA: 0x0005742F File Offset: 0x0005562F
		public AsnEncodedDataCollection()
		{
			this._list = new List<AsnEncodedData>();
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00057442 File Offset: 0x00055642
		public AsnEncodedDataCollection(AsnEncodedData asnEncodedData)
			: this()
		{
			this._list.Add(asnEncodedData);
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00057456 File Offset: 0x00055656
		public int Add(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			int count = this._list.Count;
			this._list.Add(asnEncodedData);
			return count;
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x0005747D File Offset: 0x0005567D
		public void Remove(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			this._list.Remove(asnEncodedData);
		}

		// Token: 0x1700040D RID: 1037
		public AsnEncodedData this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x000574A8 File Offset: 0x000556A8
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x000574B5 File Offset: 0x000556B5
		public AsnEncodedDataEnumerator GetEnumerator()
		{
			return new AsnEncodedDataEnumerator(this);
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x000574BD File Offset: 0x000556BD
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x000574C8 File Offset: 0x000556C8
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
			if (this.Count > array.Length - index)
			{
				throw new ArgumentException("Offset and length were out of bounds for the array or count is greater than the number of elements from index to the end of the source collection.");
			}
			for (int i = 0; i < this.Count; i++)
			{
				array.SetValue(this[i], index);
				index++;
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00057553 File Offset: 0x00055753
		public void CopyTo(AsnEncodedData[] array, int index)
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060015BD RID: 5565 RVA: 0x000075E1 File Offset: 0x000057E1
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x04000C2F RID: 3119
		private readonly List<AsnEncodedData> _list;
	}
}
