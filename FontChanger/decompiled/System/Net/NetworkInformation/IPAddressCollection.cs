using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006DF RID: 1759
	public class IPAddressCollection : ICollection<IPAddress>, IEnumerable<IPAddress>, IEnumerable
	{
		// Token: 0x0600386C RID: 14444 RVA: 0x000C81D1 File Offset: 0x000C63D1
		protected internal IPAddressCollection()
		{
		}

		// Token: 0x0600386D RID: 14445 RVA: 0x000C81E4 File Offset: 0x000C63E4
		public virtual void CopyTo(IPAddress[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x000C81F3 File Offset: 0x000C63F3
		public virtual int Count
		{
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x0000390E File Offset: 0x00001B0E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Add(IPAddress address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000C8200 File Offset: 0x000C6400
		internal void InternalAdd(IPAddress address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000C820E File Offset: 0x000C640E
		public virtual bool Contains(IPAddress address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000C821C File Offset: 0x000C641C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000C8224 File Offset: 0x000C6424
		public virtual IEnumerator<IPAddress> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x17000BD6 RID: 3030
		public virtual IPAddress this[int index]
		{
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual bool Remove(IPAddress address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x04002152 RID: 8530
		private Collection<IPAddress> addresses = new Collection<IPAddress>();
	}
}
