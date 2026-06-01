using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020002C8 RID: 712
	public class XmlArrayItemAttributes : CollectionBase
	{
		// Token: 0x17000547 RID: 1351
		public XmlArrayItemAttribute this[int index]
		{
			get
			{
				return (XmlArrayItemAttribute)base.List[index];
			}
			set
			{
				base.List[index] = value;
			}
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x0009B522 File Offset: 0x00099722
		public int Add(XmlArrayItemAttribute attribute)
		{
			return base.List.Add(attribute);
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x0009B530 File Offset: 0x00099730
		public void Insert(int index, XmlArrayItemAttribute attribute)
		{
			base.List.Insert(index, attribute);
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x0009B53F File Offset: 0x0009973F
		public int IndexOf(XmlArrayItemAttribute attribute)
		{
			return base.List.IndexOf(attribute);
		}

		// Token: 0x06001B16 RID: 6934 RVA: 0x0009B54D File Offset: 0x0009974D
		public bool Contains(XmlArrayItemAttribute attribute)
		{
			return base.List.Contains(attribute);
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x0009B55B File Offset: 0x0009975B
		public void Remove(XmlArrayItemAttribute attribute)
		{
			base.List.Remove(attribute);
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x0009B569 File Offset: 0x00099769
		public void CopyTo(XmlArrayItemAttribute[] array, int index)
		{
			base.List.CopyTo(array, index);
		}
	}
}
