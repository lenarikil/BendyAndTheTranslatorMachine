using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace System.Runtime.CompilerServices
{
	// Token: 0x020002E3 RID: 739
	public abstract class DebugInfoGenerator
	{
		// Token: 0x0600166E RID: 5742 RVA: 0x00003A06 File Offset: 0x00001C06
		public static DebugInfoGenerator CreatePdbGenerator()
		{
			throw new PlatformNotSupportedException();
		}

		// Token: 0x0600166F RID: 5743
		public abstract void MarkSequencePoint(LambdaExpression method, int ilOffset, DebugInfoExpression sequencePoint);

		// Token: 0x06001670 RID: 5744 RVA: 0x0004BD6D File Offset: 0x00049F6D
		internal virtual void MarkSequencePoint(LambdaExpression method, MethodBase methodBase, ILGenerator ilg, DebugInfoExpression sequencePoint)
		{
			this.MarkSequencePoint(method, ilg.ILOffset, sequencePoint);
		}

		// Token: 0x06001671 RID: 5745 RVA: 0x00003A59 File Offset: 0x00001C59
		internal virtual void SetLocalName(LocalBuilder localBuilder, string name)
		{
		}
	}
}
