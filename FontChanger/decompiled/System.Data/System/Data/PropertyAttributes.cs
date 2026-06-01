using System;
using System.ComponentModel;

namespace System.Data
{
	// Token: 0x02000158 RID: 344
	[EditorBrowsable(EditorBrowsableState.Never)]
	[Flags]
	[Obsolete("PropertyAttributes has been deprecated.  http://go.microsoft.com/fwlink/?linkid=14202")]
	public enum PropertyAttributes
	{
		// Token: 0x04000BA3 RID: 2979
		NotSupported = 0,
		// Token: 0x04000BA4 RID: 2980
		Required = 1,
		// Token: 0x04000BA5 RID: 2981
		Optional = 2,
		// Token: 0x04000BA6 RID: 2982
		Read = 512,
		// Token: 0x04000BA7 RID: 2983
		Write = 1024
	}
}
