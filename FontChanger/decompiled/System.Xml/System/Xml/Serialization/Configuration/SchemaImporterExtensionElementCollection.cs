using System;
using System.Configuration;

namespace System.Xml.Serialization.Configuration
{
	// Token: 0x0200031B RID: 795
	[ConfigurationCollection(typeof(SchemaImporterExtensionElement))]
	public sealed class SchemaImporterExtensionElementCollection : ConfigurationElementCollection
	{
		// Token: 0x1700064A RID: 1610
		public SchemaImporterExtensionElement this[int index]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				this.BaseAdd(index, value);
			}
		}

		// Token: 0x1700064B RID: 1611
		public SchemaImporterExtensionElement this[string name]
		{
			get
			{
				return (SchemaImporterExtensionElement)base.BaseGet(name);
			}
			set
			{
				if (base.BaseGet(name) != null)
				{
					base.BaseRemove(name);
				}
				this.BaseAdd(value);
			}
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x000D1ADC File Offset: 0x000CFCDC
		public void Add(SchemaImporterExtensionElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x000D1AE5 File Offset: 0x000CFCE5
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000D1AED File Offset: 0x000CFCED
		protected override ConfigurationElement CreateNewElement()
		{
			return new SchemaImporterExtensionElement();
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000D1AF4 File Offset: 0x000CFCF4
		protected override object GetElementKey(ConfigurationElement element)
		{
			return ((SchemaImporterExtensionElement)element).Key;
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000D1B01 File Offset: 0x000CFD01
		public int IndexOf(SchemaImporterExtensionElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000D1B0A File Offset: 0x000CFD0A
		public void Remove(SchemaImporterExtensionElement element)
		{
			base.BaseRemove(element.Key);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x000D1B18 File Offset: 0x000CFD18
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x000D1B21 File Offset: 0x000CFD21
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
