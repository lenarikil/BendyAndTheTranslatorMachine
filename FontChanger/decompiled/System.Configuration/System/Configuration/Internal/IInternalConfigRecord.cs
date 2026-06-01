using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x02000082 RID: 130
	[ComVisible(false)]
	public interface IInternalConfigRecord
	{
		// Token: 0x06000469 RID: 1129
		object GetLkgSection(string configKey);

		// Token: 0x0600046A RID: 1130
		object GetSection(string configKey);

		// Token: 0x0600046B RID: 1131
		void RefreshSection(string configKey);

		// Token: 0x0600046C RID: 1132
		void Remove();

		// Token: 0x0600046D RID: 1133
		void ThrowIfInitErrors();

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600046E RID: 1134
		string ConfigPath { get; }

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600046F RID: 1135
		bool HasInitErrors { get; }

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000470 RID: 1136
		string StreamName { get; }
	}
}
