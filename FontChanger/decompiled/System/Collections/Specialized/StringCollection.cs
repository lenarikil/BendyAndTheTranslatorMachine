using System;

namespace System.Collections.Specialized
{
	// Token: 0x020004B0 RID: 1200
	[Serializable]
	public class StringCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x170007DB RID: 2011
		public string this[int index]
		{
			get
			{
				return (string)this.data[index];
			}
			set
			{
				this.data[index] = value;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x060026BA RID: 9914 RVA: 0x00087261 File Offset: 0x00085461
		public int Count
		{
			get
			{
				return this.data.Count;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x060026BB RID: 9915 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060026BC RID: 9916 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060026BD RID: 9917 RVA: 0x0008726E File Offset: 0x0008546E
		public int Add(string value)
		{
			return this.data.Add(value);
		}

		// Token: 0x060026BE RID: 9918 RVA: 0x0008727C File Offset: 0x0008547C
		public void AddRange(string[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.data.AddRange(value);
		}

		// Token: 0x060026BF RID: 9919 RVA: 0x00087298 File Offset: 0x00085498
		public void Clear()
		{
			this.data.Clear();
		}

		// Token: 0x060026C0 RID: 9920 RVA: 0x000872A5 File Offset: 0x000854A5
		public bool Contains(string value)
		{
			return this.data.Contains(value);
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000872B3 File Offset: 0x000854B3
		public void CopyTo(string[] array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x000872C2 File Offset: 0x000854C2
		public StringEnumerator GetEnumerator()
		{
			return new StringEnumerator(this);
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x000872CA File Offset: 0x000854CA
		public int IndexOf(string value)
		{
			return this.data.IndexOf(value);
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000872D8 File Offset: 0x000854D8
		public void Insert(int index, string value)
		{
			this.data.Insert(index, value);
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060026C6 RID: 9926 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060026C7 RID: 9927 RVA: 0x000872E7 File Offset: 0x000854E7
		public void Remove(string value)
		{
			this.data.Remove(value);
		}

		// Token: 0x060026C8 RID: 9928 RVA: 0x000872F5 File Offset: 0x000854F5
		public void RemoveAt(int index)
		{
			this.data.RemoveAt(index);
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060026C9 RID: 9929 RVA: 0x00087303 File Offset: 0x00085503
		public object SyncRoot
		{
			get
			{
				return this.data.SyncRoot;
			}
		}

		// Token: 0x170007E2 RID: 2018
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (string)value;
			}
		}

		// Token: 0x060026CC RID: 9932 RVA: 0x00087328 File Offset: 0x00085528
		int IList.Add(object value)
		{
			return this.Add((string)value);
		}

		// Token: 0x060026CD RID: 9933 RVA: 0x00087336 File Offset: 0x00085536
		bool IList.Contains(object value)
		{
			return this.Contains((string)value);
		}

		// Token: 0x060026CE RID: 9934 RVA: 0x00087344 File Offset: 0x00085544
		int IList.IndexOf(object value)
		{
			return this.IndexOf((string)value);
		}

		// Token: 0x060026CF RID: 9935 RVA: 0x00087352 File Offset: 0x00085552
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (string)value);
		}

		// Token: 0x060026D0 RID: 9936 RVA: 0x00087361 File Offset: 0x00085561
		void IList.Remove(object value)
		{
			this.Remove((string)value);
		}

		// Token: 0x060026D1 RID: 9937 RVA: 0x000872B3 File Offset: 0x000854B3
		void ICollection.CopyTo(Array array, int index)
		{
			this.data.CopyTo(array, index);
		}

		// Token: 0x060026D2 RID: 9938 RVA: 0x0008736F File Offset: 0x0008556F
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.data.GetEnumerator();
		}

		// Token: 0x04001511 RID: 5393
		private readonly ArrayList data = new ArrayList();
	}
}
