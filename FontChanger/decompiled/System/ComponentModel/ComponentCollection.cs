using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000365 RID: 869
	public class ComponentCollection : ReadOnlyCollectionBase
	{
		// Token: 0x06001CDD RID: 7389 RVA: 0x0004DD5A File Offset: 0x0004BF5A
		public ComponentCollection(IComponent[] components)
		{
			base.InnerList.AddRange(components);
		}

		// Token: 0x170005D0 RID: 1488
		public virtual IComponent this[string name]
		{
			get
			{
				if (name != null)
				{
					foreach (object obj in ((IEnumerable)base.InnerList))
					{
						IComponent component = (IComponent)obj;
						if (component != null && component.Site != null && component.Site.Name != null && string.Equals(component.Site.Name, name, StringComparison.OrdinalIgnoreCase))
						{
							return component;
						}
					}
				}
				return null;
			}
		}

		// Token: 0x170005D1 RID: 1489
		public virtual IComponent this[int index]
		{
			get
			{
				return (IComponent)base.InnerList[index];
			}
		}

		// Token: 0x06001CE0 RID: 7392 RVA: 0x0004DD9D File Offset: 0x0004BF9D
		public void CopyTo(IComponent[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}
	}
}
