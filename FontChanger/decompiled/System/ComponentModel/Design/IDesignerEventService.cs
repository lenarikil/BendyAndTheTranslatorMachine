using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200045A RID: 1114
	public interface IDesignerEventService
	{
		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06002413 RID: 9235
		IDesignerHost ActiveDesigner { get; }

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06002414 RID: 9236
		DesignerCollection Designers { get; }

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06002415 RID: 9237
		// (remove) Token: 0x06002416 RID: 9238
		event ActiveDesignerEventHandler ActiveDesignerChanged;

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06002417 RID: 9239
		// (remove) Token: 0x06002418 RID: 9240
		event DesignerEventHandler DesignerCreated;

		// Token: 0x1400003C RID: 60
		// (add) Token: 0x06002419 RID: 9241
		// (remove) Token: 0x0600241A RID: 9242
		event DesignerEventHandler DesignerDisposed;

		// Token: 0x1400003D RID: 61
		// (add) Token: 0x0600241B RID: 9243
		// (remove) Token: 0x0600241C RID: 9244
		event EventHandler SelectionChanged;
	}
}
