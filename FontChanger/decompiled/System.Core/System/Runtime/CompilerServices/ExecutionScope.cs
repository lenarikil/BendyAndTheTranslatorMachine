using System;
using System.Linq.Expressions;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020002EE RID: 750
	[Obsolete("do not use this type", true)]
	public class ExecutionScope
	{
		// Token: 0x060016B8 RID: 5816 RVA: 0x0004C847 File Offset: 0x0004AA47
		internal ExecutionScope()
		{
			this.Parent = null;
			this.Globals = null;
			this.Locals = null;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x000080E3 File Offset: 0x000062E3
		public object[] CreateHoistedLocals()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x000080E3 File Offset: 0x000062E3
		public Delegate CreateDelegate(int indexLambda, object[] locals)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000080E3 File Offset: 0x000062E3
		public Expression IsolateExpression(Expression expression, object[] locals)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000B65 RID: 2917
		public ExecutionScope Parent;

		// Token: 0x04000B66 RID: 2918
		public object[] Globals;

		// Token: 0x04000B67 RID: 2919
		public object[] Locals;
	}
}
