using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000271 RID: 625
	public class FastAction<A, B>
	{
		// Token: 0x06001AD0 RID: 6864 RVA: 0x00089A17 File Offset: 0x00087C17
		public void Add(Action<A, B> rhs)
		{
			if (this.lookup.ContainsKey(rhs))
			{
				return;
			}
			this.lookup[rhs] = this.delegates.AddLast(rhs);
		}

		// Token: 0x06001AD1 RID: 6865 RVA: 0x00089A40 File Offset: 0x00087C40
		public void Remove(Action<A, B> rhs)
		{
			LinkedListNode<Action<A, B>> linkedListNode;
			if (this.lookup.TryGetValue(rhs, out linkedListNode))
			{
				this.lookup.Remove(rhs);
				this.delegates.Remove(linkedListNode);
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x00089A78 File Offset: 0x00087C78
		public void Call(A a, B b)
		{
			for (LinkedListNode<Action<A, B>> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				linkedListNode.Value(a, b);
			}
		}

		// Token: 0x040016DD RID: 5853
		private LinkedList<Action<A, B>> delegates = new LinkedList<Action<A, B>>();

		// Token: 0x040016DE RID: 5854
		private Dictionary<Action<A, B>, LinkedListNode<Action<A, B>>> lookup = new Dictionary<Action<A, B>, LinkedListNode<Action<A, B>>>();
	}
}
