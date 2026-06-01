using System;
using System.Diagnostics;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x02000269 RID: 617
	[DebuggerTypeProxy(typeof(Expression.LabelExpressionProxy))]
	public sealed class LabelExpression : Expression
	{
		// Token: 0x060011FB RID: 4603 RVA: 0x0003AE13 File Offset: 0x00039013
		internal LabelExpression(LabelTarget label, Expression defaultValue)
		{
			this.Target = label;
			this.DefaultValue = defaultValue;
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0003AE29 File Offset: 0x00039029
		public sealed override Type Type
		{
			get
			{
				return this.Target.Type;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x0003AE36 File Offset: 0x00039036
		public sealed override ExpressionType NodeType
		{
			get
			{
				return ExpressionType.Label;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0003AE3A File Offset: 0x0003903A
		public LabelTarget Target { get; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0003AE42 File Offset: 0x00039042
		public Expression DefaultValue { get; }

		// Token: 0x06001200 RID: 4608 RVA: 0x0003AE4A File Offset: 0x0003904A
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitLabel(this);
		}

		// Token: 0x06001201 RID: 4609 RVA: 0x0003AE53 File Offset: 0x00039053
		public LabelExpression Update(LabelTarget target, Expression defaultValue)
		{
			if (target == this.Target && defaultValue == this.DefaultValue)
			{
				return this;
			}
			return Expression.Label(target, defaultValue);
		}

		// Token: 0x06001202 RID: 4610 RVA: 0x0000235B File Offset: 0x0000055B
		internal LabelExpression()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
