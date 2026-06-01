using System;

namespace System.ComponentModel
{
	// Token: 0x020003B4 RID: 948
	public interface IDataErrorInfo
	{
		// Token: 0x1700064D RID: 1613
		string this[string columnName] { get; }

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001F11 RID: 7953
		string Error { get; }
	}
}
