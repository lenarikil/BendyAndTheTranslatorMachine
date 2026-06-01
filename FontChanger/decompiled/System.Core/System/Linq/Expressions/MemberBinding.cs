using System;
using System.Reflection;

namespace System.Linq.Expressions
{
	// Token: 0x02000277 RID: 631
	public abstract class MemberBinding
	{
		// Token: 0x06001266 RID: 4710 RVA: 0x0003B57E File Offset: 0x0003977E
		[Obsolete("Do not use this constructor. It will be removed in future releases.")]
		protected MemberBinding(MemberBindingType type, MemberInfo member)
		{
			this.BindingType = type;
			this.Member = member;
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06001267 RID: 4711 RVA: 0x0003B594 File Offset: 0x00039794
		public MemberBindingType BindingType { get; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0003B59C File Offset: 0x0003979C
		public MemberInfo Member { get; }

		// Token: 0x06001269 RID: 4713 RVA: 0x0003B5A4 File Offset: 0x000397A4
		public override string ToString()
		{
			return ExpressionStringBuilder.MemberBindingToString(this);
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0003B5AC File Offset: 0x000397AC
		internal virtual void ValidateAsDefinedHere(int index)
		{
			throw Error.UnknownBindingType(index);
		}
	}
}
