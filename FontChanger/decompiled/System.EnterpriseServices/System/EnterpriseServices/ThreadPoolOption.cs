using System;
using System.Runtime.InteropServices;

namespace System.EnterpriseServices
{
	// Token: 0x02000050 RID: 80
	[ComVisible(false)]
	[Serializable]
	public enum ThreadPoolOption
	{
		// Token: 0x04000094 RID: 148
		None,
		// Token: 0x04000095 RID: 149
		Inherit,
		// Token: 0x04000096 RID: 150
		STA,
		// Token: 0x04000097 RID: 151
		MTA
	}
}
