using System;
using System.Collections;
using UnityEngine;

namespace ProBuilder2.Common
{
	// Token: 0x02000034 RID: 52
	public class pb_ObjectPool<T> where T : Object, new()
	{
		// Token: 0x06000198 RID: 408 RVA: 0x000165CC File Offset: 0x000149CC
		public pb_ObjectPool(int initialSize, int desiredSize, Func<T> constructor, Action<T> destructor)
		{
			this.constructor = constructor;
			Action<T> action;
			if (destructor == null)
			{
				action = new Action<T>(pb_ObjectPool<T>.DestroyObject);
			}
			else
			{
				action = destructor;
			}
			this.destructor = action;
			this.desiredSize = desiredSize;
			int num = 0;
			while (num < initialSize && num < desiredSize)
			{
				this.pool.Enqueue((constructor == null) ? new T() : constructor());
				num++;
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00016668 File Offset: 0x00014A68
		public T Get()
		{
			T t = ((this.pool.Count <= 0) ? ((T)((object)null)) : ((T)((object)this.pool.Dequeue())));
			if (t == null)
			{
				t = ((this.constructor != null) ? this.constructor() : new T());
			}
			return t;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000166D5 File Offset: 0x00014AD5
		public void Put(T obj)
		{
			if (this.pool.Count < this.desiredSize)
			{
				this.pool.Enqueue(obj);
			}
			else
			{
				Object.DestroyImmediate(obj);
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00016710 File Offset: 0x00014B10
		public void Empty()
		{
			int count = this.pool.Count;
			for (int i = 0; i < count; i++)
			{
				if (this.destructor != null)
				{
					this.destructor((T)((object)this.pool.Dequeue()));
				}
				else
				{
					pb_ObjectPool<T>.DestroyObject((T)((object)this.pool.Dequeue()));
				}
			}
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0001677B File Offset: 0x00014B7B
		private static void DestroyObject(T obj)
		{
			Object.DestroyImmediate(obj);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00016788 File Offset: 0x00014B88
		private void OnDestroy()
		{
			this.Empty();
		}

		// Token: 0x04000141 RID: 321
		public int desiredSize;

		// Token: 0x04000142 RID: 322
		public Func<T> constructor;

		// Token: 0x04000143 RID: 323
		public Action<T> destructor;

		// Token: 0x04000144 RID: 324
		private Queue pool = new Queue();
	}
}
