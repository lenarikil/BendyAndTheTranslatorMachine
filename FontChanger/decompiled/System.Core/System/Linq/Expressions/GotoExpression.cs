using System;
using System.Diagnostics;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x0200025C RID: 604
	[DebuggerTypeProxy(typeof(Expression.GotoExpressionProxy))]
	public sealed class GotoExpression : Expression
	{
		// Token: 0x060011AF RID: 4527 RVA: 0x0003A875 File Offset: 0x00038A75
		internal GotoExpression(GotoExpressionKind kind, LabelTarget target, Expression value, Type type)
		{
			this.Kind = kind;
			this.Value = value;
			this.Target = target;
			this.Type = type;
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x060011B0 RID: 4528 RVA: 0x0003A89A File Offset: 0x00038A9A
		public sealed override Type Type { get; }

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x060011B1 RID: 4529 RVA: 0x0003A8A2 File Offset: 0x00038AA2
		public sealed override ExpressionType NodeType
		{
			get
			{
				return ExpressionType.Goto;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060011B2 RID: 4530 RVA: 0x0003A8A6 File Offset: 0x00038AA6
		public Expression Value { get; }

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060011B3 RID: 4531 RVA: 0x0003A8AE File Offset: 0x00038AAE
		public LabelTarget Target { get; }

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060011B4 RID: 4532 RVA: 0x0003A8B6 File Offset: 0x00038AB6
		public GotoExpressionKind Kind { get; }

		// Token: 0x060011B5 RID: 4533 RVA: 0x0003A8BE File Offset: 0x00038ABE
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitGoto(this);
		}

		// Token: 0x060011B6 RID: 4534 RVA: 0x0003A8C7 File Offset: 0x00038AC7
		public GotoExpression Update(LabelTarget target, Expression value)
		{
			if (target == this.Target && value == this.Value)
			{
				return this;
			}
			return Expression.MakeGoto(this.Kind, target, value, this.Type);
		}

		// Token: 0x060011B7 RID: 4535 RVA: 0x0000235B File Offset: 0x0000055B
		internal GotoExpression()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
