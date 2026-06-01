using System;

namespace System.Configuration
{
	// Token: 0x020001C7 RID: 455
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class SettingsGroupNameAttribute : Attribute
	{
		// Token: 0x06000BEF RID: 3055 RVA: 0x00031E2A File Offset: 0x0003002A
		public SettingsGroupNameAttribute(string groupName)
		{
			this.group_name = groupName;
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000BF0 RID: 3056 RVA: 0x00031E39 File Offset: 0x00030039
		public string GroupName
		{
			get
			{
				return this.group_name;
			}
		}

		// Token: 0x04000798 RID: 1944
		private string group_name;
	}
}
