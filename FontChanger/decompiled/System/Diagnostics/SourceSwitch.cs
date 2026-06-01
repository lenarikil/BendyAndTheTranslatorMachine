using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000223 RID: 547
	public class SourceSwitch : Switch
	{
		// Token: 0x06000FE0 RID: 4064 RVA: 0x0004645F File Offset: 0x0004465F
		public SourceSwitch(string name)
			: base(name, string.Empty)
		{
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0004646D File Offset: 0x0004466D
		public SourceSwitch(string displayName, string defaultSwitchValue)
			: base(displayName, string.Empty, defaultSwitchValue)
		{
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0004647C File Offset: 0x0004467C
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x00046484 File Offset: 0x00044684
		public SourceLevels Level
		{
			get
			{
				return (SourceLevels)base.SwitchSetting;
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			set
			{
				base.SwitchSetting = (int)value;
			}
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0004648D File Offset: 0x0004468D
		public bool ShouldTrace(TraceEventType eventType)
		{
			return (base.SwitchSetting & (int)eventType) != 0;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0004649A File Offset: 0x0004469A
		protected override void OnValueChanged()
		{
			base.SwitchSetting = (int)Enum.Parse(typeof(SourceLevels), base.Value, true);
		}
	}
}
