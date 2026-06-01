using System;
using System.Collections.Generic;

namespace InControl
{
	// Token: 0x020003CF RID: 975
	internal class ThreadSafeQueue<T>
	{
		// Token: 0x060024D1 RID: 9425 RVA: 0x000DBB40 File Offset: 0x000D9D40
		public ThreadSafeQueue()
		{
			this.sync = new object();
			this.data = new Queue<T>();
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x000DBB5E File Offset: 0x000D9D5E
		public ThreadSafeQueue(int capacity)
		{
			this.sync = new object();
			this.data = new Queue<T>(capacity);
		}

		// Token: 0x060024D3 RID: 9427 RVA: 0x000DBB80 File Offset: 0x000D9D80
		public void Enqueue(T item)
		{
			object obj = this.sync;
			lock (obj)
			{
				this.data.Enqueue(item);
			}
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x000DBBC8 File Offset: 0x000D9DC8
		public bool Dequeue(out T item)
		{
			object obj = this.sync;
			lock (obj)
			{
				if (this.data.Count > 0)
				{
					item = this.data.Dequeue();
					return true;
				}
			}
			item = default(T);
			return false;
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x000DBC30 File Offset: 0x000D9E30
		public T Dequeue()
		{
			object obj = this.sync;
			lock (obj)
			{
				if (this.data.Count > 0)
				{
					return this.data.Dequeue();
				}
			}
			return default(T);
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x000DBC94 File Offset: 0x000D9E94
		public int Dequeue(ref IList<T> list)
		{
			object obj = this.sync;
			int num;
			lock (obj)
			{
				int count = this.data.Count;
				for (int i = 0; i < count; i++)
				{
					list.Add(this.data.Dequeue());
				}
				num = count;
			}
			return num;
		}

		// Token: 0x04001E9A RID: 7834
		private object sync;

		// Token: 0x04001E9B RID: 7835
		private Queue<T> data;
	}
}
