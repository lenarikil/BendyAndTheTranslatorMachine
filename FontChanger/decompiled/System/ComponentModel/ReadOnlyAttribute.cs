using System;

namespace System.ComponentModel
{
	// Token: 0x02000377 RID: 887
	[AttributeUsage(AttributeTargets.All)]
	public sealed class ReadOnlyAttribute : Attribute
	{
		// Token: 0x06001D39 RID: 7481 RVA: 0x000686D3 File Offset: 0x000668D3
		public ReadOnlyAttribute(bool isReadOnly)
		{
			this.IsReadOnly = isReadOnly;
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06001D3A RID: 7482 RVA: 0x000686E2 File Offset: 0x000668E2
		public bool IsReadOnly { get; }

		// Token: 0x06001D3B RID: 7483 RVA: 0x000686EC File Offset: 0x000668EC
		public override bool Equals(object value)
		{
			if (this == value)
			{
				return true;
			}
			ReadOnlyAttribute readOnlyAttribute = value as ReadOnlyAttribute;
			bool? flag = ((readOnlyAttribute != null) ? new bool?(readOnlyAttribute.IsReadOnly) : null);
			bool isReadOnly = this.IsReadOnly;
			return (flag.GetValueOrDefault() == isReadOnly) & (flag != null);
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x000678FA File Offset: 0x00065AFA
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00068738 File Offset: 0x00066938
		public override bool IsDefaultAttribute()
		{
			return this.IsReadOnly == ReadOnlyAttribute.Default.IsReadOnly;
		}

		// Token: 0x04000ECA RID: 3786
		public static readonly ReadOnlyAttribute Yes = new ReadOnlyAttribute(true);

		// Token: 0x04000ECB RID: 3787
		public static readonly ReadOnlyAttribute No = new ReadOnlyAttribute(false);

		// Token: 0x04000ECC RID: 3788
		public static readonly ReadOnlyAttribute Default = ReadOnlyAttribute.No;
	}
}
