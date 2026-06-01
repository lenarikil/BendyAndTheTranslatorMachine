using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006EF RID: 1775
	public class MulticastIPAddressInformationCollection : ICollection<MulticastIPAddressInformation>, IEnumerable<MulticastIPAddressInformation>, IEnumerable
	{
		// Token: 0x0600392C RID: 14636 RVA: 0x000C82EA File Offset: 0x000C64EA
		protected internal MulticastIPAddressInformationCollection()
		{
		}

		// Token: 0x0600392D RID: 14637 RVA: 0x000C82FD File Offset: 0x000C64FD
		public virtual void CopyTo(MulticastIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x0600392E RID: 14638 RVA: 0x000C830C File Offset: 0x000C650C
		public virtual int Count
		{
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x0600392F RID: 14639 RVA: 0x0000390E File Offset: 0x00001B0E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003930 RID: 14640 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Add(MulticastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003931 RID: 14641 RVA: 0x000C8319 File Offset: 0x000C6519
		internal void InternalAdd(MulticastIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06003932 RID: 14642 RVA: 0x000C8327 File Offset: 0x000C6527
		public virtual bool Contains(MulticastIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06003933 RID: 14643 RVA: 0x000C8335 File Offset: 0x000C6535
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06003934 RID: 14644 RVA: 0x000C833D File Offset: 0x000C653D
		public virtual IEnumerator<MulticastIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x17000C65 RID: 3173
		public virtual MulticastIPAddressInformation this[int index]
		{
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06003936 RID: 14646 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual bool Remove(MulticastIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003937 RID: 14647 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x0400218A RID: 8586
		private Collection<MulticastIPAddressInformation> addresses = new Collection<MulticastIPAddressInformation>();
	}
}
