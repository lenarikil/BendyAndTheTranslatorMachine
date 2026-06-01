using System;

namespace System.ComponentModel
{
	// Token: 0x020003DE RID: 990
	[AttributeUsage(AttributeTargets.All)]
	public sealed class PasswordPropertyTextAttribute : Attribute
	{
		// Token: 0x06002045 RID: 8261 RVA: 0x0006FCAA File Offset: 0x0006DEAA
		public PasswordPropertyTextAttribute()
			: this(false)
		{
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x0006FCB3 File Offset: 0x0006DEB3
		public PasswordPropertyTextAttribute(bool password)
		{
			this.Password = password;
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0006FCC2 File Offset: 0x0006DEC2
		public bool Password { get; }

		// Token: 0x06002048 RID: 8264 RVA: 0x0006FCCA File Offset: 0x0006DECA
		public override bool Equals(object o)
		{
			return o is PasswordPropertyTextAttribute && ((PasswordPropertyTextAttribute)o).Password == this.Password;
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x0006FCE9 File Offset: 0x0006DEE9
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PasswordPropertyTextAttribute.Default);
		}

		// Token: 0x04000FBB RID: 4027
		public static readonly PasswordPropertyTextAttribute Yes = new PasswordPropertyTextAttribute(true);

		// Token: 0x04000FBC RID: 4028
		public static readonly PasswordPropertyTextAttribute No = new PasswordPropertyTextAttribute(false);

		// Token: 0x04000FBD RID: 4029
		public static readonly PasswordPropertyTextAttribute Default = PasswordPropertyTextAttribute.No;
	}
}
