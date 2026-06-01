using System;
using System.Collections;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;

namespace System.Drawing.Design
{
	// Token: 0x02000123 RID: 291
	[Guid("4BACD258-DE64-4048-BC4E-FEDBEF9ACB76")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IToolboxService
	{
		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x06000D79 RID: 3449
		CategoryNameCollection CategoryNames { get; }

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x06000D7A RID: 3450
		// (set) Token: 0x06000D7B RID: 3451
		string SelectedCategory { get; set; }

		// Token: 0x06000D7C RID: 3452
		void AddCreator(ToolboxItemCreatorCallback creator, string format);

		// Token: 0x06000D7D RID: 3453
		void AddCreator(ToolboxItemCreatorCallback creator, string format, IDesignerHost host);

		// Token: 0x06000D7E RID: 3454
		void AddLinkedToolboxItem(ToolboxItem toolboxItem, IDesignerHost host);

		// Token: 0x06000D7F RID: 3455
		void AddLinkedToolboxItem(ToolboxItem toolboxItem, string category, IDesignerHost host);

		// Token: 0x06000D80 RID: 3456
		void AddToolboxItem(ToolboxItem toolboxItem);

		// Token: 0x06000D81 RID: 3457
		void AddToolboxItem(ToolboxItem toolboxItem, string category);

		// Token: 0x06000D82 RID: 3458
		ToolboxItem DeserializeToolboxItem(object serializedObject);

		// Token: 0x06000D83 RID: 3459
		ToolboxItem DeserializeToolboxItem(object serializedObject, IDesignerHost host);

		// Token: 0x06000D84 RID: 3460
		ToolboxItem GetSelectedToolboxItem();

		// Token: 0x06000D85 RID: 3461
		ToolboxItem GetSelectedToolboxItem(IDesignerHost host);

		// Token: 0x06000D86 RID: 3462
		ToolboxItemCollection GetToolboxItems();

		// Token: 0x06000D87 RID: 3463
		ToolboxItemCollection GetToolboxItems(IDesignerHost host);

		// Token: 0x06000D88 RID: 3464
		ToolboxItemCollection GetToolboxItems(string category);

		// Token: 0x06000D89 RID: 3465
		ToolboxItemCollection GetToolboxItems(string category, IDesignerHost host);

		// Token: 0x06000D8A RID: 3466
		bool IsSupported(object serializedObject, IDesignerHost host);

		// Token: 0x06000D8B RID: 3467
		bool IsSupported(object serializedObject, ICollection filterAttributes);

		// Token: 0x06000D8C RID: 3468
		bool IsToolboxItem(object serializedObject);

		// Token: 0x06000D8D RID: 3469
		bool IsToolboxItem(object serializedObject, IDesignerHost host);

		// Token: 0x06000D8E RID: 3470
		void Refresh();

		// Token: 0x06000D8F RID: 3471
		void RemoveCreator(string format);

		// Token: 0x06000D90 RID: 3472
		void RemoveCreator(string format, IDesignerHost host);

		// Token: 0x06000D91 RID: 3473
		void RemoveToolboxItem(ToolboxItem toolboxItem);

		// Token: 0x06000D92 RID: 3474
		void RemoveToolboxItem(ToolboxItem toolboxItem, string category);

		// Token: 0x06000D93 RID: 3475
		void SelectedToolboxItemUsed();

		// Token: 0x06000D94 RID: 3476
		object SerializeToolboxItem(ToolboxItem toolboxItem);

		// Token: 0x06000D95 RID: 3477
		bool SetCursor();

		// Token: 0x06000D96 RID: 3478
		void SetSelectedToolboxItem(ToolboxItem toolboxItem);
	}
}
