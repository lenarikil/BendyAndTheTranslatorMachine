using System;

namespace System.Drawing.Design
{
	// Token: 0x02000124 RID: 292
	public interface IToolboxUser
	{
		// Token: 0x06000D97 RID: 3479
		bool GetToolSupported(ToolboxItem tool);

		// Token: 0x06000D98 RID: 3480
		void ToolPicked(ToolboxItem tool);
	}
}
