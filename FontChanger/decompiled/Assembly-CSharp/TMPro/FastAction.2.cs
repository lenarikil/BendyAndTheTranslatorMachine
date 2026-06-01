using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x02000270 RID: 624
	public class FastAction<A>
	{
		// Token: 0x06001ACC RID: 6860 RVA: 0x00089966 File Offset: 0x00087B66
		public void Add(Action<A> rhs)
		{
			if (this.lookup.ContainsKey(rhs))
			{
				return;
			}
			this.lookup[rhs] = this.delegates.AddLast(rhs);
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x00089990 File Offset: 0x00087B90
		public void Remove(Action<A> rhs)
		{
			LinkedListNode<Action<A>> linkedListNode;
			if (this.lookup.TryGetValue(rhs, out linkedListNode))
			{
				this.lookup.Remove(rhs);
				this.delegates.Remove(linkedListNode);
			}
		}

		// Token: 0x06001ACE RID: 6862 RVA: 0x000899C8 File Offset: 0x00087BC8
		public void Call(A a)
		{
			for (LinkedListNode<Action<A>> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				linkedListNode.Value(a);
			}
		}

		// Token: 0x040016DB RID: 5851
		private LinkedList<Action<A>> delegates = new LinkedList<Action<A>>();

		// Token: 0x040016DC RID: 5852
		private Dictionary<Action<A>, LinkedListNode<Action<A>>> lookup = new Dictionary<Action<A>, LinkedListNode<Action<A>>>();
	}
}
