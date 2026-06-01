using System;

namespace System.Net.Sockets
{
	// Token: 0x020007A9 RID: 1961
	public class LingerOption
	{
		// Token: 0x06003EA6 RID: 16038 RVA: 0x000D67D8 File Offset: 0x000D49D8
		public LingerOption(bool enable, int seconds)
		{
			this.Enabled = enable;
			this.LingerTime = seconds;
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x000D67EE File Offset: 0x000D49EE
		// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x000D67F6 File Offset: 0x000D49F6
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x000D67FF File Offset: 0x000D49FF
		// (set) Token: 0x06003EAA RID: 16042 RVA: 0x000D6807 File Offset: 0x000D4A07
		public int LingerTime
		{
			get
			{
				return this.lingerTime;
			}
			set
			{
				this.lingerTime = value;
			}
		}

		// Token: 0x040024DB RID: 9435
		private bool enabled;

		// Token: 0x040024DC RID: 9436
		private int lingerTime;
	}
}
