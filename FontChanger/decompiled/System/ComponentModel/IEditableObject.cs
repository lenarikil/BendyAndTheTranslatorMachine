using System;

namespace System.ComponentModel
{
	// Token: 0x020003FD RID: 1021
	public interface IEditableObject
	{
		// Token: 0x0600213B RID: 8507
		void BeginEdit();

		// Token: 0x0600213C RID: 8508
		void EndEdit();

		// Token: 0x0600213D RID: 8509
		void CancelEdit();
	}
}
