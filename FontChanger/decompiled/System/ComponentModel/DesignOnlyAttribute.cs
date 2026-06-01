using System;

namespace System.ComponentModel
{
	// Token: 0x02000367 RID: 871
	[AttributeUsage(AttributeTargets.All)]
	public sealed class DesignOnlyAttribute : Attribute
	{
		// Token: 0x06001CEA RID: 7402 RVA: 0x0006808E File Offset: 0x0006628E
		public DesignOnlyAttribute(bool isDesignOnly)
		{
			this.IsDesignOnly = isDesignOnly;
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001CEB RID: 7403 RVA: 0x0006809D File Offset: 0x0006629D
		public bool IsDesignOnly { get; }

		// Token: 0x06001CEC RID: 7404 RVA: 0x000680A8 File Offset: 0x000662A8
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignOnlyAttribute designOnlyAttribute = obj as DesignOnlyAttribute;
			bool? flag = ((designOnlyAttribute != null) ? new bool?(designOnlyAttribute.IsDesignOnly) : null);
			bool isDesignOnly = this.IsDesignOnly;
			return (flag.GetValueOrDefault() == isDesignOnly) & (flag != null);
		}

		// Token: 0x06001CED RID: 7405 RVA: 0x000680F4 File Offset: 0x000662F4
		public override int GetHashCode()
		{
			return this.IsDesignOnly.GetHashCode();
		}

		// Token: 0x06001CEE RID: 7406 RVA: 0x0006810F File Offset: 0x0006630F
		public override bool IsDefaultAttribute()
		{
			return this.IsDesignOnly == DesignOnlyAttribute.Default.IsDesignOnly;
		}

		// Token: 0x04000EA5 RID: 3749
		public static readonly DesignOnlyAttribute Yes = new DesignOnlyAttribute(true);

		// Token: 0x04000EA6 RID: 3750
		public static readonly DesignOnlyAttribute No = new DesignOnlyAttribute(false);

		// Token: 0x04000EA7 RID: 3751
		public static readonly DesignOnlyAttribute Default = DesignOnlyAttribute.No;
	}
}
