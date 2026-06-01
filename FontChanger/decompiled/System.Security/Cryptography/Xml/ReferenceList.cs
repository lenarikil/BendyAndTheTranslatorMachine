using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000052 RID: 82
	public sealed class ReferenceList : IList, ICollection, IEnumerable
	{
		// Token: 0x0600021D RID: 541 RVA: 0x00009CB4 File Offset: 0x00007EB4
		public ReferenceList()
		{
			this._references = new ArrayList();
		}

		// Token: 0x0600021E RID: 542 RVA: 0x00009CC7 File Offset: 0x00007EC7
		public IEnumerator GetEnumerator()
		{
			return this._references.GetEnumerator();
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x0600021F RID: 543 RVA: 0x00009CD4 File Offset: 0x00007ED4
		public int Count
		{
			get
			{
				return this._references.Count;
			}
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00009CE1 File Offset: 0x00007EE1
		public int Add(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is DataReference) && !(value is KeyReference))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			return this._references.Add(value);
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00009D1D File Offset: 0x00007F1D
		public void Clear()
		{
			this._references.Clear();
		}

		// Token: 0x06000222 RID: 546 RVA: 0x00009D2A File Offset: 0x00007F2A
		public bool Contains(object value)
		{
			return this._references.Contains(value);
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00009D38 File Offset: 0x00007F38
		public int IndexOf(object value)
		{
			return this._references.IndexOf(value);
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00009D46 File Offset: 0x00007F46
		public void Insert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (!(value is DataReference) && !(value is KeyReference))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			this._references.Insert(index, value);
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00009D83 File Offset: 0x00007F83
		public void Remove(object value)
		{
			this._references.Remove(value);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00009D91 File Offset: 0x00007F91
		public void RemoveAt(int index)
		{
			this._references.RemoveAt(index);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00009D9F File Offset: 0x00007F9F
		public EncryptedReference Item(int index)
		{
			return (EncryptedReference)this._references[index];
		}

		// Token: 0x1700006D RID: 109
		[IndexerName("ItemOf")]
		public EncryptedReference this[int index]
		{
			get
			{
				return this.Item(index);
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x1700006E RID: 110
		object IList.this[int index]
		{
			get
			{
				return this._references[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (!(value is DataReference) && !(value is KeyReference))
				{
					throw new ArgumentException("Type of input object is invalid.", "value");
				}
				this._references[index] = value;
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00009E06 File Offset: 0x00008006
		public void CopyTo(Array array, int index)
		{
			this._references.CopyTo(array, index);
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600022D RID: 557 RVA: 0x00009E15 File Offset: 0x00008015
		bool IList.IsFixedSize
		{
			get
			{
				return this._references.IsFixedSize;
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009E22 File Offset: 0x00008022
		bool IList.IsReadOnly
		{
			get
			{
				return this._references.IsReadOnly;
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00009E2F File Offset: 0x0000802F
		public object SyncRoot
		{
			get
			{
				return this._references.SyncRoot;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000230 RID: 560 RVA: 0x00009E3C File Offset: 0x0000803C
		public bool IsSynchronized
		{
			get
			{
				return this._references.IsSynchronized;
			}
		}

		// Token: 0x040001C4 RID: 452
		private ArrayList _references;
	}
}
