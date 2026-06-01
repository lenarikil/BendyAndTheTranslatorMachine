using System;
using Microsoft.Win32.SafeHandles;

namespace System.Security.Authentication.ExtendedProtection
{
	// Token: 0x020002A4 RID: 676
	public abstract class ChannelBinding : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x0600152D RID: 5421
		public abstract int Size { get; }

		// Token: 0x0600152E RID: 5422 RVA: 0x00055AAB File Offset: 0x00053CAB
		protected ChannelBinding()
			: this(true)
		{
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x00055AB4 File Offset: 0x00053CB4
		protected ChannelBinding(bool ownsHandle)
			: base(ownsHandle)
		{
		}
	}
}
