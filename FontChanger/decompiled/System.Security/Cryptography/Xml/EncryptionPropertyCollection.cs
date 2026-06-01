using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200003B RID: 59
	public sealed class EncryptionPropertyCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06000176 RID: 374 RVA: 0x00007928 File Offset: 0x00005B28
		public EncryptionPropertyCollection()
		{
			this._props = new ArrayList();
		}

		// Token: 0x06000177 RID: 375 RVA: 0x0000793B File Offset: 0x00005B3B
		public IEnumerator GetEnumerator()
		{
			return this._props.GetEnumerator();
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00007948 File Offset: 0x00005B48
		public int Count
		{
			get
			{
				return this._props.Count;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00007955 File Offset: 0x00005B55
		int IList.Add(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			return this._props.Add(value);
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000797B File Offset: 0x00005B7B
		public int Add(EncryptionProperty value)
		{
			return this._props.Add(value);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00007989 File Offset: 0x00005B89
		public void Clear()
		{
			this._props.Clear();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00007996 File Offset: 0x00005B96
		bool IList.Contains(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			return this._props.Contains(value);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000079BC File Offset: 0x00005BBC
		public bool Contains(EncryptionProperty value)
		{
			return this._props.Contains(value);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x000079CA File Offset: 0x00005BCA
		int IList.IndexOf(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			return this._props.IndexOf(value);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000079F0 File Offset: 0x00005BF0
		public int IndexOf(EncryptionProperty value)
		{
			return this._props.IndexOf(value);
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000079FE File Offset: 0x00005BFE
		void IList.Insert(int index, object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			this._props.Insert(index, value);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007A25 File Offset: 0x00005C25
		public void Insert(int index, EncryptionProperty value)
		{
			this._props.Insert(index, value);
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00007A34 File Offset: 0x00005C34
		void IList.Remove(object value)
		{
			if (!(value is EncryptionProperty))
			{
				throw new ArgumentException("Type of input object is invalid.", "value");
			}
			this._props.Remove(value);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007A5A File Offset: 0x00005C5A
		public void Remove(EncryptionProperty value)
		{
			this._props.Remove(value);
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00007A68 File Offset: 0x00005C68
		public void RemoveAt(int index)
		{
			this._props.RemoveAt(index);
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000185 RID: 389 RVA: 0x00007A76 File Offset: 0x00005C76
		public bool IsFixedSize
		{
			get
			{
				return this._props.IsFixedSize;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000186 RID: 390 RVA: 0x00007A83 File Offset: 0x00005C83
		public bool IsReadOnly
		{
			get
			{
				return this._props.IsReadOnly;
			}
		}

		// Token: 0x06000187 RID: 391 RVA: 0x00007A90 File Offset: 0x00005C90
		public EncryptionProperty Item(int index)
		{
			return (EncryptionProperty)this._props[index];
		}

		// Token: 0x17000051 RID: 81
		[IndexerName("ItemOf")]
		public EncryptionProperty this[int index]
		{
			get
			{
				return (EncryptionProperty)((IList)this)[index];
			}
			set
			{
				((IList)this)[index] = value;
			}
		}

		// Token: 0x17000052 RID: 82
		object IList.this[int index]
		{
			get
			{
				return this._props[index];
			}
			set
			{
				if (!(value is EncryptionProperty))
				{
					throw new ArgumentException("Type of input object is invalid.", "value");
				}
				this._props[index] = value;
			}
		}

		// Token: 0x0600018C RID: 396 RVA: 0x00007AF0 File Offset: 0x00005CF0
		public void CopyTo(Array array, int index)
		{
			this._props.CopyTo(array, index);
		}

		// Token: 0x0600018D RID: 397 RVA: 0x00007AF0 File Offset: 0x00005CF0
		public void CopyTo(EncryptionProperty[] array, int index)
		{
			this._props.CopyTo(array, index);
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600018E RID: 398 RVA: 0x00007AFF File Offset: 0x00005CFF
		public object SyncRoot
		{
			get
			{
				return this._props.SyncRoot;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600018F RID: 399 RVA: 0x00007B0C File Offset: 0x00005D0C
		public bool IsSynchronized
		{
			get
			{
				return this._props.IsSynchronized;
			}
		}

		// Token: 0x040001A0 RID: 416
		private ArrayList _props;
	}
}
