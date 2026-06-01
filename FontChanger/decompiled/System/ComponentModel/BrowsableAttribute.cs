using System;

namespace System.ComponentModel
{
	// Token: 0x02000364 RID: 868
	[AttributeUsage(AttributeTargets.All)]
	public sealed class BrowsableAttribute : Attribute
	{
		// Token: 0x06001CD7 RID: 7383 RVA: 0x00067EB9 File Offset: 0x000660B9
		public BrowsableAttribute(bool browsable)
		{
			this.Browsable = browsable;
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001CD8 RID: 7384 RVA: 0x00067EC8 File Offset: 0x000660C8
		public bool Browsable { get; }

		// Token: 0x06001CD9 RID: 7385 RVA: 0x00067ED0 File Offset: 0x000660D0
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			BrowsableAttribute browsableAttribute = obj as BrowsableAttribute;
			bool? flag = ((browsableAttribute != null) ? new bool?(browsableAttribute.Browsable) : null);
			bool browsable = this.Browsable;
			return (flag.GetValueOrDefault() == browsable) & (flag != null);
		}

		// Token: 0x06001CDA RID: 7386 RVA: 0x00067F1C File Offset: 0x0006611C
		public override int GetHashCode()
		{
			return this.Browsable.GetHashCode();
		}

		// Token: 0x06001CDB RID: 7387 RVA: 0x00067F37 File Offset: 0x00066137
		public override bool IsDefaultAttribute()
		{
			return this.Equals(BrowsableAttribute.Default);
		}

		// Token: 0x04000E9E RID: 3742
		public static readonly BrowsableAttribute Yes = new BrowsableAttribute(true);

		// Token: 0x04000E9F RID: 3743
		public static readonly BrowsableAttribute No = new BrowsableAttribute(false);

		// Token: 0x04000EA0 RID: 3744
		public static readonly BrowsableAttribute Default = BrowsableAttribute.Yes;
	}
}
