using System;

namespace System.ComponentModel
{
	// Token: 0x02000437 RID: 1079
	[AttributeUsage(AttributeTargets.All)]
	public sealed class RefreshPropertiesAttribute : Attribute
	{
		// Token: 0x06002367 RID: 9063 RVA: 0x00080D14 File Offset: 0x0007EF14
		public RefreshPropertiesAttribute(RefreshProperties refresh)
		{
			this.refresh = refresh;
		}

		// Token: 0x1700072B RID: 1835
		// (get) Token: 0x06002368 RID: 9064 RVA: 0x00080D23 File Offset: 0x0007EF23
		public RefreshProperties RefreshProperties
		{
			get
			{
				return this.refresh;
			}
		}

		// Token: 0x06002369 RID: 9065 RVA: 0x00080D2B File Offset: 0x0007EF2B
		public override bool Equals(object value)
		{
			return value is RefreshPropertiesAttribute && ((RefreshPropertiesAttribute)value).RefreshProperties == this.refresh;
		}

		// Token: 0x0600236A RID: 9066 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0600236B RID: 9067 RVA: 0x00080D4A File Offset: 0x0007EF4A
		public override bool IsDefaultAttribute()
		{
			return this.Equals(RefreshPropertiesAttribute.Default);
		}

		// Token: 0x040010A2 RID: 4258
		public static readonly RefreshPropertiesAttribute All = new RefreshPropertiesAttribute(RefreshProperties.All);

		// Token: 0x040010A3 RID: 4259
		public static readonly RefreshPropertiesAttribute Repaint = new RefreshPropertiesAttribute(RefreshProperties.Repaint);

		// Token: 0x040010A4 RID: 4260
		public static readonly RefreshPropertiesAttribute Default = new RefreshPropertiesAttribute(RefreshProperties.None);

		// Token: 0x040010A5 RID: 4261
		private RefreshProperties refresh;
	}
}
