using System;

namespace System.ComponentModel
{
	// Token: 0x02000375 RID: 885
	[AttributeUsage(AttributeTargets.All)]
	public sealed class LocalizableAttribute : Attribute
	{
		// Token: 0x06001D2D RID: 7469 RVA: 0x000685A2 File Offset: 0x000667A2
		public LocalizableAttribute(bool isLocalizable)
		{
			this.IsLocalizable = isLocalizable;
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000685B1 File Offset: 0x000667B1
		public bool IsLocalizable { get; }

		// Token: 0x06001D2F RID: 7471 RVA: 0x000685BC File Offset: 0x000667BC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			LocalizableAttribute localizableAttribute = obj as LocalizableAttribute;
			bool? flag = ((localizableAttribute != null) ? new bool?(localizableAttribute.IsLocalizable) : null);
			bool isLocalizable = this.IsLocalizable;
			return (flag.GetValueOrDefault() == isLocalizable) & (flag != null);
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x00068608 File Offset: 0x00066808
		public override bool IsDefaultAttribute()
		{
			return this.IsLocalizable == LocalizableAttribute.Default.IsLocalizable;
		}

		// Token: 0x04000EC3 RID: 3779
		public static readonly LocalizableAttribute Yes = new LocalizableAttribute(true);

		// Token: 0x04000EC4 RID: 3780
		public static readonly LocalizableAttribute No = new LocalizableAttribute(false);

		// Token: 0x04000EC5 RID: 3781
		public static readonly LocalizableAttribute Default = LocalizableAttribute.No;
	}
}
