using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000279 RID: 633
	[Serializable]
	public class PerformanceCounterPermissionEntry
	{
		// Token: 0x06001429 RID: 5161 RVA: 0x00052E80 File Offset: 0x00051080
		public PerformanceCounterPermissionEntry(PerformanceCounterPermissionAccess permissionAccess, string machineName, string categoryName)
		{
			if (machineName == null)
			{
				throw new ArgumentNullException("machineName");
			}
			if ((permissionAccess | PerformanceCounterPermissionAccess.Administer) != PerformanceCounterPermissionAccess.Administer)
			{
				throw new ArgumentException("permissionAccess");
			}
			ResourcePermissionBase.ValidateMachineName(machineName);
			if (categoryName == null)
			{
				throw new ArgumentNullException("categoryName");
			}
			this.permissionAccess = permissionAccess;
			this.machineName = machineName;
			this.categoryName = categoryName;
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x00052EDB File Offset: 0x000510DB
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x00052EE3 File Offset: 0x000510E3
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x00052EEB File Offset: 0x000510EB
		public PerformanceCounterPermissionAccess PermissionAccess
		{
			get
			{
				return this.permissionAccess;
			}
		}

		// Token: 0x0600142D RID: 5165 RVA: 0x00052EF3 File Offset: 0x000510F3
		internal ResourcePermissionBaseEntry CreateResourcePermissionBaseEntry()
		{
			return new ResourcePermissionBaseEntry((int)this.permissionAccess, new string[] { this.machineName, this.categoryName });
		}

		// Token: 0x04000B2E RID: 2862
		private const PerformanceCounterPermissionAccess All = PerformanceCounterPermissionAccess.Administer;

		// Token: 0x04000B2F RID: 2863
		private PerformanceCounterPermissionAccess permissionAccess;

		// Token: 0x04000B30 RID: 2864
		private string machineName;

		// Token: 0x04000B31 RID: 2865
		private string categoryName;
	}
}
