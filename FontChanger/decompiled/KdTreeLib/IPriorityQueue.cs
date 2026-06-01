using System;

namespace KdTree
{
	// Token: 0x02000004 RID: 4
	public interface IPriorityQueue<TItem, TPriority>
	{
		// Token: 0x06000008 RID: 8
		void Enqueue(TItem item, TPriority priority);

		// Token: 0x06000009 RID: 9
		TItem Dequeue();

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000A RID: 10
		int Count { get; }
	}
}
