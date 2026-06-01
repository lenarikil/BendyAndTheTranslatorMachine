using System;

namespace InControl
{
	// Token: 0x020003CD RID: 973
	internal class RingBuffer<T>
	{
		// Token: 0x060024C4 RID: 9412 RVA: 0x000DB718 File Offset: 0x000D9918
		public RingBuffer(int size)
		{
			if (size <= 0)
			{
				throw new ArgumentException("RingBuffer size must be 1 or greater.");
			}
			this.size = size + 1;
			this.data = new T[this.size];
			this.head = 0;
			this.tail = 0;
			this.sync = new object();
		}

		// Token: 0x060024C5 RID: 9413 RVA: 0x000DB770 File Offset: 0x000D9970
		public void Enqueue(T value)
		{
			object obj = this.sync;
			lock (obj)
			{
				if (this.size > 1)
				{
					this.head = (this.head + 1) % this.size;
					if (this.head == this.tail)
					{
						this.tail = (this.tail + 1) % this.size;
					}
				}
				this.data[this.head] = value;
			}
		}

		// Token: 0x060024C6 RID: 9414 RVA: 0x000DB800 File Offset: 0x000D9A00
		public T Dequeue()
		{
			object obj = this.sync;
			T t;
			lock (obj)
			{
				if (this.size > 1 && this.tail != this.head)
				{
					this.tail = (this.tail + 1) % this.size;
				}
				t = this.data[this.tail];
			}
			return t;
		}

		// Token: 0x04001E91 RID: 7825
		private int size;

		// Token: 0x04001E92 RID: 7826
		private T[] data;

		// Token: 0x04001E93 RID: 7827
		private int head;

		// Token: 0x04001E94 RID: 7828
		private int tail;

		// Token: 0x04001E95 RID: 7829
		private object sync;
	}
}
