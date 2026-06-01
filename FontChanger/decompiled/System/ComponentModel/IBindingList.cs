using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003AF RID: 943
	public interface IBindingList : IList, ICollection, IEnumerable
	{
		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x06001EDE RID: 7902
		bool AllowNew { get; }

		// Token: 0x06001EDF RID: 7903
		object AddNew();

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x06001EE0 RID: 7904
		bool AllowEdit { get; }

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x06001EE1 RID: 7905
		bool AllowRemove { get; }

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x06001EE2 RID: 7906
		bool SupportsChangeNotification { get; }

		// Token: 0x17000644 RID: 1604
		// (get) Token: 0x06001EE3 RID: 7907
		bool SupportsSearching { get; }

		// Token: 0x17000645 RID: 1605
		// (get) Token: 0x06001EE4 RID: 7908
		bool SupportsSorting { get; }

		// Token: 0x17000646 RID: 1606
		// (get) Token: 0x06001EE5 RID: 7909
		bool IsSorted { get; }

		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06001EE6 RID: 7910
		PropertyDescriptor SortProperty { get; }

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x06001EE7 RID: 7911
		ListSortDirection SortDirection { get; }

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06001EE8 RID: 7912
		// (remove) Token: 0x06001EE9 RID: 7913
		event ListChangedEventHandler ListChanged;

		// Token: 0x06001EEA RID: 7914
		void AddIndex(PropertyDescriptor property);

		// Token: 0x06001EEB RID: 7915
		void ApplySort(PropertyDescriptor property, ListSortDirection direction);

		// Token: 0x06001EEC RID: 7916
		int Find(PropertyDescriptor property, object key);

		// Token: 0x06001EED RID: 7917
		void RemoveIndex(PropertyDescriptor property);

		// Token: 0x06001EEE RID: 7918
		void RemoveSort();
	}
}
