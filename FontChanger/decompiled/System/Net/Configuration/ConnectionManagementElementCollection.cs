using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000761 RID: 1889
	[ConfigurationCollection(typeof(ConnectionManagementElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	public sealed class ConnectionManagementElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000D7B RID: 3451
		[MonoTODO]
		public ConnectionManagementElement this[int index]
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x17000D7C RID: 3452
		public ConnectionManagementElement this[string name]
		{
			get
			{
				return (ConnectionManagementElement)base[name];
			}
			set
			{
				base[name] = value;
			}
		}

		// Token: 0x06003B9E RID: 15262 RVA: 0x000316DB File Offset: 0x0002F8DB
		public void Add(ConnectionManagementElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06003B9F RID: 15263 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06003BA0 RID: 15264 RVA: 0x000CC674 File Offset: 0x000CA874
		protected override ConfigurationElement CreateNewElement()
		{
			return new ConnectionManagementElement();
		}

		// Token: 0x06003BA1 RID: 15265 RVA: 0x000CC67B File Offset: 0x000CA87B
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (!(element is ConnectionManagementElement))
			{
				throw new ArgumentException("element");
			}
			return ((ConnectionManagementElement)element).Address;
		}

		// Token: 0x06003BA2 RID: 15266 RVA: 0x000CC489 File Offset: 0x000CA689
		public int IndexOf(ConnectionManagementElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06003BA3 RID: 15267 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(ConnectionManagementElement element)
		{
			base.BaseRemove(element);
		}

		// Token: 0x06003BA4 RID: 15268 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06003BA5 RID: 15269 RVA: 0x000CC49B File Offset: 0x000CA69B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
