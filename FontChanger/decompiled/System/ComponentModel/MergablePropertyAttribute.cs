using System;

namespace System.ComponentModel
{
	// Token: 0x02000376 RID: 886
	[AttributeUsage(AttributeTargets.All)]
	public sealed class MergablePropertyAttribute : Attribute
	{
		// Token: 0x06001D33 RID: 7475 RVA: 0x0006863E File Offset: 0x0006683E
		public MergablePropertyAttribute(bool allowMerge)
		{
			this.AllowMerge = allowMerge;
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x06001D34 RID: 7476 RVA: 0x0006864D File Offset: 0x0006684D
		public bool AllowMerge { get; }

		// Token: 0x06001D35 RID: 7477 RVA: 0x00068658 File Offset: 0x00066858
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			MergablePropertyAttribute mergablePropertyAttribute = obj as MergablePropertyAttribute;
			bool? flag = ((mergablePropertyAttribute != null) ? new bool?(mergablePropertyAttribute.AllowMerge) : null);
			bool allowMerge = this.AllowMerge;
			return (flag.GetValueOrDefault() == allowMerge) & (flag != null);
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x000686A4 File Offset: 0x000668A4
		public override bool IsDefaultAttribute()
		{
			return this.Equals(MergablePropertyAttribute.Default);
		}

		// Token: 0x04000EC6 RID: 3782
		public static readonly MergablePropertyAttribute Yes = new MergablePropertyAttribute(true);

		// Token: 0x04000EC7 RID: 3783
		public static readonly MergablePropertyAttribute No = new MergablePropertyAttribute(false);

		// Token: 0x04000EC8 RID: 3784
		public static readonly MergablePropertyAttribute Default = MergablePropertyAttribute.Yes;
	}
}
