using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x020002A7 RID: 679
	internal class TMP_ObjectPool<T> where T : new()
	{
		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06001D1F RID: 7455 RVA: 0x000A43AE File Offset: 0x000A25AE
		// (set) Token: 0x06001D20 RID: 7456 RVA: 0x000A43B6 File Offset: 0x000A25B6
		public int countAll { get; private set; }

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06001D21 RID: 7457 RVA: 0x000A43BF File Offset: 0x000A25BF
		public int countActive
		{
			get
			{
				return this.countAll - this.countInactive;
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x000A43CE File Offset: 0x000A25CE
		public int countInactive
		{
			get
			{
				return this.m_Stack.Count;
			}
		}

		// Token: 0x06001D23 RID: 7459 RVA: 0x000A43DB File Offset: 0x000A25DB
		public TMP_ObjectPool(UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
		{
			this.m_ActionOnGet = actionOnGet;
			this.m_ActionOnRelease = actionOnRelease;
		}

		// Token: 0x06001D24 RID: 7460 RVA: 0x000A43FC File Offset: 0x000A25FC
		public T Get()
		{
			T t;
			if (this.m_Stack.Count == 0)
			{
				t = new T();
				int countAll = this.countAll;
				this.countAll = countAll + 1;
			}
			else
			{
				t = this.m_Stack.Pop();
			}
			if (this.m_ActionOnGet != null)
			{
				this.m_ActionOnGet(t);
			}
			return t;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x000A4450 File Offset: 0x000A2650
		public void Release(T element)
		{
			if (this.m_Stack.Count > 0 && this.m_Stack.Peek() == element)
			{
				Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
			}
			if (this.m_ActionOnRelease != null)
			{
				this.m_ActionOnRelease(element);
			}
			this.m_Stack.Push(element);
		}

		// Token: 0x040018D9 RID: 6361
		private readonly Stack<T> m_Stack = new Stack<T>();

		// Token: 0x040018DA RID: 6362
		private readonly UnityAction<T> m_ActionOnGet;

		// Token: 0x040018DB RID: 6363
		private readonly UnityAction<T> m_ActionOnRelease;
	}
}
