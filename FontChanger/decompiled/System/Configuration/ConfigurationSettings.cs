using System;
using System.Collections.Specialized;

namespace System.Configuration
{
	// Token: 0x020001A6 RID: 422
	public sealed class ConfigurationSettings
	{
		// Token: 0x06000B11 RID: 2833 RVA: 0x0000219B File Offset: 0x0000039B
		private ConfigurationSettings()
		{
		}

		// Token: 0x06000B12 RID: 2834 RVA: 0x0002DC32 File Offset: 0x0002BE32
		[Obsolete("This method is obsolete, it has been replaced by System.Configuration!System.Configuration.ConfigurationManager.GetSection")]
		public static object GetConfig(string sectionName)
		{
			return ConfigurationManager.GetSection(sectionName);
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x0002F348 File Offset: 0x0002D548
		[Obsolete("This property is obsolete.  Please use System.Configuration.ConfigurationManager.AppSettings")]
		public static NameValueCollection AppSettings
		{
			get
			{
				object obj = ConfigurationManager.GetSection("appSettings");
				if (obj == null)
				{
					obj = new NameValueCollection();
				}
				return (NameValueCollection)obj;
			}
		}

		// Token: 0x06000B14 RID: 2836 RVA: 0x0002F370 File Offset: 0x0002D570
		internal static IConfigurationSystem ChangeConfigurationSystem(IConfigurationSystem newSystem)
		{
			if (newSystem == null)
			{
				throw new ArgumentNullException("newSystem");
			}
			object obj = ConfigurationSettings.lockobj;
			IConfigurationSystem configurationSystem2;
			lock (obj)
			{
				IConfigurationSystem configurationSystem = ConfigurationSettings.config;
				ConfigurationSettings.config = newSystem;
				configurationSystem2 = configurationSystem;
			}
			return configurationSystem2;
		}

		// Token: 0x04000742 RID: 1858
		private static IConfigurationSystem config = DefaultConfig.GetInstance();

		// Token: 0x04000743 RID: 1859
		private static object lockobj = new object();
	}
}
