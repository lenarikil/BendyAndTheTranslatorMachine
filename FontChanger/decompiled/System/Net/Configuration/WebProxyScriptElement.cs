using System;
using System.Configuration;
using Unity;

namespace System.Net.Configuration
{
	// Token: 0x0200077D RID: 1917
	public sealed class WebProxyScriptElement : ConfigurationElement
	{
		// Token: 0x06003C6A RID: 15466 RVA: 0x000CE2C8 File Offset: 0x000CC4C8
		static WebProxyScriptElement()
		{
			WebProxyScriptElement.properties.Add(WebProxyScriptElement.downloadTimeoutProp);
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x00003917 File Offset: 0x00001B17
		protected override void PostDeserialize()
		{
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06003C6C RID: 15468 RVA: 0x000CE315 File Offset: 0x000CC515
		// (set) Token: 0x06003C6D RID: 15469 RVA: 0x000CE327 File Offset: 0x000CC527
		[ConfigurationProperty("downloadTimeout", DefaultValue = "00:02:00")]
		public TimeSpan DownloadTimeout
		{
			get
			{
				return (TimeSpan)base[WebProxyScriptElement.downloadTimeoutProp];
			}
			set
			{
				base[WebProxyScriptElement.downloadTimeoutProp] = value;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06003C6E RID: 15470 RVA: 0x000CE33A File Offset: 0x000CC53A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WebProxyScriptElement.properties;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06003C70 RID: 15472 RVA: 0x000CE344 File Offset: 0x000CC544
		// (set) Token: 0x06003C71 RID: 15473 RVA: 0x00013BCA File Offset: 0x00011DCA
		public int AutoConfigUrlRetryInterval
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return 0;
			}
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}

		// Token: 0x040023CB RID: 9163
		private static ConfigurationProperty downloadTimeoutProp = new ConfigurationProperty("downloadTimeout", typeof(TimeSpan), new TimeSpan(0, 0, 2, 0));

		// Token: 0x040023CC RID: 9164
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
