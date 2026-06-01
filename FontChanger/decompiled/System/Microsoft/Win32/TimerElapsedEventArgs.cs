using System;
using System.Security.Permissions;

namespace Microsoft.Win32
{
	// Token: 0x0200012B RID: 299
	[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
	[PermissionSet(SecurityAction.InheritanceDemand, Unrestricted = true)]
	public class TimerElapsedEventArgs : EventArgs
	{
		// Token: 0x06000701 RID: 1793 RVA: 0x00013847 File Offset: 0x00011A47
		public TimerElapsedEventArgs(IntPtr timerId)
		{
			this.mytimerId = timerId;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x00013856 File Offset: 0x00011A56
		public IntPtr TimerId
		{
			get
			{
				return this.mytimerId;
			}
		}

		// Token: 0x040004E5 RID: 1253
		private IntPtr mytimerId;
	}
}
