using System;
using Unity;

namespace System.Net.NetworkInformation
{
	// Token: 0x020006F1 RID: 1777
	public class NetworkAvailabilityEventArgs : EventArgs
	{
		// Token: 0x06003938 RID: 14648 RVA: 0x000C8358 File Offset: 0x000C6558
		internal NetworkAvailabilityEventArgs(bool isAvailable)
		{
			this.isAvailable = isAvailable;
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x06003939 RID: 14649 RVA: 0x000C8367 File Offset: 0x000C6567
		public bool IsAvailable
		{
			get
			{
				return this.isAvailable;
			}
		}

		// Token: 0x0600393A RID: 14650 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal NetworkAvailabilityEventArgs()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04002190 RID: 8592
		private bool isAvailable;
	}
}
