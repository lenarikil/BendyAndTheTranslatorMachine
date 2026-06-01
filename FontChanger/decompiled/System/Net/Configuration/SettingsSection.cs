using System;
using System.Configuration;
using Unity;

namespace System.Net.Configuration
{
	// Token: 0x02000778 RID: 1912
	public sealed class SettingsSection : ConfigurationSection
	{
		// Token: 0x06003C33 RID: 15411 RVA: 0x000CDE8C File Offset: 0x000CC08C
		static SettingsSection()
		{
			SettingsSection.properties.Add(SettingsSection.httpWebRequestProp);
			SettingsSection.properties.Add(SettingsSection.ipv6Prop);
			SettingsSection.properties.Add(SettingsSection.performanceCountersProp);
			SettingsSection.properties.Add(SettingsSection.servicePointManagerProp);
			SettingsSection.properties.Add(SettingsSection.socketProp);
			SettingsSection.properties.Add(SettingsSection.webProxyScriptProp);
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003C35 RID: 15413 RVA: 0x000CDF93 File Offset: 0x000CC193
		[ConfigurationProperty("httpWebRequest")]
		public HttpWebRequestElement HttpWebRequest
		{
			get
			{
				return (HttpWebRequestElement)base[SettingsSection.httpWebRequestProp];
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x000CDFA5 File Offset: 0x000CC1A5
		[ConfigurationProperty("ipv6")]
		public Ipv6Element Ipv6
		{
			get
			{
				return (Ipv6Element)base[SettingsSection.ipv6Prop];
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003C37 RID: 15415 RVA: 0x000CDFB7 File Offset: 0x000CC1B7
		[ConfigurationProperty("performanceCounters")]
		public PerformanceCountersElement PerformanceCounters
		{
			get
			{
				return (PerformanceCountersElement)base[SettingsSection.performanceCountersProp];
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003C38 RID: 15416 RVA: 0x000CDFC9 File Offset: 0x000CC1C9
		[ConfigurationProperty("servicePointManager")]
		public ServicePointManagerElement ServicePointManager
		{
			get
			{
				return (ServicePointManagerElement)base[SettingsSection.servicePointManagerProp];
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003C39 RID: 15417 RVA: 0x000CDFDB File Offset: 0x000CC1DB
		[ConfigurationProperty("socket")]
		public SocketElement Socket
		{
			get
			{
				return (SocketElement)base[SettingsSection.socketProp];
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06003C3A RID: 15418 RVA: 0x000CDFED File Offset: 0x000CC1ED
		[ConfigurationProperty("webProxyScript")]
		public WebProxyScriptElement WebProxyScript
		{
			get
			{
				return (WebProxyScriptElement)base[SettingsSection.webProxyScriptProp];
			}
		}

		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x06003C3B RID: 15419 RVA: 0x000CDFFF File Offset: 0x000CC1FF
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return SettingsSection.properties;
			}
		}

		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x06003C3C RID: 15420 RVA: 0x00032884 File Offset: 0x00030A84
		public HttpListenerElement HttpListener
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003C3D RID: 15421 RVA: 0x00032884 File Offset: 0x00030A84
		public WebUtilityElement WebUtility
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x00032884 File Offset: 0x00030A84
		public WindowsAuthenticationElement WindowsAuthentication
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x040023BF RID: 9151
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040023C0 RID: 9152
		private static ConfigurationProperty httpWebRequestProp = new ConfigurationProperty("httpWebRequest", typeof(HttpWebRequestElement));

		// Token: 0x040023C1 RID: 9153
		private static ConfigurationProperty ipv6Prop = new ConfigurationProperty("ipv6", typeof(Ipv6Element));

		// Token: 0x040023C2 RID: 9154
		private static ConfigurationProperty performanceCountersProp = new ConfigurationProperty("performanceCounters", typeof(PerformanceCountersElement));

		// Token: 0x040023C3 RID: 9155
		private static ConfigurationProperty servicePointManagerProp = new ConfigurationProperty("servicePointManager", typeof(ServicePointManagerElement));

		// Token: 0x040023C4 RID: 9156
		private static ConfigurationProperty webProxyScriptProp = new ConfigurationProperty("webProxyScript", typeof(WebProxyScriptElement));

		// Token: 0x040023C5 RID: 9157
		private static ConfigurationProperty socketProp = new ConfigurationProperty("socket", typeof(SocketElement));
	}
}
