using System;
using Unity;

namespace System.Configuration
{
	// Token: 0x020001DC RID: 476
	public sealed class UriSection : ConfigurationSection
	{
		// Token: 0x06000C5C RID: 3164 RVA: 0x000327F0 File Offset: 0x000309F0
		static UriSection()
		{
			UriSection.properties.Add(UriSection.idn_prop);
			UriSection.properties.Add(UriSection.iriParsing_prop);
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00032859 File Offset: 0x00030A59
		[ConfigurationProperty("idn")]
		public IdnElement Idn
		{
			get
			{
				return (IdnElement)base[UriSection.idn_prop];
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x06000C5F RID: 3167 RVA: 0x0003286B File Offset: 0x00030A6B
		[ConfigurationProperty("iriParsing")]
		public IriParsingElement IriParsing
		{
			get
			{
				return (IriParsingElement)base[UriSection.iriParsing_prop];
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0003287D File Offset: 0x00030A7D
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return UriSection.properties;
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00032884 File Offset: 0x00030A84
		public SchemeSettingElementCollection SchemeSettings
		{
			get
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x040007BD RID: 1981
		private static ConfigurationPropertyCollection properties = new ConfigurationPropertyCollection();

		// Token: 0x040007BE RID: 1982
		private static ConfigurationProperty idn_prop = new ConfigurationProperty("idn", typeof(IdnElement), null);

		// Token: 0x040007BF RID: 1983
		private static ConfigurationProperty iriParsing_prop = new ConfigurationProperty("iriParsing", typeof(IriParsingElement), null);
	}
}
