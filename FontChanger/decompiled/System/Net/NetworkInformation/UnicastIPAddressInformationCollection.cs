using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x0200070A RID: 1802
	public class UnicastIPAddressInformationCollection : ICollection<UnicastIPAddressInformation>, IEnumerable<UnicastIPAddressInformation>, IEnumerable
	{
		// Token: 0x060039BA RID: 14778 RVA: 0x000C8EA5 File Offset: 0x000C70A5
		protected internal UnicastIPAddressInformationCollection()
		{
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x000C8EB8 File Offset: 0x000C70B8
		public virtual void CopyTo(UnicastIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060039BC RID: 14780 RVA: 0x000C8EC7 File Offset: 0x000C70C7
		public virtual int Count
		{
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060039BD RID: 14781 RVA: 0x0000390E File Offset: 0x00001B0E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Add(UnicastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x000C8ED4 File Offset: 0x000C70D4
		internal void InternalAdd(UnicastIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x000C8EE2 File Offset: 0x000C70E2
		public virtual bool Contains(UnicastIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x000C8EF0 File Offset: 0x000C70F0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x000C8EF8 File Offset: 0x000C70F8
		public virtual IEnumerator<UnicastIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x17000CAB RID: 3243
		public virtual UnicastIPAddressInformation this[int index]
		{
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual bool Remove(UnicastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x040021DC RID: 8668
		private Collection<UnicastIPAddressInformation> addresses = new Collection<UnicastIPAddressInformation>();
	}
}
