using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x02000080 RID: 128
	[ComVisible(false)]
	public interface IInternalConfigConfigurationFactory
	{
		// Token: 0x0600043E RID: 1086
		Configuration Create(Type typeConfigHost, params object[] hostInitConfigurationParams);

		// Token: 0x0600043F RID: 1087
		string NormalizeLocationSubPath(string subPath, IConfigErrorInfo errorInfo);
	}
}
