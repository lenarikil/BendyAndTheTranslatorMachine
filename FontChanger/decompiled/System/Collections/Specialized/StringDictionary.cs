using System;
using System.Collections.Generic;

namespace System.Collections.Specialized
{
	// Token: 0x020004B2 RID: 1202
	[Serializable]
	public class StringDictionary : IEnumerable
	{
		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x060026DA RID: 9946 RVA: 0x000873EE File Offset: 0x000855EE
		public virtual int Count
		{
			get
			{
				return this.contents.Count;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x000873FB File Offset: 0x000855FB
		public virtual bool IsSynchronized
		{
			get
			{
				return this.contents.IsSynchronized;
			}
		}

		// Token: 0x170007E6 RID: 2022
		public virtual string this[string key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				return (string)this.contents[key.ToLowerInvariant()];
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.contents[key.ToLowerInvariant()] = value;
			}
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x060026DE RID: 9950 RVA: 0x00087450 File Offset: 0x00085650
		public virtual ICollection Keys
		{
			get
			{
				return this.contents.Keys;
			}
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x060026DF RID: 9951 RVA: 0x0008745D File Offset: 0x0008565D
		public virtual object SyncRoot
		{
			get
			{
				return this.contents.SyncRoot;
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x060026E0 RID: 9952 RVA: 0x0008746A File Offset: 0x0008566A
		public virtual ICollection Values
		{
			get
			{
				return this.contents.Values;
			}
		}

		// Token: 0x060026E1 RID: 9953 RVA: 0x00087477 File Offset: 0x00085677
		public virtual void Add(string key, string value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Add(key.ToLowerInvariant(), value);
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00087499 File Offset: 0x00085699
		public virtual void Clear()
		{
			this.contents.Clear();
		}

		// Token: 0x060026E3 RID: 9955 RVA: 0x000874A6 File Offset: 0x000856A6
		public virtual bool ContainsKey(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			return this.contents.ContainsKey(key.ToLowerInvariant());
		}

		// Token: 0x060026E4 RID: 9956 RVA: 0x000874C7 File Offset: 0x000856C7
		public virtual bool ContainsValue(string value)
		{
			return this.contents.ContainsValue(value);
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x000874D5 File Offset: 0x000856D5
		public virtual void CopyTo(Array array, int index)
		{
			this.contents.CopyTo(array, index);
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x000874E4 File Offset: 0x000856E4
		public virtual IEnumerator GetEnumerator()
		{
			return this.contents.GetEnumerator();
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x000874F1 File Offset: 0x000856F1
		public virtual void Remove(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.contents.Remove(key.ToLowerInvariant());
		}

		// Token: 0x060026E8 RID: 9960 RVA: 0x00087512 File Offset: 0x00085712
		internal void ReplaceHashtable(Hashtable useThisHashtableInstead)
		{
			this.contents = useThisHashtableInstead;
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0008751B File Offset: 0x0008571B
		internal IDictionary<string, string> AsGenericDictionary()
		{
			return new GenericAdapter(this);
		}

		// Token: 0x04001514 RID: 5396
		internal Hashtable contents = new Hashtable();
	}
}
