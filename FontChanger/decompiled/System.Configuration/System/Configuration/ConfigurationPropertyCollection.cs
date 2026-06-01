using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Configuration
{
	// Token: 0x0200002B RID: 43
	public class ConfigurationPropertyCollection : ICollection, IEnumerable
	{
		// Token: 0x06000188 RID: 392 RVA: 0x00006617 File Offset: 0x00004817
		public ConfigurationPropertyCollection()
		{
			this.collection = new List<ConfigurationProperty>();
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000189 RID: 393 RVA: 0x0000662A File Offset: 0x0000482A
		public int Count
		{
			get
			{
				return this.collection.Count;
			}
		}

		// Token: 0x17000074 RID: 116
		public ConfigurationProperty this[string name]
		{
			get
			{
				foreach (ConfigurationProperty configurationProperty in this.collection)
				{
					if (configurationProperty.Name == name)
					{
						return configurationProperty;
					}
				}
				return null;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000023BB File Offset: 0x000005BB
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000669C File Offset: 0x0000489C
		public object SyncRoot
		{
			get
			{
				return this.collection;
			}
		}

		// Token: 0x0600018D RID: 397 RVA: 0x000066A4 File Offset: 0x000048A4
		public void Add(ConfigurationProperty property)
		{
			if (property == null)
			{
				throw new ArgumentNullException("property");
			}
			this.collection.Add(property);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000066C0 File Offset: 0x000048C0
		public bool Contains(string name)
		{
			ConfigurationProperty configurationProperty = this[name];
			return configurationProperty != null && this.collection.Contains(configurationProperty);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000066E6 File Offset: 0x000048E6
		public void CopyTo(ConfigurationProperty[] array, int index)
		{
			this.collection.CopyTo(array, index);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000066F5 File Offset: 0x000048F5
		void ICollection.CopyTo(Array array, int index)
		{
			((ICollection)this.collection).CopyTo(array, index);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006704 File Offset: 0x00004904
		public IEnumerator GetEnumerator()
		{
			return this.collection.GetEnumerator();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006716 File Offset: 0x00004916
		public bool Remove(string name)
		{
			return this.collection.Remove(this[name]);
		}

		// Token: 0x06000193 RID: 403 RVA: 0x0000672A File Offset: 0x0000492A
		public void Clear()
		{
			this.collection.Clear();
		}

		// Token: 0x040000AA RID: 170
		private List<ConfigurationProperty> collection;
	}
}
