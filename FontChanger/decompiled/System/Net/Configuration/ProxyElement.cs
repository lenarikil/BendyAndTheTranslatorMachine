using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000772 RID: 1906
	public sealed class ProxyElement : ConfigurationElement
	{
		// Token: 0x06003C05 RID: 15365 RVA: 0x000CD8C0 File Offset: 0x000CBAC0
		static ProxyElement()
		{
			ProxyElement.properties.Add(ProxyElement.autoDetectProp);
			ProxyElement.properties.Add(ProxyElement.bypassOnLocalProp);
			ProxyElement.properties.Add(ProxyElement.proxyAddressProp);
			ProxyElement.properties.Add(ProxyElement.scriptLocationProp);
			ProxyElement.properties.Add(ProxyElement.useSystemDefaultProp);
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x000CD9B3 File Offset: 0x000CBBB3
		// (set) Token: 0x06003C08 RID: 15368 RVA: 0x000CD9C5 File Offset: 0x000CBBC5
		[ConfigurationProperty("autoDetect", DefaultValue = "Unspecified")]
		public ProxyElement.AutoDetectValues AutoDetect
		{
			get
			{
				return (ProxyElement.AutoDetectValues)base[ProxyElement.autoDetectProp];
			}
			set
			{
				base[ProxyElement.autoDetectProp] = value;
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003C09 RID: 15369 RVA: 0x000CD9D8 File Offset: 0x000CBBD8
		// (set) Token: 0x06003C0A RID: 15370 RVA: 0x000CD9EA File Offset: 0x000CBBEA
		[ConfigurationProperty("bypassonlocal", DefaultValue = "Unspecified")]
		public ProxyElement.BypassOnLocalValues BypassOnLocal
		{
			get
			{
				return (ProxyElement.BypassOnLocalValues)base[ProxyElement.bypassOnLocalProp];
			}
			set
			{
				base[ProxyElement.bypassOnLocalProp] = value;
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06003C0B RID: 15371 RVA: 0x000CD9FD File Offset: 0x000CBBFD
		// (set) Token: 0x06003C0C RID: 15372 RVA: 0x000CDA0F File Offset: 0x000CBC0F
		[ConfigurationProperty("proxyaddress")]
		public Uri ProxyAddress
		{
			get
			{
				return (Uri)base[ProxyElement.proxyAddressProp];
			}
			set
			{
				base[ProxyElement.proxyAddressProp] = value;
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x000CDA1D File Offset: 0x000CBC1D
		// (set) Token: 0x06003C0E RID: 15374 RVA: 0x000CDA2F File Offset: 0x000CBC2F
		[ConfigurationProperty("scriptLocation")]
		public Uri ScriptLocation
		{
			get
			{
				return (Uri)base[ProxyElement.scriptLocationProp];
			}
			set
			{
				base[ProxyElement.scriptLocationProp] = value;
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06003C0F RID: 15375 RVA: 0x000CDA3D File Offset: 0x000CBC3D
		// (set) Token: 0x06003C10 RID: 15376 RVA: 0x000CDA4F File Offset: 0x000CBC4F
		[ConfigurationProperty("usesystemdefault", DefaultValue = "Unspecified")]
		public ProxyElement.UseSystemDefaultValues UseSystemDefault
		{
			get
			{
				return (ProxyElement.UseSystemDefaultValues)base[ProxyElement.useSystemDefaultProp];
			}
			set
			{
				base[ProxyElement.useSystemDefaultProp] = value;
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06003C11 RID: 15377 RVA: 0x000CDA62 File Offset: 0x000CBC62
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ProxyElement.properties;
			}
		}

		// Token: 0x0400239F RID: 9119
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040023A0 RID: 9120
		private static ConfigurationProperty autoDetectProp = new ConfigurationProperty("autoDetect", typeof(ProxyElement.AutoDetectValues), ProxyElement.AutoDetectValues.Unspecified);

		// Token: 0x040023A1 RID: 9121
		private static ConfigurationProperty bypassOnLocalProp = new ConfigurationProperty("bypassonlocal", typeof(ProxyElement.BypassOnLocalValues), ProxyElement.BypassOnLocalValues.Unspecified);

		// Token: 0x040023A2 RID: 9122
		private static ConfigurationProperty proxyAddressProp = new ConfigurationProperty("proxyaddress", typeof(Uri), null);

		// Token: 0x040023A3 RID: 9123
		private static ConfigurationProperty scriptLocationProp = new ConfigurationProperty("scriptLocation", typeof(Uri), null);

		// Token: 0x040023A4 RID: 9124
		private static ConfigurationProperty useSystemDefaultProp = new ConfigurationProperty("usesystemdefault", typeof(ProxyElement.UseSystemDefaultValues), ProxyElement.UseSystemDefaultValues.Unspecified);

		// Token: 0x02000773 RID: 1907
		public enum BypassOnLocalValues
		{
			// Token: 0x040023A6 RID: 9126
			Unspecified = -1,
			// Token: 0x040023A7 RID: 9127
			True = 1,
			// Token: 0x040023A8 RID: 9128
			False = 0
		}

		// Token: 0x02000774 RID: 1908
		public enum UseSystemDefaultValues
		{
			// Token: 0x040023AA RID: 9130
			Unspecified = -1,
			// Token: 0x040023AB RID: 9131
			True = 1,
			// Token: 0x040023AC RID: 9132
			False = 0
		}

		// Token: 0x02000775 RID: 1909
		public enum AutoDetectValues
		{
			// Token: 0x040023AE RID: 9134
			Unspecified = -1,
			// Token: 0x040023AF RID: 9135
			True = 1,
			// Token: 0x040023B0 RID: 9136
			False = 0
		}
	}
}
