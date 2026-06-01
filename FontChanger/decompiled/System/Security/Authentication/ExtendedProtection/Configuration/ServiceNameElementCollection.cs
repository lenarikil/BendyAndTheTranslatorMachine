using System;
using System.Configuration;
using Unity;

namespace System.Security.Authentication.ExtendedProtection.Configuration
{
	// Token: 0x020002AD RID: 685
	[ConfigurationCollection(typeof(ServiceNameElement))]
	public sealed class ServiceNameElementCollection : ConfigurationElementCollection
	{
		// Token: 0x17000407 RID: 1031
		public ServiceNameElement this[int index]
		{
			get
			{
				return (ServiceNameElement)base.BaseGet(index);
			}
		}

		// Token: 0x17000408 RID: 1032
		public ServiceNameElement this[string name]
		{
			get
			{
				return (ServiceNameElement)base.BaseGet(name);
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x0000829A File Offset: 0x0000649A
		public void Add(ServiceNameElement element)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x0000829A File Offset: 0x0000649A
		public void Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00055CE6 File Offset: 0x00053EE6
		protected override ConfigurationElement CreateNewElement()
		{
			return new ServiceNameElement();
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x00055CED File Offset: 0x00053EED
		protected override object GetElementKey(ConfigurationElement element)
		{
			if (element == null)
			{
				throw new ArgumentNullException("element");
			}
			return ((ServiceNameElement)element).Name;
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0000829A File Offset: 0x0000649A
		public int IndexOf(ServiceNameElement element)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0000829A File Offset: 0x0000649A
		public void Remove(string name)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0000829A File Offset: 0x0000649A
		public void Remove(ServiceNameElement element)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0000829A File Offset: 0x0000649A
		public void RemoveAt(int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00013BCA File Offset: 0x00011DCA
		public void set_Item(int index, ServiceNameElement value)
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x17000409 RID: 1033
		public string this[string name]
		{
			set
			{
				global::Unity.ThrowStub.ThrowNotSupportedException();
			}
		}
	}
}
