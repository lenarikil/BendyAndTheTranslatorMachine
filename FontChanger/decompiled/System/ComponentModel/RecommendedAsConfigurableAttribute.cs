using System;

namespace System.ComponentModel
{
	// Token: 0x020003E3 RID: 995
	[AttributeUsage(AttributeTargets.Property)]
	[Obsolete("Use System.ComponentModel.SettingsBindableAttribute instead to work with the new settings model.")]
	public class RecommendedAsConfigurableAttribute : Attribute
	{
		// Token: 0x060020AC RID: 8364 RVA: 0x00070CE0 File Offset: 0x0006EEE0
		public RecommendedAsConfigurableAttribute(bool recommendedAsConfigurable)
		{
			this.RecommendedAsConfigurable = recommendedAsConfigurable;
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060020AD RID: 8365 RVA: 0x00070CEF File Offset: 0x0006EEEF
		public bool RecommendedAsConfigurable { get; }

		// Token: 0x060020AE RID: 8366 RVA: 0x00070CF8 File Offset: 0x0006EEF8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RecommendedAsConfigurableAttribute recommendedAsConfigurableAttribute = obj as RecommendedAsConfigurableAttribute;
			return recommendedAsConfigurableAttribute != null && recommendedAsConfigurableAttribute.RecommendedAsConfigurable == this.RecommendedAsConfigurable;
		}

		// Token: 0x060020AF RID: 8367 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060020B0 RID: 8368 RVA: 0x00070D25 File Offset: 0x0006EF25
		public override bool IsDefaultAttribute()
		{
			return !this.RecommendedAsConfigurable;
		}

		// Token: 0x04000FD4 RID: 4052
		public static readonly RecommendedAsConfigurableAttribute No = new RecommendedAsConfigurableAttribute(false);

		// Token: 0x04000FD5 RID: 4053
		public static readonly RecommendedAsConfigurableAttribute Yes = new RecommendedAsConfigurableAttribute(true);

		// Token: 0x04000FD6 RID: 4054
		public static readonly RecommendedAsConfigurableAttribute Default = RecommendedAsConfigurableAttribute.No;
	}
}
