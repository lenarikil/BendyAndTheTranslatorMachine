using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000465 RID: 1125
	public interface IMenuCommandService
	{
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002459 RID: 9305
		DesignerVerbCollection Verbs { get; }

		// Token: 0x0600245A RID: 9306
		void AddCommand(MenuCommand command);

		// Token: 0x0600245B RID: 9307
		void AddVerb(DesignerVerb verb);

		// Token: 0x0600245C RID: 9308
		MenuCommand FindCommand(CommandID commandID);

		// Token: 0x0600245D RID: 9309
		bool GlobalInvoke(CommandID commandID);

		// Token: 0x0600245E RID: 9310
		void RemoveCommand(MenuCommand command);

		// Token: 0x0600245F RID: 9311
		void RemoveVerb(DesignerVerb verb);

		// Token: 0x06002460 RID: 9312
		void ShowContextMenu(CommandID menuID, int x, int y);
	}
}
