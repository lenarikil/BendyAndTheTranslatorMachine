using System;

namespace System.Net.Sockets
{
	// Token: 0x020007AB RID: 1963
	public class IPv6MulticastOption
	{
		// Token: 0x06003EB4 RID: 16052 RVA: 0x000D68FD File Offset: 0x000D4AFD
		public IPv6MulticastOption(IPAddress group, long ifindex)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (ifindex < 0L || ifindex > (long)((ulong)(-1)))
			{
				throw new ArgumentOutOfRangeException("ifindex");
			}
			this.Group = group;
			this.InterfaceIndex = ifindex;
		}

		// Token: 0x06003EB5 RID: 16053 RVA: 0x000D6936 File Offset: 0x000D4B36
		public IPv6MulticastOption(IPAddress group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.Group = group;
			this.InterfaceIndex = 0L;
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06003EB6 RID: 16054 RVA: 0x000D695B File Offset: 0x000D4B5B
		// (set) Token: 0x06003EB7 RID: 16055 RVA: 0x000D6963 File Offset: 0x000D4B63
		public IPAddress Group
		{
			get
			{
				return this.m_Group;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_Group = value;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06003EB8 RID: 16056 RVA: 0x000D697A File Offset: 0x000D4B7A
		// (set) Token: 0x06003EB9 RID: 16057 RVA: 0x000D6982 File Offset: 0x000D4B82
		public long InterfaceIndex
		{
			get
			{
				return this.m_Interface;
			}
			set
			{
				if (value < 0L || value > (long)((ulong)(-1)))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.m_Interface = value;
			}
		}

		// Token: 0x040024E0 RID: 9440
		private IPAddress m_Group;

		// Token: 0x040024E1 RID: 9441
		private long m_Interface;
	}
}
