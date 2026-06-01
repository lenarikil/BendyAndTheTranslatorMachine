using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020002D1 RID: 721
	public class XmlElementAttributes : CollectionBase
	{
		// Token: 0x1700058A RID: 1418
		public XmlElementAttribute this[int index]
		{
			get
			{
				return (XmlElementAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0009B522 File Offset: 0x00099722
		public int Add(XmlElementAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0009B530 File Offset: 0x00099730
		public void Insert(int index, XmlElementAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x0009B53F File Offset: 0x0009973F
		public int IndexOf(XmlElementAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06001BF4 RID: 7156 RVA: 0x0009B54D File Offset: 0x0009974D
		public bool Contains(XmlElementAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06001BF5 RID: 7157 RVA: 0x0009B55B File Offset: 0x0009975B
		public void Remove(XmlElementAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06001BF6 RID: 7158 RVA: 0x0009B569 File Offset: 0x00099769
		public void CopyTo(XmlElementAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
