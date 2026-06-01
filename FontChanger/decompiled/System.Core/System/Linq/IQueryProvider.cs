using System;
using System.Linq.Expressions;

namespace System.Linq
{
	// Token: 0x02000076 RID: 118
	public interface IQueryProvider
	{
		// Token: 0x06000284 RID: 644
		IQueryable CreateQuery(Expression expression);

		// Token: 0x06000285 RID: 645
		IQueryable<TElement> CreateQuery<TElement>(Expression expression);

		// Token: 0x06000286 RID: 646
		object Execute(Expression expression);

		// Token: 0x06000287 RID: 647
		TResult Execute<TResult>(Expression expression);
	}
}
