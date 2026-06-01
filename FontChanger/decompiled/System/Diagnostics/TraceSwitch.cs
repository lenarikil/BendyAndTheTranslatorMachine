using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000236 RID: 566
	[SwitchLevel(typeof(TraceLevel))]
	public class TraceSwitch : Switch
	{
		// Token: 0x060010FD RID: 4349 RVA: 0x00044ADF File Offset: 0x00042CDF
		public TraceSwitch(string displayName, string description)
			: base(displayName, description)
		{
		}

		// Token: 0x060010FE RID: 4350 RVA: 0x00044AE9 File Offset: 0x00042CE9
		public TraceSwitch(string displayName, string description, string defaultSwitchValue)
			: base(displayName, description, defaultSwitchValue)
		{
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0004647C File Offset: 0x0004467C
		// (set) Token: 0x06001100 RID: 4352 RVA: 0x0004A759 File Offset: 0x00048959
		public TraceLevel Level
		{
			get
			{
				return (TraceLevel)base.SwitchSetting;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				if (value < TraceLevel.Off || value > TraceLevel.Verbose)
				{
					throw new ArgumentException(SR.GetString("The Level must be set to a value in the enumeration TraceLevel."));
				}
				base.SwitchSetting = (int)value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0004A77A File Offset: 0x0004897A
		public bool TraceError
		{
			get
			{
				return this.Level >= TraceLevel.Error;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0004A788 File Offset: 0x00048988
		public bool TraceWarning
		{
			get
			{
				return this.Level >= TraceLevel.Warning;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0004A796 File Offset: 0x00048996
		public bool TraceInfo
		{
			get
			{
				return this.Level >= TraceLevel.Info;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0004A7A4 File Offset: 0x000489A4
		public bool TraceVerbose
		{
			get
			{
				return this.Level == TraceLevel.Verbose;
			}
		}

		// Token: 0x06001105 RID: 4357 RVA: 0x0004A7B0 File Offset: 0x000489B0
		protected override void OnSwitchSettingChanged()
		{
			int switchSetting = base.SwitchSetting;
			if (switchSetting < 0)
			{
				base.SwitchSetting = 0;
				return;
			}
			if (switchSetting > 4)
			{
				base.SwitchSetting = 4;
			}
		}

		// Token: 0x06001106 RID: 4358 RVA: 0x0004A7DB File Offset: 0x000489DB
		protected override void OnValueChanged()
		{
			base.SwitchSetting = (int)Enum.Parse(typeof(TraceLevel), base.Value, true);
		}
	}
}
