using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x0200075F RID: 1887
	[ConfigurationCollection(typeof(BypassElement), CollectionType = ConfigurationElementCollectionType.AddRemoveClearMap)]
	public sealed class BypassElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000D75 RID: 3445
		[MonoTODO]
		public BypassElement this[int index]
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

		// Token: 0x17000D76 RID: 3446
		public BypassElement this[string name]
		{
			get
			{
				return (BypassElement)base[name];
			}
			set
			{
				base[name] = value;
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x06003B88 RID: 15240 RVA: 0x00003062 File Offset: 0x00001262
		protected override bool ThrowOnDuplicate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003B89 RID: 15241 RVA: 0x000316DB File Offset: 0x0002F8DB
		public void Add(BypassElement element)
		{
			this.BaseAdd(element);
		}

		// Token: 0x06003B8A RID: 15242 RVA: 0x000316E4 File Offset: 0x0002F8E4
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06003B8B RID: 15243 RVA: 0x000CC56D File Offset: 0x000CA76D
		protected override ConfigurationElement CreateNewElement()
		{
			return new BypassElement();
		}

		// Token: 0x06003B8C RID: 15244 RVA: 0x000CC574 File Offset: 0x000CA774
		[MonoTODO("argument exception?")]
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (!(element is BypassElement))
			{
				throw new ArgumentException("element");
			}
			return ((BypassElement)element).Address;
		}

		// Token: 0x06003B8D RID: 15245 RVA: 0x000CC489 File Offset: 0x000CA689
		public int IndexOf(BypassElement element)
		{
			return base.BaseIndexOf(element);
		}

		// Token: 0x06003B8E RID: 15246 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(BypassElement element)
		{
			base.BaseRemove(element);
		}

		// Token: 0x06003B8F RID: 15247 RVA: 0x000CC492 File Offset: 0x000CA692
		public void Remove(string name)
		{
			base.BaseRemove(name);
		}

		// Token: 0x06003B90 RID: 15248 RVA: 0x000CC49B File Offset: 0x000CA69B
		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
	}
}
