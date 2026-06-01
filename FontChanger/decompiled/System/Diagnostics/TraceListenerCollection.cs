using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x02000232 RID: 562
	public class TraceListenerCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x060010BF RID: 4287 RVA: 0x00049171 File Offset: 0x00047371
		internal TraceListenerCollection()
		{
			this.list = new ArrayList(1);
		}

		// Token: 0x170002CB RID: 715
		public TraceListener this[int i]
		{
			get
			{
				return (TraceListener)this.list[i];
			}
			set
			{
				this.InitializeListener(value);
				this.list[i] = value;
			}
		}

		// Token: 0x170002CC RID: 716
		public TraceListener this[string name]
		{
			get
			{
				foreach (object obj in this)
				{
					TraceListener traceListener = (TraceListener)obj;
					if (traceListener.Name == name)
					{
						return traceListener;
					}
				}
				return null;
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x00049214 File Offset: 0x00047414
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x060010C4 RID: 4292 RVA: 0x00049224 File Offset: 0x00047424
		public int Add(TraceListener listener)
		{
			this.InitializeListener(listener);
			object critSec = TraceInternal.critSec;
			int num;
			lock (critSec)
			{
				num = this.list.Add(listener);
			}
			return num;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x00049274 File Offset: 0x00047474
		public void AddRange(TraceListener[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x000492A8 File Offset: 0x000474A8
		public void AddRange(TraceListenerCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x060010C7 RID: 4295 RVA: 0x000492E4 File Offset: 0x000474E4
		public void Clear()
		{
			this.list = new ArrayList();
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x000492F1 File Offset: 0x000474F1
		public bool Contains(TraceListener listener)
		{
			return ((IList)this).Contains(listener);
		}

		// Token: 0x060010C9 RID: 4297 RVA: 0x000492FA File Offset: 0x000474FA
		public void CopyTo(TraceListener[] listeners, int index)
		{
			((ICollection)this).CopyTo(listeners, index);
		}

		// Token: 0x060010CA RID: 4298 RVA: 0x00049304 File Offset: 0x00047504
		public IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x00049311 File Offset: 0x00047511
		internal void InitializeListener(TraceListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			listener.IndentSize = TraceInternal.IndentSize;
			listener.IndentLevel = TraceInternal.IndentLevel;
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x00049337 File Offset: 0x00047537
		public int IndexOf(TraceListener listener)
		{
			return ((IList)this).IndexOf(listener);
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x00049340 File Offset: 0x00047540
		public void Insert(int index, TraceListener listener)
		{
			this.InitializeListener(listener);
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Insert(index, listener);
			}
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x00049390 File Offset: 0x00047590
		public void Remove(TraceListener listener)
		{
			((IList)this).Remove(listener);
		}

		// Token: 0x060010CF RID: 4303 RVA: 0x0004939C File Offset: 0x0004759C
		public void Remove(string name)
		{
			TraceListener traceListener = this[name];
			if (traceListener != null)
			{
				((IList)this).Remove(traceListener);
			}
		}

		// Token: 0x060010D0 RID: 4304 RVA: 0x000493BC File Offset: 0x000475BC
		public void RemoveAt(int index)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.RemoveAt(index);
			}
		}

		// Token: 0x170002CE RID: 718
		object IList.this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				TraceListener traceListener = value as TraceListener;
				if (traceListener == null)
				{
					throw new ArgumentException(SR.GetString("Only TraceListeners can be added to a TraceListenerCollection."), "value");
				}
				this.InitializeListener(traceListener);
				this.list[index] = traceListener;
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x060010D4 RID: 4308 RVA: 0x00003062 File Offset: 0x00001262
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x00049454 File Offset: 0x00047654
		int IList.Add(object value)
		{
			TraceListener traceListener = value as TraceListener;
			if (traceListener == null)
			{
				throw new ArgumentException(SR.GetString("Only TraceListeners can be added to a TraceListenerCollection."), "value");
			}
			this.InitializeListener(traceListener);
			object critSec = TraceInternal.critSec;
			int num;
			lock (critSec)
			{
				num = this.list.Add(value);
			}
			return num;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x000494C4 File Offset: 0x000476C4
		bool IList.Contains(object value)
		{
			return this.list.Contains(value);
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x000494D2 File Offset: 0x000476D2
		int IList.IndexOf(object value)
		{
			return this.list.IndexOf(value);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x000494E0 File Offset: 0x000476E0
		void IList.Insert(int index, object value)
		{
			TraceListener traceListener = value as TraceListener;
			if (traceListener == null)
			{
				throw new ArgumentException(SR.GetString("Only TraceListeners can be added to a TraceListenerCollection."), "value");
			}
			this.InitializeListener(traceListener);
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Insert(index, value);
			}
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0004954C File Offset: 0x0004774C
		void IList.Remove(object value)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Remove(value);
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x000075E1 File Offset: 0x000057E1
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0000390E File Offset: 0x00001B0E
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x00049594 File Offset: 0x00047794
		void ICollection.CopyTo(Array array, int index)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.CopyTo(array, index);
			}
		}

		// Token: 0x040009FB RID: 2555
		private ArrayList list;
	}
}
