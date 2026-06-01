using System;
using System.Diagnostics;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x02000274 RID: 628
	[DebuggerTypeProxy(typeof(Expression.LoopExpressionProxy))]
	public sealed class LoopExpression : Expression
	{
		// Token: 0x06001258 RID: 4696 RVA: 0x0003B4C3 File Offset: 0x000396C3
		internal LoopExpression(Expression body, LabelTarget @break, LabelTarget @continue)
		{
			this.Body = body;
			this.BreakLabel = @break;
			this.ContinueLabel = @continue;
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x0003B4E0 File Offset: 0x000396E0
		public sealed override Type Type
		{
			get
			{
				if (this.BreakLabel != null)
				{
					return this.BreakLabel.Type;
				}
				return typeof(void);
			}
		}

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0003B500 File Offset: 0x00039700
		public sealed override ExpressionType NodeType
		{
			get
			{
				return ExpressionType.Loop;
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x0003B504 File Offset: 0x00039704
		public Expression Body { get; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0003B50C File Offset: 0x0003970C
		public LabelTarget BreakLabel { get; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x0003B514 File Offset: 0x00039714
		public LabelTarget ContinueLabel { get; }

		// Token: 0x0600125E RID: 4702 RVA: 0x0003B51C File Offset: 0x0003971C
		protected internal override Expression Accept(ExpressionVisitor visitor)
		{
			return visitor.VisitLoop(this);
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0003B525 File Offset: 0x00039725
		public LoopExpression Update(LabelTarget breakLabel, LabelTarget continueLabel, Expression body)
		{
			if (breakLabel == this.BreakLabel && continueLabel == this.ContinueLabel && body == this.Body)
			{
				return this;
			}
			return Expression.Loop(body, breakLabel, continueLabel);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x0000235B File Offset: 0x0000055B
		internal LoopExpression()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
