using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000212 RID: 530
	[SwitchLevel(typeof(bool))]
	public class BooleanSwitch : Switch
	{
		// Token: 0x06000F47 RID: 3911 RVA: 0x00044ADF File Offset: 0x00042CDF
		public BooleanSwitch(string displayName, string description)
			: base(displayName, description)
		{
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00044AE9 File Offset: 0x00042CE9
		public BooleanSwitch(string displayName, string description, string defaultSwitchValue)
			: base(displayName, description, defaultSwitchValue)
		{
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00044AF4 File Offset: 0x00042CF4
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00044B01 File Offset: 0x00042D01
		public bool Enabled
		{
			get
			{
				return base.SwitchSetting != 0;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				base.SwitchSetting = (value ? 1 : 0);
			}
		}

		// Token: 0x06000F4B RID: 3915 RVA: 0x00044B10 File Offset: 0x00042D10
		protected override void OnValueChanged()
		{
			bool flag;
			if (bool.TryParse(base.Value, out flag))
			{
				base.SwitchSetting = (flag ? 1 : 0);
				return;
			}
			base.OnValueChanged();
		}
	}
}
