using System;
using System.Collections.Specialized;
using System.Security.Permissions;

namespace System.Configuration
{
	// Token: 0x020001B8 RID: 440
	public class LocalFileSettingsProvider : SettingsProvider, IApplicationSettingsProvider
	{
		// Token: 0x06000B98 RID: 2968 RVA: 0x0003133F File Offset: 0x0002F53F
		public LocalFileSettingsProvider()
		{
			this.impl = new CustomizableFileSettingsProvider();
		}

		// Token: 0x06000B99 RID: 2969 RVA: 0x00031352 File Offset: 0x0002F552
		[MonoTODO]
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		public SettingsPropertyValue GetPreviousVersion(SettingsContext context, SettingsProperty property)
		{
			return this.impl.GetPreviousVersion(context, property);
		}

		// Token: 0x06000B9A RID: 2970 RVA: 0x00031361 File Offset: 0x0002F561
		[MonoTODO]
		public override SettingsPropertyValueCollection GetPropertyValues(SettingsContext context, SettingsPropertyCollection properties)
		{
			return this.impl.GetPropertyValues(context, properties);
		}

		// Token: 0x06000B9B RID: 2971 RVA: 0x00031370 File Offset: 0x0002F570
		public override void Initialize(string name, NameValueCollection values)
		{
			if (name == null)
			{
				name = "LocalFileSettingsProvider";
			}
			if (values != null)
			{
				this.impl.ApplicationName = values["applicationName"];
			}
			base.Initialize(name, values);
		}

		// Token: 0x06000B9C RID: 2972 RVA: 0x0003139D File Offset: 0x0002F59D
		[MonoTODO]
		public void Reset(SettingsContext context)
		{
			this.impl.Reset(context);
		}

		// Token: 0x06000B9D RID: 2973 RVA: 0x000313AB File Offset: 0x0002F5AB
		[MonoTODO]
		public override void SetPropertyValues(SettingsContext context, SettingsPropertyValueCollection values)
		{
			this.impl.SetPropertyValues(context, values);
		}

		// Token: 0x06000B9E RID: 2974 RVA: 0x000313BA File Offset: 0x0002F5BA
		[MonoTODO]
		public void Upgrade(SettingsContext context, SettingsPropertyCollection properties)
		{
			this.impl.Upgrade(context, properties);
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x000313C9 File Offset: 0x0002F5C9
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x000313D6 File Offset: 0x0002F5D6
		public override string ApplicationName
		{
			get
			{
				return this.impl.ApplicationName;
			}
			set
			{
				this.impl.ApplicationName = value;
			}
		}

		// Token: 0x04000785 RID: 1925
		private CustomizableFileSettingsProvider impl;
	}
}
