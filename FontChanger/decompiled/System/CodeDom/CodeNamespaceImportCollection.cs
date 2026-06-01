using System;
using System.Collections;
using System.Collections.Generic;

namespace System.CodeDom
{
	// Token: 0x0200031F RID: 799
	[Serializable]
	public class CodeNamespaceImportCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x17000517 RID: 1303
		public CodeNamespaceImport this[int index]
		{
			get
			{
				return (CodeNamespaceImport)this._data[index];
			}
			set
			{
				this._data[index] = value;
				this.SyncKeys();
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x0600196C RID: 6508 RVA: 0x0006075E File Offset: 0x0005E95E
		public int Count
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600196D RID: 6509 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x0600196E RID: 6510 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x0006076B File Offset: 0x0005E96B
		public void Add(CodeNamespaceImport value)
		{
			if (!this._keys.ContainsKey(value.Namespace))
			{
				this._keys[value.Namespace] = value;
				this._data.Add(value);
			}
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x000607A0 File Offset: 0x0005E9A0
		public void AddRange(CodeNamespaceImport[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			foreach (CodeNamespaceImport codeNamespaceImport in value)
			{
				this.Add(codeNamespaceImport);
			}
		}

		// Token: 0x06001971 RID: 6513 RVA: 0x000607D6 File Offset: 0x0005E9D6
		public void Clear()
		{
			this._data.Clear();
			this._keys.Clear();
		}

		// Token: 0x06001972 RID: 6514 RVA: 0x000607F0 File Offset: 0x0005E9F0
		private void SyncKeys()
		{
			this._keys.Clear();
			foreach (object obj in this._data)
			{
				CodeNamespaceImport codeNamespaceImport = (CodeNamespaceImport)obj;
				this._keys[codeNamespaceImport.Namespace] = codeNamespaceImport;
			}
		}

		// Token: 0x06001973 RID: 6515 RVA: 0x00060860 File Offset: 0x0005EA60
		public IEnumerator GetEnumerator()
		{
			return this._data.GetEnumerator();
		}

		// Token: 0x1700051B RID: 1307
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				this[index] = (CodeNamespaceImport)value;
				this.SyncKeys();
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x06001976 RID: 6518 RVA: 0x0006088B File Offset: 0x0005EA8B
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x06001977 RID: 6519 RVA: 0x00003062 File Offset: 0x00001262
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x06001978 RID: 6520 RVA: 0x00002F6A File Offset: 0x0000116A
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x00060893 File Offset: 0x0005EA93
		void ICollection.CopyTo(Array array, int index)
		{
			this._data.CopyTo(array, index);
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x000608A2 File Offset: 0x0005EAA2
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x000608AA File Offset: 0x0005EAAA
		int IList.Add(object value)
		{
			return this._data.Add((CodeNamespaceImport)value);
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x000608BD File Offset: 0x0005EABD
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x000608C5 File Offset: 0x0005EAC5
		bool IList.Contains(object value)
		{
			return this._data.Contains(value);
		}

		// Token: 0x0600197E RID: 6526 RVA: 0x000608D3 File Offset: 0x0005EAD3
		int IList.IndexOf(object value)
		{
			return this._data.IndexOf((CodeNamespaceImport)value);
		}

		// Token: 0x0600197F RID: 6527 RVA: 0x000608E6 File Offset: 0x0005EAE6
		void IList.Insert(int index, object value)
		{
			this._data.Insert(index, (CodeNamespaceImport)value);
			this.SyncKeys();
		}

		// Token: 0x06001980 RID: 6528 RVA: 0x00060900 File Offset: 0x0005EB00
		void IList.Remove(object value)
		{
			this._data.Remove((CodeNamespaceImport)value);
			this.SyncKeys();
		}

		// Token: 0x06001981 RID: 6529 RVA: 0x00060919 File Offset: 0x0005EB19
		void IList.RemoveAt(int index)
		{
			this._data.RemoveAt(index);
			this.SyncKeys();
		}

		// Token: 0x04000DC3 RID: 3523
		private readonly ArrayList _data = new ArrayList();

		// Token: 0x04000DC4 RID: 3524
		private readonly Dictionary<string, CodeNamespaceImport> _keys = new Dictionary<string, CodeNamespaceImport>(StringComparer.OrdinalIgnoreCase);
	}
}
