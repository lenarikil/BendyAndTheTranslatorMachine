using System;

namespace System.ComponentModel
{
	// Token: 0x02000435 RID: 1077
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ParenthesizePropertyNameAttribute : Attribute
	{
		// Token: 0x06002360 RID: 9056 RVA: 0x00080CBC File Offset: 0x0007EEBC
		public ParenthesizePropertyNameAttribute()
			: this(false)
		{
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x00080CC5 File Offset: 0x0007EEC5
		public ParenthesizePropertyNameAttribute(bool needParenthesis)
		{
			this.needParenthesis = needParenthesis;
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06002362 RID: 9058 RVA: 0x00080CD4 File Offset: 0x0007EED4
		public bool NeedParenthesis
		{
			get
			{
				return this.needParenthesis;
			}
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x00080CDC File Offset: 0x0007EEDC
		public override bool Equals(object o)
		{
			return o is ParenthesizePropertyNameAttribute && ((ParenthesizePropertyNameAttribute)o).NeedParenthesis == this.needParenthesis;
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x00080CFB File Offset: 0x0007EEFB
		public override bool IsDefaultAttribute()
		{
			return this.Equals(ParenthesizePropertyNameAttribute.Default);
		}

		// Token: 0x0400109C RID: 4252
		public static readonly ParenthesizePropertyNameAttribute Default = new ParenthesizePropertyNameAttribute();

		// Token: 0x0400109D RID: 4253
		private bool needParenthesis;
	}
}
