using System;
using System.Collections.Generic;

namespace TMPro
{
	// Token: 0x0200026F RID: 623
	public class FastAction
	{
		// Token: 0x06001AC8 RID: 6856 RVA: 0x000898B6 File Offset: 0x00087AB6
		public void Add(Action rhs)
		{
			if (this.lookup.ContainsKey(rhs))
			{
				return;
			}
			this.lookup[rhs] = this.delegates.AddLast(rhs);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x000898E0 File Offset: 0x00087AE0
		public void Remove(Action rhs)
		{
			LinkedListNode<Action> linkedListNode;
			if (this.lookup.TryGetValue(rhs, out linkedListNode))
			{
				this.lookup.Remove(rhs);
				this.delegates.Remove(linkedListNode);
			}
		}

		// Token: 0x06001ACA RID: 6858 RVA: 0x00089918 File Offset: 0x00087B18
		public void Call()
		{
			for (LinkedListNode<Action> linkedListNode = this.delegates.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				linkedListNode.Value();
			}
		}

		// Token: 0x040016D9 RID: 5849
		private LinkedList<Action> delegates = new LinkedList<Action>();

		// Token: 0x040016DA RID: 5850
		private Dictionary<Action, LinkedListNode<Action>> lookup = new Dictionary<Action, LinkedListNode<Action>>();
	}
}
