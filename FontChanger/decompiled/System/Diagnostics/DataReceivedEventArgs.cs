using System;
using Unity;

namespace System.Diagnostics
{
	// Token: 0x02000250 RID: 592
	public class DataReceivedEventArgs : EventArgs
	{
		// Token: 0x0600123F RID: 4671 RVA: 0x0004EA54 File Offset: 0x0004CC54
		internal DataReceivedEventArgs(string data)
		{
			this.data = data;
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0004EA63 File Offset: 0x0004CC63
		public string Data
		{
			get
			{
				return this.data;
			}
		}

		// Token: 0x06001241 RID: 4673 RVA: 0x00013BCA File Offset: 0x00011DCA
		internal DataReceivedEventArgs()
		{
			global::Unity.ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04000A98 RID: 2712
		private string data;
	}
}
