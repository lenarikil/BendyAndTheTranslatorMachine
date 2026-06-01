using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020002CA RID: 714
	public class XmlAttributeOverrides
	{
		// Token: 0x06001B28 RID: 6952 RVA: 0x0009B7AF File Offset: 0x000999AF
		public void Add(Type type, XmlAttributes attributes)
		{
			this.Add(type, string.Empty, attributes);
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0009B7C0 File Offset: 0x000999C0
		public void Add(Type type, string member, XmlAttributes attributes)
		{
			Hashtable hashtable = (Hashtable)this.types[type];
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				this.types.Add(type, hashtable);
			}
			else if (hashtable[member] != null)
			{
				throw new InvalidOperationException(Res.GetString("'{0}.{1}' already has attributes.", new object[] { type.FullName, member }));
			}
			hashtable.Add(member, attributes);
		}

		// Token: 0x1700054D RID: 1357
		public XmlAttributes this[Type type]
		{
			get
			{
				return this[type, string.Empty];
			}
		}

		// Token: 0x1700054E RID: 1358
		public XmlAttributes this[Type type, string member]
		{
			get
			{
				Hashtable hashtable = (Hashtable)this.types[type];
				if (hashtable == null)
				{
					return null;
				}
				return (XmlAttributes)hashtable[member];
			}
		}

		// Token: 0x040019CA RID: 6602
		private Hashtable types = new Hashtable();
	}
}
