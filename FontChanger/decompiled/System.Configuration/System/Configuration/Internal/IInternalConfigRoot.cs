using System;
using System.Runtime.InteropServices;

namespace System.Configuration.Internal
{
	// Token: 0x02000083 RID: 131
	[ComVisible(false)]
	public interface IInternalConfigRoot
	{
		// Token: 0x06000471 RID: 1137
		IInternalConfigRecord GetConfigRecord(string configPath);

		// Token: 0x06000472 RID: 1138
		object GetSection(string section, string configPath);

		// Token: 0x06000473 RID: 1139
		string GetUniqueConfigPath(string configPath);

		// Token: 0x06000474 RID: 1140
		IInternalConfigRecord GetUniqueConfigRecord(string configPath);

		// Token: 0x06000475 RID: 1141
		void Init(IInternalConfigHost host, bool isDesignTime);

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000476 RID: 1142
		bool IsDesignTime { get; }

		// Token: 0x06000477 RID: 1143
		void RemoveConfig(string configPath);

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x06000478 RID: 1144
		// (remove) Token: 0x06000479 RID: 1145
		event InternalConfigEventHandler ConfigChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x0600047A RID: 1146
		// (remove) Token: 0x0600047B RID: 1147
		event InternalConfigEventHandler ConfigRemoved;
	}
}
