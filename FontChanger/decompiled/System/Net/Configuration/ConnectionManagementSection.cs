using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000765 RID: 1893
	public sealed class ConnectionManagementSection : ConfigurationSection
	{
		// Token: 0x06003BB3 RID: 15283 RVA: 0x000CCA32 File Offset: 0x000CAC32
		static ConnectionManagementSection()
		{
			ConnectionManagementSection.properties.Add(ConnectionManagementSection.connectionManagementProp);
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x06003BB5 RID: 15285 RVA: 0x000CCA68 File Offset: 0x000CAC68
		[ConfigurationProperty("", Options = ConfigurationPropertyOptions.IsDefaultCollection)]
		public ConnectionManagementElementCollection ConnectionManagement
		{
			get
			{
				return (ConnectionManagementElementCollection)base[ConnectionManagementSection.connectionManagementProp];
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x06003BB6 RID: 15286 RVA: 0x000CCA7A File Offset: 0x000CAC7A
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ConnectionManagementSection.properties;
			}
		}

		// Token: 0x04002385 RID: 9093
		private static ConfigurationProperty connectionManagementProp = new ConfigurationProperty("ConnectionManagement", typeof(ConnectionManagementElementCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002386 RID: 9094
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();
	}
}
