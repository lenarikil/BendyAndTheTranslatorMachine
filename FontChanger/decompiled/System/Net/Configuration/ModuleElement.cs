using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200076D RID: 1901
	public sealed class ModuleElement : ConfigurationElement
	{
		// Token: 0x06003BED RID: 15341 RVA: 0x000CD3E9 File Offset: 0x000CB5E9
		static ModuleElement()
		{
			ModuleElement.properties.Add(ModuleElement.typeProp);
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x000CD41E File Offset: 0x000CB61E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return ModuleElement.properties;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003BF0 RID: 15344 RVA: 0x000CD425 File Offset: 0x000CB625
		// (set) Token: 0x06003BF1 RID: 15345 RVA: 0x000CD437 File Offset: 0x000CB637
		[ConfigurationProperty("type")]
		public string Type
		{
			get
			{
				return (string)base[ModuleElement.typeProp];
			}
			set
			{
				base[ModuleElement.typeProp] = value;
			}
		}

		// Token: 0x0400239B RID: 9115
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x0400239C RID: 9116
		private static ConfigurationProperty typeProp = new ConfigurationProperty("type", typeof(string), null);
	}
}
