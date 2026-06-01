using System;

namespace System.Configuration.Internal
{
	// Token: 0x0200007C RID: 124
	public interface IConfigSystem
	{
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x06000429 RID: 1065
		IInternalConfigHost Host { get; }

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600042A RID: 1066
		IInternalConfigRoot Root { get; }

		// Token: 0x0600042B RID: 1067
		void Init(Type typeConfigHost, params object[] hostInitParams);
	}
}
