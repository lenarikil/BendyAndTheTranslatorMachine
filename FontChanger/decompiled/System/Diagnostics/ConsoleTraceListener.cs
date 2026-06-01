using System;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x02000213 RID: 531
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class ConsoleTraceListener : TextWriterTraceListener
	{
		// Token: 0x06000F4C RID: 3916 RVA: 0x00044B40 File Offset: 0x00042D40
		public ConsoleTraceListener()
			: base(Console.Out)
		{
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x00044B4D File Offset: 0x00042D4D
		public ConsoleTraceListener(bool useErrorStream)
			: base(useErrorStream ? Console.Error : Console.Out)
		{
		}

		// Token: 0x06000F4E RID: 3918 RVA: 0x00003917 File Offset: 0x00001B17
		public override void Close()
		{
		}
	}
}
