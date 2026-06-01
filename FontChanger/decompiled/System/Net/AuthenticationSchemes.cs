using System;

namespace System.Net
{
	// Token: 0x020005C2 RID: 1474
	[Flags]
	public enum AuthenticationSchemes
	{
		// Token: 0x04001A54 RID: 6740
		None = 0,
		// Token: 0x04001A55 RID: 6741
		Digest = 1,
		// Token: 0x04001A56 RID: 6742
		Negotiate = 2,
		// Token: 0x04001A57 RID: 6743
		Ntlm = 4,
		// Token: 0x04001A58 RID: 6744
		Basic = 8,
		// Token: 0x04001A59 RID: 6745
		Anonymous = 32768,
		// Token: 0x04001A5A RID: 6746
		IntegratedWindowsAuthentication = 6
	}
}
