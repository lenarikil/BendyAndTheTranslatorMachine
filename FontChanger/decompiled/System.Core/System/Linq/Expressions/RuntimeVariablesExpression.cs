using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Dynamic.Utils;
using System.Runtime.CompilerServices;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x02000295 RID: 661
	[DebuggerTypeProxy(typeof(Expression.RuntimeVariablesExpressionProxy))]
	public sealed class RuntimeVariablesExpression : Expression
	{
		// Token: 0x06001313 RID: 4883 RVA: 0x0003C75A File Offset: 0x0003A95A
		internal RuntimeVariablesExpression(ReadOnlyCollection<ParameterExpression> variables)
		{
			this.Variables = variables;
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x0003C769 File Offset: 0x0003A969
		public sealed override Type Type
		{
			get
			{
				return typeof(IRuntimeVariables);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x0003C775 File Offset: 0x0003A975
		public sealed override ExpressionType NodeType
		{
			get
			{
				return ExpressionType.RuntimeVariables;
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001316 RID: 4886 RVA: 0x0003C779 File Offset: 0x0003A979
		public ReadOnlyCollection<ParameterExpression> Variables { get; }

		// Token: 0x06001317 RID: 4887 RVA: 0x0003C781 File Offset: 0x0003A981
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitRuntimeVariables(this);
		}

		// Token: 0x06001318 RID: 4888 RVA: 0x0003C78A File Offset: 0x0003A98A
		public RuntimeVariablesExpression Update(IEnumerable<ParameterExpression> variables)
		{
			if (variables != null && ExpressionUtils.SameElements<ParameterExpression>(ref variables, this.Variables))
			{
				return this;
			}
			return Expression.RuntimeVariables(variables);
		}

		// Token: 0x06001319 RID: 4889 RVA: 0x0000235B File Offset: 0x0000055B
		internal RuntimeVariablesExpression()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
