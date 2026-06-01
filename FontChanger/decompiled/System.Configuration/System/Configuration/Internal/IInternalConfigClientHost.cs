using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x0200007F RID: 127
	[ComVisible(false)]
	public interface IInternalConfigClientHost
	{
		// Token: 0x06000438 RID: 1080
		string GetExeConfigPath();

		// Token: 0x06000439 RID: 1081
		string GetLocalUserConfigPath();

		// Token: 0x0600043A RID: 1082
		string GetRoamingUserConfigPath();

		// Token: 0x0600043B RID: 1083
		bool IsExeConfig(string configPath);

		// Token: 0x0600043C RID: 1084
		bool IsLocalUserConfig(string configPath);

		// Token: 0x0600043D RID: 1085
		bool IsRoamingUserConfig(string configPath);
	}
}
