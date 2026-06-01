using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x02000400 RID: 1024
	public interface INotifyDataErrorInfo
	{
		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002141 RID: 8513
		bool HasErrors { get; }

		// Token: 0x06002142 RID: 8514
		IEnumerable GetErrors(string propertyName);

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002143 RID: 8515
		// (remove) Token: 0x06002144 RID: 8516
		event EventHandler<DataErrorsChangedEventArgs> ErrorsChanged;
	}
}
