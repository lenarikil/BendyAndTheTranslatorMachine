using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000767 RID: 1895
	public sealed class DefaultProxySection : ConfigurationSection
	{
		// Token: 0x06003BBA RID: 15290 RVA: 0x000CCEAC File Offset: 0x000CB0AC
		static DefaultProxySection()
		{
			DefaultProxySection.properties.Add(DefaultProxySection.bypassListProp);
			DefaultProxySection.properties.Add(DefaultProxySection.enabledProp);
			DefaultProxySection.properties.Add(DefaultProxySection.moduleProp);
			DefaultProxySection.properties.Add(DefaultProxySection.proxyProp);
			DefaultProxySection.properties.Add(DefaultProxySection.useDefaultCredentialsProp);
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x06003BBC RID: 15292 RVA: 0x000CCF9A File Offset: 0x000CB19A
		[ConfigurationProperty("bypasslist")]
		public BypassElementCollection BypassList
		{
			get
			{
				return (BypassElementCollection)base[DefaultProxySection.bypassListProp];
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06003BBD RID: 15293 RVA: 0x000CCFAC File Offset: 0x000CB1AC
		// (set) Token: 0x06003BBE RID: 15294 RVA: 0x000CCFBE File Offset: 0x000CB1BE
		[ConfigurationProperty("enabled", DefaultValue = "True")]
		public bool Enabled
		{
			get
			{
				return (bool)base[DefaultProxySection.enabledProp];
			}
			set
			{
				base[DefaultProxySection.enabledProp] = value;
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06003BBF RID: 15295 RVA: 0x000CCFD1 File Offset: 0x000CB1D1
		[ConfigurationProperty("module")]
		public ModuleElement Module
		{
			get
			{
				return (ModuleElement)base[DefaultProxySection.moduleProp];
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x06003BC0 RID: 15296 RVA: 0x000CCFE3 File Offset: 0x000CB1E3
		[ConfigurationProperty("proxy")]
		public ProxyElement Proxy
		{
			get
			{
				return (ProxyElement)base[DefaultProxySection.proxyProp];
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x06003BC1 RID: 15297 RVA: 0x000CCFF5 File Offset: 0x000CB1F5
		// (set) Token: 0x06003BC2 RID: 15298 RVA: 0x000CD007 File Offset: 0x000CB207
		[ConfigurationProperty("useDefaultCredentials", DefaultValue = "False")]
		public bool UseDefaultCredentials
		{
			get
			{
				return (bool)base[DefaultProxySection.useDefaultCredentialsProp];
			}
			set
			{
				base[DefaultProxySection.useDefaultCredentialsProp] = value;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x06003BC3 RID: 15299 RVA: 0x000CD01A File Offset: 0x000CB21A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return DefaultProxySection.properties;
			}
		}

		// Token: 0x06003BC4 RID: 15300 RVA: 0x00003917 File Offset: 0x00001B17
		[MonoTODO]
		protected override void PostDeserialize()
		{
		}

		// Token: 0x06003BC5 RID: 15301 RVA: 0x00003917 File Offset: 0x00001B17
		[MonoTODO]
		protected override void Reset(ConfigurationElement parentElement)
		{
		}

		// Token: 0x04002387 RID: 9095
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x04002388 RID: 9096
		private static ConfigurationProperty bypassListProp = new ConfigurationProperty("bypasslist", typeof(BypassElementCollection), null);

		// Token: 0x04002389 RID: 9097
		private static ConfigurationProperty enabledProp = new ConfigurationProperty("enabled", typeof(bool), true);

		// Token: 0x0400238A RID: 9098
		private static ConfigurationProperty moduleProp = new ConfigurationProperty("module", typeof(ModuleElement), null);

		// Token: 0x0400238B RID: 9099
		private static ConfigurationProperty proxyProp = new ConfigurationProperty("proxy", typeof(ProxyElement), null);

		// Token: 0x0400238C RID: 9100
		private static ConfigurationProperty useDefaultCredentialsProp = new ConfigurationProperty("useDefaultCredentials", typeof(bool), false);
	}
}
