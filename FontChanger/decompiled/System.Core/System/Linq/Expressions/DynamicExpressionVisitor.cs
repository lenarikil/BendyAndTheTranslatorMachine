using System;
using System.Dynamic.Utils;

namespace System.Linq.Expressions
{
	// Token: 0x02000255 RID: 597
	public class DynamicExpressionVisitor : ExpressionVisitor
	{
		// Token: 0x06001088 RID: 4232 RVA: 0x00038308 File Offset: 0x00036508
		protected internal override Expression VisitDynamic(DynamicExpression node)
		{
			Expression[] array = ExpressionVisitorUtils.VisitArguments(this, node);
			if (array == null)
			{
				return node;
			}
			return node.Rewrite(array);
		}
	}
}
