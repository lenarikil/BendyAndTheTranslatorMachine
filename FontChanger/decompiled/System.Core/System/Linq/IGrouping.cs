using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x020000D0 RID: 208
	public interface IGrouping<out TKey, out TElement> : IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000777 RID: 1911
		TKey Key { get; }
	}
}
