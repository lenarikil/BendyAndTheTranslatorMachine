using System;
using System.Collections;

namespace System.Configuration.Provider
{
	// Token: 0x02000078 RID: 120
	public class ProviderCollection : ICollection, IEnumerable
	{
		// Token: 0x060003E8 RID: 1000 RVA: 0x0000AEEC File Offset: 0x000090EC
		public ProviderCollection()
		{
			this.lookup = new Hashtable(10, StringComparer.InvariantCultureIgnoreCase);
			this.values = new ArrayList();
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000AF14 File Offset: 0x00009114
		public virtual void Add(ProviderBase provider)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			if (provider == null || provider.Name == null)
			{
				throw new ArgumentNullException();
			}
			int num = this.values.Add(provider);
			try
			{
				this.lookup.Add(provider.Name, num);
			}
			catch
			{
				this.values.RemoveAt(num);
				throw;
			}
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x0000AF88 File Offset: 0x00009188
		public void Clear()
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.values.Clear();
			this.lookup.Clear();
		}

		// Token: 0x060003EB RID: 1003 RVA: 0x0000AFAE File Offset: 0x000091AE
		public void CopyTo(ProviderBase[] array, int index)
		{
			this.values.CopyTo(array, index);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000AFAE File Offset: 0x000091AE
		void ICollection.CopyTo(Array array, int index)
		{
			this.values.CopyTo(array, index);
		}

		// Token: 0x060003ED RID: 1005 RVA: 0x0000AFBD File Offset: 0x000091BD
		public IEnumerator GetEnumerator()
		{
			return this.values.GetEnumerator();
		}

		// Token: 0x060003EE RID: 1006 RVA: 0x0000AFCC File Offset: 0x000091CC
		public void Remove(string name)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			object obj = this.lookup[name];
			if (obj == null || !(obj is int))
			{
				throw new ArgumentException();
			}
			int num = (int)obj;
			if (num >= this.values.Count)
			{
				throw new ArgumentException();
			}
			this.values.RemoveAt(num);
			this.lookup.Remove(name);
			ArrayList arrayList = new ArrayList();
			foreach (object obj2 in this.lookup)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj2;
				if ((int)dictionaryEntry.Value > num)
				{
					arrayList.Add(dictionaryEntry.Key);
				}
			}
			foreach (object obj3 in arrayList)
			{
				string text = (string)obj3;
				this.lookup[text] = (int)this.lookup[text] - 1;
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000B110 File Offset: 0x00009310
		public void SetReadOnly()
		{
			this.readOnly = true;
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000B119 File Offset: 0x00009319
		public int Count
		{
			get
			{
				return this.values.Count;
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x000023BB File Offset: 0x000005BB
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00002058 File Offset: 0x00000258
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000126 RID: 294
		public ProviderBase this[string name]
		{
			get
			{
				object obj = this.lookup[name];
				if (obj == null)
				{
					return null;
				}
				return this.values[(int)obj] as ProviderBase;
			}
		}

		// Token: 0x04000163 RID: 355
		private Hashtable lookup;

		// Token: 0x04000164 RID: 356
		private bool readOnly;

		// Token: 0x04000165 RID: 357
		private ArrayList values;
	}
}
