using System;

namespace System.Net.Sockets
{
	// Token: 0x020007AA RID: 1962
	public class MulticastOption
	{
		// Token: 0x06003EAB RID: 16043 RVA: 0x000D6810 File Offset: 0x000D4A10
		public MulticastOption(IPAddress group, IPAddress mcint)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (mcint == null)
			{
				throw new ArgumentNullException("mcint");
			}
			this.Group = group;
			this.LocalAddress = mcint;
		}

		// Token: 0x06003EAC RID: 16044 RVA: 0x000D6842 File Offset: 0x000D4A42
		public MulticastOption(IPAddress group, int interfaceIndex)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			if (interfaceIndex < 0 || interfaceIndex > 16777215)
			{
				throw new ArgumentOutOfRangeException("interfaceIndex");
			}
			this.Group = group;
			this.ifIndex = interfaceIndex;
		}

		// Token: 0x06003EAD RID: 16045 RVA: 0x000D687D File Offset: 0x000D4A7D
		public MulticastOption(IPAddress group)
		{
			if (group == null)
			{
				throw new ArgumentNullException("group");
			}
			this.Group = group;
			this.LocalAddress = IPAddress.Any;
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06003EAE RID: 16046 RVA: 0x000D68A5 File Offset: 0x000D4AA5
		// (set) Token: 0x06003EAF RID: 16047 RVA: 0x000D68AD File Offset: 0x000D4AAD
		public IPAddress Group
		{
			get
			{
				return this.group;
			}
			set
			{
				this.group = value;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06003EB0 RID: 16048 RVA: 0x000D68B6 File Offset: 0x000D4AB6
		// (set) Token: 0x06003EB1 RID: 16049 RVA: 0x000D68BE File Offset: 0x000D4ABE
		public IPAddress LocalAddress
		{
			get
			{
				return this.localAddress;
			}
			set
			{
				this.ifIndex = 0;
				this.localAddress = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06003EB2 RID: 16050 RVA: 0x000D68CE File Offset: 0x000D4ACE
		// (set) Token: 0x06003EB3 RID: 16051 RVA: 0x000D68D6 File Offset: 0x000D4AD6
		public int InterfaceIndex
		{
			get
			{
				return this.ifIndex;
			}
			set
			{
				if (value < 0 || value > 16777215)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.localAddress = null;
				this.ifIndex = value;
			}
		}

		// Token: 0x040024DD RID: 9437
		private IPAddress group;

		// Token: 0x040024DE RID: 9438
		private IPAddress localAddress;

		// Token: 0x040024DF RID: 9439
		private int ifIndex;
	}
}
