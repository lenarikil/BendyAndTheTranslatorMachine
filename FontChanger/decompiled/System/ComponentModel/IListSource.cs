using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003B7 RID: 951
	[MergableProperty(false)]
	public interface IListSource
	{
		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001F15 RID: 7957
		bool ContainsListCollection { get; }

		// Token: 0x06001F16 RID: 7958
		IList GetList();
	}
}
