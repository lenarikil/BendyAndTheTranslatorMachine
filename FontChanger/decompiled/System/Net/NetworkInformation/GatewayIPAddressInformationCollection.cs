using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006DE RID: 1758
	public class GatewayIPAddressInformationCollection : ICollection<GatewayIPAddressInformation>, IEnumerable<GatewayIPAddressInformation>, IEnumerable
	{
		// Token: 0x06003860 RID: 14432 RVA: 0x000C8152 File Offset: 0x000C6352
		protected internal GatewayIPAddressInformationCollection()
		{
		}

		// Token: 0x06003861 RID: 14433 RVA: 0x000C8165 File Offset: 0x000C6365
		public virtual void CopyTo(GatewayIPAddressInformation[] array, int offset)
		{
			this.addresses.CopyTo(array, offset);
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x06003862 RID: 14434 RVA: 0x000C8174 File Offset: 0x000C6374
		public virtual int Count
		{
			get
			{
				return this.addresses.Count;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x06003863 RID: 14435 RVA: 0x0000390E File Offset: 0x00001B0E
		public virtual bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		public virtual GatewayIPAddressInformation this[int index]
		{
			get
			{
				return this.addresses[index];
			}
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Add(GatewayIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000C81A0 File Offset: 0x000C63A0
		internal void InternalAdd(GatewayIPAddressInformation address)
		{
			this.addresses.Add(address);
		}

		// Token: 0x06003867 RID: 14439 RVA: 0x000C81AE File Offset: 0x000C63AE
		public virtual bool Contains(GatewayIPAddressInformation address)
		{
			return this.addresses.Contains(address);
		}

		// Token: 0x06003868 RID: 14440 RVA: 0x000C81BC File Offset: 0x000C63BC
		public virtual IEnumerator<GatewayIPAddressInformation> GetEnumerator()
		{
			return this.addresses.GetEnumerator();
		}

		// Token: 0x06003869 RID: 14441 RVA: 0x000C81C9 File Offset: 0x000C63C9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0600386A RID: 14442 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual bool Remove(GatewayIPAddressInformation address)
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x0600386B RID: 14443 RVA: 0x000C818F File Offset: 0x000C638F
		public virtual void Clear()
		{
			throw new NotSupportedException(SR.GetString("The collection is read-only."));
		}

		// Token: 0x04002151 RID: 8529
		private Collection<GatewayIPAddressInformation> addresses = new Collection<GatewayIPAddressInformation>();
	}
}
