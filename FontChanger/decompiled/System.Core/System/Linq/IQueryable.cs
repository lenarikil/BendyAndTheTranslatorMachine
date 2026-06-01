using System;
using System.Collections;
using System.Linq.Expressions;

namespace System.Linq
{
	// Token: 0x02000074 RID: 116
	public interface IQueryable : IEnumerable
	{
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000281 RID: 641
		Expression Expression { get; }

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000282 RID: 642
		Type ElementType { get; }

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000283 RID: 643
		IQueryProvider Provider { get; }
	}
}
