using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000272 RID: 626
	public class FastAction<A, B, C>
	{
		// Token: 0x06001AD4 RID: 6868 RVA: 0x00089AC8 File Offset: 0x00087CC8
		public void Add(Action<A, B, C> rhs)
		{
			if (this.lookup.ContainsKey(rhs))
			{
				return;
			}
			this.lookup[rhs] = this.delegates.AddLast(rhs);
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x00089AF4 File Offset: 0x00087CF4
		public void Remove(Action<A, B, C> rhs)
		{
			LinkedListNode<Action<A, B, C>> linkedListNode;
			if (this.lookup.TryGetValue(rhs, out linkedListNode))
			{
				this.lookup.Remove(rhs);
				this.delegates.Remove(linkedListNode);
			}
		}

		// Token: 0x06001AD6 RID: 6870 RVA: 0x00089B2C File Offset: 0x00087D2C
		public void Call(A a, B b, C c)
		{
			for (LinkedListNode<Action<A, B, C>> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				linkedListNode.Value(a, b, c);
			}
		}

		// Token: 0x040016DF RID: 5855
		private LinkedList<Action<A, B, C>> delegates = new LinkedList<Action<A, B, C>>();

		// Token: 0x040016E0 RID: 5856
		private Dictionary<Action<A, B, C>, LinkedListNode<Action<A, B, C>>> lookup = new Dictionary<Action<A, B, C>, LinkedListNode<Action<A, B, C>>>();
	}
}
