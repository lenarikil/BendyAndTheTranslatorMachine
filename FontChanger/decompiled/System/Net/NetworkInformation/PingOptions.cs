using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006FC RID: 1788
	public class PingOptions
	{
		// Token: 0x06003971 RID: 14705 RVA: 0x000C8B50 File Offset: 0x000C6D50
		public PingOptions(int ttl, bool dontFragment)
		{
			if (ttl <= 0)
			{
				throw new ArgumentOutOfRangeException("ttl");
			}
			this.ttl = ttl;
			this.dontFragment = dontFragment;
		}

		// Token: 0x06003972 RID: 14706 RVA: 0x000C8B80 File Offset: 0x000C6D80
		public PingOptions()
		{
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003973 RID: 14707 RVA: 0x000C8B93 File Offset: 0x000C6D93
		// (set) Token: 0x06003974 RID: 14708 RVA: 0x000C8B9B File Offset: 0x000C6D9B
		public int Ttl
		{
			get
			{
				return this.ttl;
			}
			set
			{
				if (value <= 0)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ttl = value;
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06003975 RID: 14709 RVA: 0x000C8BB3 File Offset: 0x000C6DB3
		// (set) Token: 0x06003976 RID: 14710 RVA: 0x000C8BBB File Offset: 0x000C6DBB
		public bool DontFragment
		{
			get
			{
				return this.dontFragment;
			}
			set
			{
				this.dontFragment = value;
			}
		}

		// Token: 0x040021A8 RID: 8616
		private const int DontFragmentFlag = 2;

		// Token: 0x040021A9 RID: 8617
		private int ttl = 128;

		// Token: 0x040021AA RID: 8618
		private bool dontFragment;
	}
}
