using System;
using System.Diagnostics;
using Unity;

namespace System.Linq.Expressions
{
	// Token: 0x0200023A RID: 570
	[DebuggerTypeProxy(typeof(Expression.CatchBlockProxy))]
	public sealed class CatchBlock
	{
		// Token: 0x06000FA2 RID: 4002 RVA: 0x00035626 File Offset: 0x00033826
		internal CatchBlock(Type test, ParameterExpression variable, Expression body, Expression filter)
		{
			this.Test = test;
			this.Variable = variable;
			this.Body = body;
			this.Filter = filter;
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000FA3 RID: 4003 RVA: 0x0003564B File Offset: 0x0003384B
		public ParameterExpression Variable { get; }

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00035653 File Offset: 0x00033853
		public Type Test { get; }

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000FA5 RID: 4005 RVA: 0x0003565B File Offset: 0x0003385B
		public Expression Body { get; }

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00035663 File Offset: 0x00033863
		public Expression Filter { get; }

		// Token: 0x06000FA7 RID: 4007 RVA: 0x0003566B File Offset: 0x0003386B
		public override string ToString()
		{
			return ExpressionStringBuilder.CatchBlockToString(this);
		}

		// Token: 0x06000FA8 RID: 4008 RVA: 0x00035673 File Offset: 0x00033873
		public CatchBlock Update(ParameterExpression variable, Expression filter, Expression body)
		{
			if (variable == this.Variable && filter == this.Filter && body == this.Body)
			{
				return this;
			}
			return Expression.MakeCatchBlock(this.Test, variable, body, filter);
		}

		// Token: 0x06000FA9 RID: 4009 RVA: 0x0000235B File Offset: 0x0000055B
		internal CatchBlock()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}
	}
}
