using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200077F RID: 1919
	[ConfigurationCollection(typeof(WebRequestModuleElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	public sealed class WebRequestModuleElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000DDA RID: 3546
		[MonoTODO]
		public WebRequestModuleElement this[int index]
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

		// Token: 0x17000DDB RID: 3547
		[MonoTODO]
		public WebRequestModuleElement this[string name]
		{
			get
			{
				return (WebRequestModuleElement)base[name];
			}
			set
			{
				base[name] = value;
			}
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x000316DB File Offset: 0x0002F8DB
		public void Add(WebRequestModuleElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000CE452 File Offset: 0x000CC652
		protected override ConfigurationElement CreateNewElement()
		{
			return new WebRequestModuleElement();
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x000CE459 File Offset: 0x000CC659
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (!(element is WebRequestModuleElement))
			{
				throw new ArgumentException("element");
			}
			return ((WebRequestModuleElement)element).Prefix;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x000CC489 File Offset: 0x000CA689
		public int IndexOf(WebRequestModuleElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x000CE479 File Offset: 0x000CC679
		public void Remove(WebRequestModuleElement element)
		{
			base.BaseRemove(element.Prefix);
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x000CC49B File Offset: 0x000CA69B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
