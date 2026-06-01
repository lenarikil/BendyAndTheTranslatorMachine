using System;
using System.ComponentModel;

namespace System.Net
{
	// Token: 0x020005C1 RID: 1473
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class WriteStreamClosedEventArgs : EventArgs
	{
		// Token: 0x06002FD0 RID: 12240 RVA: 0x0000C759 File Offset: 0x0000A959
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		public WriteStreamClosedEventArgs()
		{
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002FD1 RID: 12241 RVA: 0x00002F6A File Offset: 0x0000116A
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		public Exception Error
		{
			get
			{
				return null;
			}
		}
	}
}
