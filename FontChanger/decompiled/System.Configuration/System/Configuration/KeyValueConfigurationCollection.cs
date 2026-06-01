using System;

namespace System.Configuration
{
	// Token: 0x0200004F RID: 79
	[ConfigurationCollection(typeof(KeyValueConfigurationElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	public class KeyValueConfigurationCollection : ConfigurationElementCollection
	{
		// Token: 0x060002AA RID: 682 RVA: 0x00008349 File Offset: 0x00006549
		public void Add(KeyValueConfigurationElement keyValue)
		{
			keyValue.Init();
			this.BaseAdd(keyValue);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00008358 File Offset: 0x00006558
		public void Add(string key, string value)
		{
			this.Add(new KeyValueConfigurationElement(key, value));
		}

		// Token: 0x060002AC RID: 684 RVA: 0x000075D1 File Offset: 0x000057D1
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060002AD RID: 685 RVA: 0x000075F0 File Offset: 0x000057F0
		public void Remove(string key)
		{
			base.BaseRemove(key);
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002AE RID: 686 RVA: 0x00008368 File Offset: 0x00006568
		public string[] AllKeys
		{
			get
			{
				string[] array = new string[base.Count];
				int num = 0;
				foreach (object obj in this)
				{
					KeyValueConfigurationElement keyValueConfigurationElement = (KeyValueConfigurationElement)obj;
					array[num++] = keyValueConfigurationElement.Key;
				}
				return array;
			}
		}

		// Token: 0x170000BF RID: 191
		public KeyValueConfigurationElement this[string key]
		{
			get
			{
				return (KeyValueConfigurationElement)base.BaseGet(key);
			}
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000083E2 File Offset: 0x000065E2
		protected override ConfigurationElement CreateNewElement()
		{
			return new KeyValueConfigurationElement();
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000083E9 File Offset: 0x000065E9
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((KeyValueConfigurationElement)element).Key;
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x000083F6 File Offset: 0x000065F6
		protected internal override ConfigurationPropertyCollection Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.properties = new ConfigurationPropertyCollection();
				}
				return this.properties;
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x000023BB File Offset: 0x000005BB
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040000FF RID: 255
		private ConfigurationPropertyCollection properties;
	}
}
