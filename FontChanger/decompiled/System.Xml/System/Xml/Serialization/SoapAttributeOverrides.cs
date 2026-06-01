using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x020002AB RID: 683
	public class SoapAttributeOverrides
	{
		// Token: 0x060019C0 RID: 6592 RVA: 0x0009428D File Offset: 0x0009248D
		public void Add(Type type, SoapAttributes attributes)
		{
			this.Add(type, string.Empty, attributes);
		}

		// Token: 0x060019C1 RID: 6593 RVA: 0x0009429C File Offset: 0x0009249C
		public void Add(Type type, string member, SoapAttributes attributes)
		{
			Hashtable hashtable = (Hashtable)this.types[type];
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				this.types.Add(type, hashtable);
			}
			else if (hashtable[member] != null)
			{
				throw new InvalidOperationException(Res.GetString("{0}. {1} already has attributes.", new object[] { type.FullName, member }));
			}
			hashtable.Add(member, attributes);
		}

		// Token: 0x170004EE RID: 1262
		public SoapAttributes this[Type type]
		{
			get
			{
				return this[type, string.Empty];
			}
		}

		// Token: 0x170004EF RID: 1263
		public SoapAttributes this[Type type, string member]
		{
			get
			{
				Hashtable hashtable = (Hashtable)this.types[type];
				if (hashtable == null)
				{
					return null;
				}
				return (SoapAttributes)hashtable[member];
			}
		}

		// Token: 0x04001941 RID: 6465
		private Hashtable types = new Hashtable();
	}
}
