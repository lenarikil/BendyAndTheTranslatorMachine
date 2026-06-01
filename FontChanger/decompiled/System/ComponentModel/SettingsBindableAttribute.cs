using System;

namespace System.ComponentModel
{
	// Token: 0x020003EB RID: 1003
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsBindableAttribute : Attribute
	{
		// Token: 0x060020DC RID: 8412 RVA: 0x0007182D File Offset: 0x0006FA2D
		public SettingsBindableAttribute(bool bindable)
		{
			this.Bindable = bindable;
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060020DD RID: 8413 RVA: 0x0007183C File Offset: 0x0006FA3C
		public bool Bindable { get; }

		// Token: 0x060020DE RID: 8414 RVA: 0x00071844 File Offset: 0x0006FA44
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is SettingsBindableAttribute && ((SettingsBindableAttribute)obj).Bindable == this.Bindable);
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0007186C File Offset: 0x0006FA6C
		public override int GetHashCode()
		{
			return this.Bindable.GetHashCode();
		}

		// Token: 0x04000FE6 RID: 4070
		public static readonly SettingsBindableAttribute Yes = new SettingsBindableAttribute(true);

		// Token: 0x04000FE7 RID: 4071
		public static readonly SettingsBindableAttribute No = new SettingsBindableAttribute(false);
	}
}
