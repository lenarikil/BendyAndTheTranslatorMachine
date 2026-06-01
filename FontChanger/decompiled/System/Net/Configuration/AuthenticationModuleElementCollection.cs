using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200075C RID: 1884
	[ConfigurationCollection(typeof(AuthenticationModuleElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	public sealed class AuthenticationModuleElementCollection : ConfigurationElementCollection
	{
		// Token: 0x06003B6A RID: 15210 RVA: 0x000316D3 File Offset: 0x0002F8D3
		[MonoTODO]
		public AuthenticationModuleElementCollection()
		{
		}

		// Token: 0x17000D6F RID: 3439
		[MonoTODO]
		public AuthenticationModuleElement this[int index]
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

		// Token: 0x17000D70 RID: 3440
		[MonoTODO]
		public AuthenticationModuleElement this[string name]
		{
			get
			{
				return (AuthenticationModuleElement)base[name];
			}
			set
			{
				base[name] = value;
			}
		}

		// Token: 0x06003B6F RID: 15215 RVA: 0x000316DB File Offset: 0x0002F8DB
		public void Add(AuthenticationModuleElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06003B70 RID: 15216 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06003B71 RID: 15217 RVA: 0x000CC462 File Offset: 0x000CA662
		protected override ConfigurationElement CreateNewElement()
		{
			return new AuthenticationModuleElement();
		}

		// Token: 0x06003B72 RID: 15218 RVA: 0x000CC469 File Offset: 0x000CA669
		[MonoTODO("argument exception?")]
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (!(element is AuthenticationModuleElement))
			{
				throw new ArgumentException("element");
			}
			return ((AuthenticationModuleElement)element).Type;
		}

		// Token: 0x06003B73 RID: 15219 RVA: 0x000CC489 File Offset: 0x000CA689
		public int IndexOf(AuthenticationModuleElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06003B74 RID: 15220 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(AuthenticationModuleElement element)
		{
			base.BaseRemove(element);
		}

		// Token: 0x06003B75 RID: 15221 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06003B76 RID: 15222 RVA: 0x000CC49B File Offset: 0x000CA69B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
