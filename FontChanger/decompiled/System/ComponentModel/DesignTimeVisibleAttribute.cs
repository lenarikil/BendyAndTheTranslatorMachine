using System;

namespace System.ComponentModel
{
	// Token: 0x020003A3 RID: 931
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface)]
	public sealed class DesignTimeVisibleAttribute : Attribute
	{
		// Token: 0x06001E6D RID: 7789 RVA: 0x0006C0B4 File Offset: 0x0006A2B4
		public DesignTimeVisibleAttribute(bool visible)
		{
			this.Visible = visible;
		}

		// Token: 0x06001E6E RID: 7790 RVA: 0x00003D9F File Offset: 0x00001F9F
		public DesignTimeVisibleAttribute()
		{
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x06001E6F RID: 7791 RVA: 0x0006C0C3 File Offset: 0x0006A2C3
		public bool Visible { get; }

		// Token: 0x06001E70 RID: 7792 RVA: 0x0006C0CC File Offset: 0x0006A2CC
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DesignTimeVisibleAttribute designTimeVisibleAttribute = obj as DesignTimeVisibleAttribute;
			return designTimeVisibleAttribute != null && designTimeVisibleAttribute.Visible == this.Visible;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0006C0F9 File Offset: 0x0006A2F9
		public override int GetHashCode()
		{
			return typeof(DesignTimeVisibleAttribute).GetHashCode() ^ (this.Visible ? (-1) : 0);
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0006C117 File Offset: 0x0006A317
		public override bool IsDefaultAttribute()
		{
			return this.Visible == DesignTimeVisibleAttribute.Default.Visible;
		}

		// Token: 0x04000F33 RID: 3891
		public static readonly DesignTimeVisibleAttribute Yes = new DesignTimeVisibleAttribute(true);

		// Token: 0x04000F34 RID: 3892
		public static readonly DesignTimeVisibleAttribute No = new DesignTimeVisibleAttribute(false);

		// Token: 0x04000F35 RID: 3893
		public static readonly DesignTimeVisibleAttribute Default = DesignTimeVisibleAttribute.Yes;
	}
}
