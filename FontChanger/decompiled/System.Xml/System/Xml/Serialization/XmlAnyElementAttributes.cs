using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020002C5 RID: 709
	public class XmlAnyElementAttributes : CollectionBase
	{
		// Token: 0x17000539 RID: 1337
		public XmlAnyElementAttribute this[int index]
		{
			get
			{
				return (XmlAnyElementAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001AEB RID: 6891 RVA: 0x0009B522 File Offset: 0x00099722
		public int Add(XmlAnyElementAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06001AEC RID: 6892 RVA: 0x0009B530 File Offset: 0x00099730
		public void Insert(int index, XmlAnyElementAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06001AED RID: 6893 RVA: 0x0009B53F File Offset: 0x0009973F
		public int IndexOf(XmlAnyElementAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06001AEE RID: 6894 RVA: 0x0009B54D File Offset: 0x0009974D
		public bool Contains(XmlAnyElementAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06001AEF RID: 6895 RVA: 0x0009B55B File Offset: 0x0009975B
		public void Remove(XmlAnyElementAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06001AF0 RID: 6896 RVA: 0x0009B569 File Offset: 0x00099769
		public void CopyTo(XmlAnyElementAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
