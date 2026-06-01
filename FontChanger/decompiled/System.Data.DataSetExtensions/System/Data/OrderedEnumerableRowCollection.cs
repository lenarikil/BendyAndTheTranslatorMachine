using System;
using System.Collections.Generic;
using Unity;

namespace System.Data
{
	// Token: 0x0200000E RID: 14
	public sealed class OrderedEnumerableRowCollection<TRow> : EnumerableRowCollection<TRow>
	{
		// Token: 0x0600004C RID: 76 RVA: 0x00002DFA File Offset: 0x00000FFA
		internal OrderedEnumerableRowCollection(EnumerableRowCollection<TRow> enumerableTable, IEnumerable<TRow> enumerableRows)
			: base(enumerableTable, enumerableRows, null)
		{
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00002BA1 File Offset: 0x00000DA1
		internal OrderedEnumerableRowCollection()
		{
			ThrowStub.ThrowNotSupportedException();
		}
	}
}
