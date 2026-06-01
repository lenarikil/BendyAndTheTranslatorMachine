using System;
using System.Threading;

namespace System.Collections.Specialized
{
	// Token: 0x020004A7 RID: 1191
	[Serializable]
	public class ListDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x06002648 RID: 9800 RVA: 0x0000219B File Offset: 0x0000039B
		public ListDictionary()
		{
		}

		// Token: 0x06002649 RID: 9801 RVA: 0x00085F75 File Offset: 0x00084175
		public ListDictionary(IComparer comparer)
		{
			this.comparer = comparer;
		}

		// Token: 0x170007B6 RID: 1974
		public object this[object key]
		{
			get
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				ListDictionary.DictionaryNode dictionaryNode = this.head;
				if (this.comparer == null)
				{
					while (dictionaryNode != null)
					{
						if (dictionaryNode.key.Equals(key))
						{
							return dictionaryNode.value;
						}
						dictionaryNode = dictionaryNode.next;
					}
				}
				else
				{
					while (dictionaryNode != null)
					{
						object key2 = dictionaryNode.key;
						if (this.comparer.Compare(key2, key) == 0)
						{
							return dictionaryNode.value;
						}
						dictionaryNode = dictionaryNode.next;
					}
				}
				return null;
			}
			set
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				this.version++;
				ListDictionary.DictionaryNode dictionaryNode = null;
				ListDictionary.DictionaryNode next;
				for (next = this.head; next != null; next = next.next)
				{
					object key2 = next.key;
					if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
					{
						break;
					}
					dictionaryNode = next;
				}
				if (next != null)
				{
					next.value = value;
					return;
				}
				ListDictionary.DictionaryNode dictionaryNode2 = new ListDictionary.DictionaryNode();
				dictionaryNode2.key = key;
				dictionaryNode2.value = value;
				if (dictionaryNode != null)
				{
					dictionaryNode.next = dictionaryNode2;
				}
				else
				{
					this.head = dictionaryNode2;
				}
				this.count++;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x0600264C RID: 9804 RVA: 0x000860A6 File Offset: 0x000842A6
		public int Count
		{
			get
			{
				return this.count;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600264D RID: 9805 RVA: 0x000860AE File Offset: 0x000842AE
		public ICollection Keys
		{
			get
			{
				return new ListDictionary.NodeKeyValueCollection(this, true);
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600264E RID: 9806 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x0600264F RID: 9807 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002650 RID: 9808 RVA: 0x00003062 File Offset: 0x00001262
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002651 RID: 9809 RVA: 0x000860B7 File Offset: 0x000842B7
		public object SyncRoot
		{
			get
			{
				if (this._syncRoot == null)
				{
					Interlocked.CompareExchange(ref this._syncRoot, new object(), null);
				}
				return this._syncRoot;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002652 RID: 9810 RVA: 0x000860D9 File Offset: 0x000842D9
		public ICollection Values
		{
			get
			{
				return new ListDictionary.NodeKeyValueCollection(this, false);
			}
		}

		// Token: 0x06002653 RID: 9811 RVA: 0x000860E4 File Offset: 0x000842E4
		public void Add(object key, object value)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.version++;
			ListDictionary.DictionaryNode dictionaryNode = null;
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					throw new ArgumentException(SR.Format("An item with the same key has already been added. Key: {0}", key));
				}
				dictionaryNode = next;
			}
			ListDictionary.DictionaryNode dictionaryNode2 = new ListDictionary.DictionaryNode();
			dictionaryNode2.key = key;
			dictionaryNode2.value = value;
			if (dictionaryNode != null)
			{
				dictionaryNode.next = dictionaryNode2;
			}
			else
			{
				this.head = dictionaryNode2;
			}
			this.count++;
		}

		// Token: 0x06002654 RID: 9812 RVA: 0x00086194 File Offset: 0x00084394
		public void Clear()
		{
			this.count = 0;
			this.head = null;
			this.version++;
		}

		// Token: 0x06002655 RID: 9813 RVA: 0x000861B4 File Offset: 0x000843B4
		public bool Contains(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002656 RID: 9814 RVA: 0x00086210 File Offset: 0x00084410
		public void CopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException("array");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index", index, "Non-negative number required.");
			}
			if (array.Length - index < this.count)
			{
				throw new ArgumentException("Insufficient space in the target location to copy the information.");
			}
			for (ListDictionary.DictionaryNode next = this.head; next != null; next = next.next)
			{
				array.SetValue(new DictionaryEntry(next.key, next.value), index);
				index++;
			}
		}

		// Token: 0x06002657 RID: 9815 RVA: 0x00086295 File Offset: 0x00084495
		public IDictionaryEnumerator GetEnumerator()
		{
			return new ListDictionary.NodeEnumerator(this);
		}

		// Token: 0x06002658 RID: 9816 RVA: 0x00086295 File Offset: 0x00084495
		IEnumerator IEnumerable.GetEnumerator()
		{
			return new ListDictionary.NodeEnumerator(this);
		}

		// Token: 0x06002659 RID: 9817 RVA: 0x000862A0 File Offset: 0x000844A0
		public void Remove(object key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			this.version++;
			ListDictionary.DictionaryNode dictionaryNode = null;
			ListDictionary.DictionaryNode next;
			for (next = this.head; next != null; next = next.next)
			{
				object key2 = next.key;
				if ((this.comparer == null) ? key2.Equals(key) : (this.comparer.Compare(key2, key) == 0))
				{
					break;
				}
				dictionaryNode = next;
			}
			if (next == null)
			{
				return;
			}
			if (next == this.head)
			{
				this.head = next.next;
			}
			else
			{
				dictionaryNode.next = next.next;
			}
			this.count--;
		}

		// Token: 0x040014EA RID: 5354
		private ListDictionary.DictionaryNode head;

		// Token: 0x040014EB RID: 5355
		private int version;

		// Token: 0x040014EC RID: 5356
		private int count;

		// Token: 0x040014ED RID: 5357
		private readonly IComparer comparer;

		// Token: 0x040014EE RID: 5358
		[NonSerialized]
		private object _syncRoot;

		// Token: 0x020004A8 RID: 1192
		private class NodeEnumerator : IDictionaryEnumerator, IEnumerator
		{
			// Token: 0x0600265A RID: 9818 RVA: 0x0008633F File Offset: 0x0008453F
			public NodeEnumerator(ListDictionary list)
			{
				this._list = list;
				this._version = list.version;
				this._start = true;
				this._current = null;
			}

			// Token: 0x170007BE RID: 1982
			// (get) Token: 0x0600265B RID: 9819 RVA: 0x00086368 File Offset: 0x00084568
			public object Current
			{
				get
				{
					return this.Entry;
				}
			}

			// Token: 0x170007BF RID: 1983
			// (get) Token: 0x0600265C RID: 9820 RVA: 0x00086375 File Offset: 0x00084575
			public DictionaryEntry Entry
			{
				get
				{
					if (this._current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return new DictionaryEntry(this._current.key, this._current.value);
				}
			}

			// Token: 0x170007C0 RID: 1984
			// (get) Token: 0x0600265D RID: 9821 RVA: 0x000863A5 File Offset: 0x000845A5
			public object Key
			{
				get
				{
					if (this._current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this._current.key;
				}
			}

			// Token: 0x170007C1 RID: 1985
			// (get) Token: 0x0600265E RID: 9822 RVA: 0x000863C5 File Offset: 0x000845C5
			public object Value
			{
				get
				{
					if (this._current == null)
					{
						throw new InvalidOperationException("Enumeration has either not started or has already finished.");
					}
					return this._current.value;
				}
			}

			// Token: 0x0600265F RID: 9823 RVA: 0x000863E8 File Offset: 0x000845E8
			public bool MoveNext()
			{
				if (this._version != this._list.version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				if (this._start)
				{
					this._current = this._list.head;
					this._start = false;
				}
				else if (this._current != null)
				{
					this._current = this._current.next;
				}
				return this._current != null;
			}

			// Token: 0x06002660 RID: 9824 RVA: 0x00086457 File Offset: 0x00084657
			public void Reset()
			{
				if (this._version != this._list.version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this._start = true;
				this._current = null;
			}

			// Token: 0x040014EF RID: 5359
			private ListDictionary _list;

			// Token: 0x040014F0 RID: 5360
			private ListDictionary.DictionaryNode _current;

			// Token: 0x040014F1 RID: 5361
			private int _version;

			// Token: 0x040014F2 RID: 5362
			private bool _start;
		}

		// Token: 0x020004A9 RID: 1193
		private class NodeKeyValueCollection : ICollection, IEnumerable
		{
			// Token: 0x06002661 RID: 9825 RVA: 0x00086485 File Offset: 0x00084685
			public NodeKeyValueCollection(ListDictionary list, bool isKeys)
			{
				this._list = list;
				this._isKeys = isKeys;
			}

			// Token: 0x06002662 RID: 9826 RVA: 0x0008649C File Offset: 0x0008469C
			void ICollection.CopyTo(Array array, int index)
			{
				if (array == null)
				{
					throw new ArgumentNullException("array");
				}
				if (index < 0)
				{
					throw new ArgumentOutOfRangeException("index", index, "Non-negative number required.");
				}
				for (ListDictionary.DictionaryNode dictionaryNode = this._list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
				{
					array.SetValue(this._isKeys ? dictionaryNode.key : dictionaryNode.value, index);
					index++;
				}
			}

			// Token: 0x170007C2 RID: 1986
			// (get) Token: 0x06002663 RID: 9827 RVA: 0x0008650C File Offset: 0x0008470C
			int ICollection.Count
			{
				get
				{
					int num = 0;
					for (ListDictionary.DictionaryNode dictionaryNode = this._list.head; dictionaryNode != null; dictionaryNode = dictionaryNode.next)
					{
						num++;
					}
					return num;
				}
			}

			// Token: 0x170007C3 RID: 1987
			// (get) Token: 0x06002664 RID: 9828 RVA: 0x00003062 File Offset: 0x00001262
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170007C4 RID: 1988
			// (get) Token: 0x06002665 RID: 9829 RVA: 0x00086538 File Offset: 0x00084738
			object ICollection.SyncRoot
			{
				get
				{
					return this._list.SyncRoot;
				}
			}

			// Token: 0x06002666 RID: 9830 RVA: 0x00086545 File Offset: 0x00084745
			IEnumerator IEnumerable.GetEnumerator()
			{
				return new ListDictionary.NodeKeyValueCollection.NodeKeyValueEnumerator(this._list, this._isKeys);
			}

			// Token: 0x040014F3 RID: 5363
			private ListDictionary _list;

			// Token: 0x040014F4 RID: 5364
			private bool _isKeys;

			// Token: 0x020004AA RID: 1194
			private class NodeKeyValueEnumerator : IEnumerator
			{
				// Token: 0x06002667 RID: 9831 RVA: 0x00086558 File Offset: 0x00084758
				public NodeKeyValueEnumerator(ListDictionary list, bool isKeys)
				{
					this._list = list;
					this._isKeys = isKeys;
					this._version = list.version;
					this._start = true;
					this._current = null;
				}

				// Token: 0x170007C5 RID: 1989
				// (get) Token: 0x06002668 RID: 9832 RVA: 0x00086588 File Offset: 0x00084788
				public object Current
				{
					get
					{
						if (this._current == null)
						{
							throw new InvalidOperationException("Enumeration has either not started or has already finished.");
						}
						if (!this._isKeys)
						{
							return this._current.value;
						}
						return this._current.key;
					}
				}

				// Token: 0x06002669 RID: 9833 RVA: 0x000865BC File Offset: 0x000847BC
				public bool MoveNext()
				{
					if (this._version != this._list.version)
					{
						throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
					}
					if (this._start)
					{
						this._current = this._list.head;
						this._start = false;
					}
					else if (this._current != null)
					{
						this._current = this._current.next;
					}
					return this._current != null;
				}

				// Token: 0x0600266A RID: 9834 RVA: 0x0008662B File Offset: 0x0008482B
				public void Reset()
				{
					if (this._version != this._list.version)
					{
						throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
					}
					this._start = true;
					this._current = null;
				}

				// Token: 0x040014F5 RID: 5365
				private ListDictionary _list;

				// Token: 0x040014F6 RID: 5366
				private ListDictionary.DictionaryNode _current;

				// Token: 0x040014F7 RID: 5367
				private int _version;

				// Token: 0x040014F8 RID: 5368
				private bool _isKeys;

				// Token: 0x040014F9 RID: 5369
				private bool _start;
			}
		}

		// Token: 0x020004AB RID: 1195
		[Serializable]
		public class DictionaryNode
		{
			// Token: 0x040014FA RID: 5370
			public object key;

			// Token: 0x040014FB RID: 5371
			public object value;

			// Token: 0x040014FC RID: 5372
			public ListDictionary.DictionaryNode next;
		}
	}
}
