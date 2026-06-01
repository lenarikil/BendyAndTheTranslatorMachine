using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006E1 RID: 1761
	public class IPAddressInformationCollection : ICollection<IPAddressInformation>, IEnumerable<IPAddressInformation>, IEnumerable
	{
		// Token: 0x0600387C RID: 14460 RVA: 0x000C823F File Offset: 0x000C643F
		internal IPAddressInformationCollection()
		{
		}

		// Token: 0x0600387D RID: 14461 RVA: 0x000C8252 File Offset: 0x000C6452
		public virtual void CopyTo(IPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x0600387E RID: 14462 RVA: 0x000C8261 File Offset: 0x000C6461
		public virtual int Count
		{
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x0600387F RID: 14463 RVA: 0x0000390E File Offset: 0x00001B0E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003880 RID: 14464 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Add(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003881 RID: 14465 RVA: 0x000C826E File Offset: 0x000C646E
		internal void InternalAdd(IPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06003882 RID: 14466 RVA: 0x000C827C File Offset: 0x000C647C
		public virtual bool Contains(IPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06003883 RID: 14467 RVA: 0x000C828A File Offset: 0x000C648A
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06003884 RID: 14468 RVA: 0x000C8292 File Offset: 0x000C6492
		public virtual IEnumerator<IPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x17000BDC RID: 3036
		public virtual IPAddressInformation this[int index]
		{
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06003886 RID: 14470 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual bool Remove(IPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003887 RID: 14471 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x04002153 RID: 8531
		private Collection<IPAddressInformation> addresses = new Collection<IPAddressInformation>();
	}
}
