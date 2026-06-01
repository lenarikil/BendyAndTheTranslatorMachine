using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000770 RID: 1904
	public sealed class NetSectionGroup : ConfigurationSectionGroup
	{
		// Token: 0x06003BF7 RID: 15351 RVA: 0x0002EA01 File Offset: 0x0002CC01
		[MonoTODO]
		public NetSectionGroup()
		{
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003BF8 RID: 15352 RVA: 0x000CD7B8 File Offset: 0x000CB9B8
		[ConfigurationProperty("authenticationModules")]
		public AuthenticationModulesSection AuthenticationModules
		{
			get
			{
				return (AuthenticationModulesSection)base.Sections["authenticationModules"];
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003BF9 RID: 15353 RVA: 0x000CD7CF File Offset: 0x000CB9CF
		[ConfigurationProperty("connectionManagement")]
		public ConnectionManagementSection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementSection)base.Sections["connectionManagement"];
			}
		}

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x06003BFA RID: 15354 RVA: 0x000CD7E6 File Offset: 0x000CB9E6
		[ConfigurationProperty("defaultProxy")]
		public DefaultProxySection DefaultProxy
		{
			get
			{
				return (DefaultProxySection)base.Sections["defaultProxy"];
			}
		}

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x06003BFB RID: 15355 RVA: 0x000CD7FD File Offset: 0x000CB9FD
		public MailSettingsSectionGroup MailSettings
		{
			get
			{
				return (MailSettingsSectionGroup)base.SectionGroups["mailSettings"];
			}
		}

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06003BFC RID: 15356 RVA: 0x000CD814 File Offset: 0x000CBA14
		[ConfigurationProperty("requestCaching")]
		public RequestCachingSection RequestCaching
		{
			get
			{
				return (RequestCachingSection)base.Sections["requestCaching"];
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06003BFD RID: 15357 RVA: 0x000CD82B File Offset: 0x000CBA2B
		[ConfigurationProperty("settings")]
		public SettingsSection Settings
		{
			get
			{
				return (SettingsSection)base.Sections["settings"];
			}
		}

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003BFE RID: 15358 RVA: 0x000CD842 File Offset: 0x000CBA42
		[ConfigurationProperty("webRequestModules")]
		public WebRequestModulesSection WebRequestModules
		{
			get
			{
				return (WebRequestModulesSection)base.Sections["webRequestModules"];
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x0000829A File Offset: 0x0000649A
		[MonoTODO]
		public static NetSectionGroup GetSectionGroup(Configuration config)
		{
			throw new NotImplementedException();
		}
	}
}
