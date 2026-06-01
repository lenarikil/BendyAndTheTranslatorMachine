using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003B0 RID: 944
	public interface IBindingListView : IBindingList, IList, ICollection, IEnumerable
	{
		// Token: 0x06001EEF RID: 7919
		void ApplySort(ListSortDescriptionCollection sorts);

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001EF0 RID: 7920
		// (set) Token: 0x06001EF1 RID: 7921
		string Filter { get; set; }

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001EF2 RID: 7922
		ListSortDescriptionCollection SortDescriptions { get; }

		// Token: 0x06001EF3 RID: 7923
		void RemoveFilter();

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001EF4 RID: 7924
		bool SupportsAdvancedSorting { get; }

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001EF5 RID: 7925
		bool SupportsFiltering { get; }
	}
}
