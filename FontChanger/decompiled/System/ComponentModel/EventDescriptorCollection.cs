using System;
using System.Collections;
using System.Collections.Generic;

namespace System.ComponentModel
{
	// Token: 0x020003A7 RID: 935
	public class EventDescriptorCollection : ICollection, IEnumerable, IList
	{
		// Token: 0x06001E8B RID: 7819 RVA: 0x0006C2E8 File Offset: 0x0006A4E8
		public EventDescriptorCollection(EventDescriptor[] events)
		{
			if (events == null)
			{
				this._events = Array.Empty<EventDescriptor>();
			}
			else
			{
				this._events = events;
				this.Count = events.Length;
			}
			this._eventsOwned = true;
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x0006C317 File Offset: 0x0006A517
		public EventDescriptorCollection(EventDescriptor[] events, bool readOnly)
			: this(events)
		{
			this._readOnly = readOnly;
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x0006C327 File Offset: 0x0006A527
		private EventDescriptorCollection(EventDescriptor[] events, int eventCount, string[] namedSort, IComparer comparer)
		{
			this._eventsOwned = false;
			if (namedSort != null)
			{
				this._namedSort = (string[])namedSort.Clone();
			}
			this._comparer = comparer;
			this._events = events;
			this.Count = eventCount;
			this._needSort = true;
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001E8E RID: 7822 RVA: 0x0006C367 File Offset: 0x0006A567
		// (set) Token: 0x06001E8F RID: 7823 RVA: 0x0006C36F File Offset: 0x0006A56F
		public int Count { get; private set; }

		// Token: 0x1700062F RID: 1583
		public virtual EventDescriptor this[int index]
		{
			get
			{
				if (index >= this.Count)
				{
					throw new IndexOutOfRangeException();
				}
				this.EnsureEventsOwned();
				return this._events[index];
			}
		}

		// Token: 0x17000630 RID: 1584
		public virtual EventDescriptor this[string name]
		{
			get
			{
				return this.Find(name, false);
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x0006C3A4 File Offset: 0x0006A5A4
		public int Add(EventDescriptor value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.Count + 1);
			EventDescriptor[] events = this._events;
			int count = this.Count;
			this.Count = count + 1;
			events[count] = value;
			return this.Count - 1;
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x0006C3EE File Offset: 0x0006A5EE
		public void Clear()
		{
			if (this._readOnly)
			{
				throw new NotSupportedException();
			}
			this.Count = 0;
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x0006C405 File Offset: 0x0006A605
		public bool Contains(EventDescriptor value)
		{
			return this.IndexOf(value) >= 0;
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x0006C414 File Offset: 0x0006A614
		void ICollection.CopyTo(Array array, int index)
		{
			this.EnsureEventsOwned();
			Array.Copy(this._events, 0, array, index, this.Count);
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x0006C430 File Offset: 0x0006A630
		private void EnsureEventsOwned()
		{
			if (!this._eventsOwned)
			{
				this._eventsOwned = true;
				if (this._events != null)
				{
					EventDescriptor[] array = new EventDescriptor[this.Count];
					Array.Copy(this._events, 0, array, 0, this.Count);
					this._events = array;
				}
			}
			if (this._needSort)
			{
				this._needSort = false;
				this.InternalSort(this._namedSort);
			}
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x0006C498 File Offset: 0x0006A698
		private void EnsureSize(int sizeNeeded)
		{
			if (sizeNeeded <= this._events.Length)
			{
				return;
			}
			if (this._events.Length == 0)
			{
				this.Count = 0;
				this._events = new EventDescriptor[sizeNeeded];
				return;
			}
			this.EnsureEventsOwned();
			EventDescriptor[] array = new EventDescriptor[Math.Max(sizeNeeded, this._events.Length * 2)];
			Array.Copy(this._events, 0, array, 0, this.Count);
			this._events = array;
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x0006C508 File Offset: 0x0006A708
		public virtual EventDescriptor Find(string name, bool ignoreCase)
		{
			EventDescriptor eventDescriptor = null;
			if (ignoreCase)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (string.Equals(this._events[i].Name, name, StringComparison.OrdinalIgnoreCase))
					{
						eventDescriptor = this._events[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.Count; j++)
				{
					if (string.Equals(this._events[j].Name, name, StringComparison.Ordinal))
					{
						eventDescriptor = this._events[j];
						break;
					}
				}
			}
			return eventDescriptor;
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x0006C581 File Offset: 0x0006A781
		public int IndexOf(EventDescriptor value)
		{
			return Array.IndexOf<EventDescriptor>(this._events, value, 0, this.Count);
		}

		// Token: 0x06001E9A RID: 7834 RVA: 0x0006C598 File Offset: 0x0006A798
		public void Insert(int index, EventDescriptor value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.Count + 1);
			if (index < this.Count)
			{
				Array.Copy(this._events, index, this._events, index + 1, this.Count - index);
			}
			this._events[index] = value;
			int count = this.Count;
			this.Count = count + 1;
		}

		// Token: 0x06001E9B RID: 7835 RVA: 0x0006C600 File Offset: 0x0006A800
		public void Remove(EventDescriptor value)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException();
			}
			int num = this.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x06001E9C RID: 7836 RVA: 0x0006C630 File Offset: 0x0006A830
		public void RemoveAt(int index)
		{
			if (this._readOnly)
			{
				throw new NotSupportedException();
			}
			if (index < this.Count - 1)
			{
				Array.Copy(this._events, index + 1, this._events, index, this.Count - index - 1);
			}
			this._events[this.Count - 1] = null;
			int count = this.Count;
			this.Count = count - 1;
		}

		// Token: 0x06001E9D RID: 7837 RVA: 0x0006C695 File Offset: 0x0006A895
		public IEnumerator GetEnumerator()
		{
			if (this._events.Length == this.Count)
			{
				return this._events.GetEnumerator();
			}
			return new EventDescriptorCollection.ArraySubsetEnumerator(this._events, this.Count);
		}

		// Token: 0x06001E9E RID: 7838 RVA: 0x0006C6C4 File Offset: 0x0006A8C4
		public virtual EventDescriptorCollection Sort()
		{
			return new EventDescriptorCollection(this._events, this.Count, this._namedSort, this._comparer);
		}

		// Token: 0x06001E9F RID: 7839 RVA: 0x0006C6E3 File Offset: 0x0006A8E3
		public virtual EventDescriptorCollection Sort(string[] names)
		{
			return new EventDescriptorCollection(this._events, this.Count, names, this._comparer);
		}

		// Token: 0x06001EA0 RID: 7840 RVA: 0x0006C6FD File Offset: 0x0006A8FD
		public virtual EventDescriptorCollection Sort(string[] names, IComparer comparer)
		{
			return new EventDescriptorCollection(this._events, this.Count, names, comparer);
		}

		// Token: 0x06001EA1 RID: 7841 RVA: 0x0006C712 File Offset: 0x0006A912
		public virtual EventDescriptorCollection Sort(IComparer comparer)
		{
			return new EventDescriptorCollection(this._events, this.Count, this._namedSort, comparer);
		}

		// Token: 0x06001EA2 RID: 7842 RVA: 0x0006C72C File Offset: 0x0006A92C
		protected void InternalSort(string[] names)
		{
			if (this._events.Length == 0)
			{
				return;
			}
			this.InternalSort(this._comparer);
			if (names != null && names.Length != 0)
			{
				List<EventDescriptor> list = new List<EventDescriptor>(this._events);
				int num = 0;
				int num2 = this._events.Length;
				for (int i = 0; i < names.Length; i++)
				{
					for (int j = 0; j < num2; j++)
					{
						EventDescriptor eventDescriptor = list[j];
						if (eventDescriptor != null && eventDescriptor.Name.Equals(names[i]))
						{
							this._events[num++] = eventDescriptor;
							list[j] = null;
							break;
						}
					}
				}
				for (int k = 0; k < num2; k++)
				{
					if (list[k] != null)
					{
						this._events[num++] = list[k];
					}
				}
			}
		}

		// Token: 0x06001EA3 RID: 7843 RVA: 0x0006C7F7 File Offset: 0x0006A9F7
		protected void InternalSort(IComparer sorter)
		{
			if (sorter == null)
			{
				TypeDescriptor.SortDescriptorArray(this);
				return;
			}
			Array.Sort(this._events, sorter);
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x00003062 File Offset: 0x00001262
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x06001EA5 RID: 7845 RVA: 0x00002F6A File Offset: 0x0000116A
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x0006C80F File Offset: 0x0006AA0F
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x0006C817 File Offset: 0x0006AA17
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000634 RID: 1588
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (this._readOnly)
				{
					throw new NotSupportedException();
				}
				if (index >= this.Count)
				{
					throw new IndexOutOfRangeException();
				}
				this.EnsureEventsOwned();
				this._events[index] = (EventDescriptor)value;
			}
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x0006C85B File Offset: 0x0006AA5B
		int IList.Add(object value)
		{
			return this.Add((EventDescriptor)value);
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x0006C869 File Offset: 0x0006AA69
		bool IList.Contains(object value)
		{
			return this.Contains((EventDescriptor)value);
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x0006C877 File Offset: 0x0006AA77
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x0006C87F File Offset: 0x0006AA7F
		int IList.IndexOf(object value)
		{
			return this.IndexOf((EventDescriptor)value);
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x0006C88D File Offset: 0x0006AA8D
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (EventDescriptor)value);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x0006C89C File Offset: 0x0006AA9C
		void IList.Remove(object value)
		{
			this.Remove((EventDescriptor)value);
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x0006C8AA File Offset: 0x0006AAAA
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001EB1 RID: 7857 RVA: 0x0006C8B3 File Offset: 0x0006AAB3
		bool IList.IsReadOnly
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x0006C8B3 File Offset: 0x0006AAB3
		bool IList.IsFixedSize
		{
			get
			{
				return this._readOnly;
			}
		}

		// Token: 0x04000F39 RID: 3897
		private EventDescriptor[] _events;

		// Token: 0x04000F3A RID: 3898
		private string[] _namedSort;

		// Token: 0x04000F3B RID: 3899
		private readonly IComparer _comparer;

		// Token: 0x04000F3C RID: 3900
		private bool _eventsOwned;

		// Token: 0x04000F3D RID: 3901
		private bool _needSort;

		// Token: 0x04000F3E RID: 3902
		private readonly bool _readOnly;

		// Token: 0x04000F3F RID: 3903
		public static readonly EventDescriptorCollection Empty = new EventDescriptorCollection(null, true);

		// Token: 0x020003A8 RID: 936
		private class ArraySubsetEnumerator : IEnumerator
		{
			// Token: 0x06001EB4 RID: 7860 RVA: 0x0006C8C9 File Offset: 0x0006AAC9
			public ArraySubsetEnumerator(Array array, int count)
			{
				this._array = array;
				this._total = count;
				this._current = -1;
			}

			// Token: 0x06001EB5 RID: 7861 RVA: 0x0006C8E6 File Offset: 0x0006AAE6
			public bool MoveNext()
			{
				if (this._current < this._total - 1)
				{
					this._current++;
					return true;
				}
				return false;
			}

			// Token: 0x06001EB6 RID: 7862 RVA: 0x0006C909 File Offset: 0x0006AB09
			public void Reset()
			{
				this._current = -1;
			}

			// Token: 0x17000637 RID: 1591
			// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x0006C912 File Offset: 0x0006AB12
			public object Current
			{
				get
				{
					if (this._current == -1)
					{
						throw new InvalidOperationException();
					}
					return this._array.GetValue(this._current);
				}
			}

			// Token: 0x04000F41 RID: 3905
			private readonly Array _array;

			// Token: 0x04000F42 RID: 3906
			private readonly int _total;

			// Token: 0x04000F43 RID: 3907
			private int _current;
		}
	}
}
