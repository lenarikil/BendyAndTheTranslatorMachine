using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200045C RID: 1116
	public interface IDesignerHost : IServiceContainer, IServiceProvider
	{
		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06002423 RID: 9251
		bool Loading { get; }

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06002424 RID: 9252
		bool InTransaction { get; }

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002425 RID: 9253
		IContainer Container { get; }

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002426 RID: 9254
		IComponent RootComponent { get; }

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002427 RID: 9255
		string RootComponentClassName { get; }

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002428 RID: 9256
		string TransactionDescription { get; }

		// Token: 0x1400003E RID: 62
		// (add) Token: 0x06002429 RID: 9257
		// (remove) Token: 0x0600242A RID: 9258
		event EventHandler Activated;

		// Token: 0x1400003F RID: 63
		// (add) Token: 0x0600242B RID: 9259
		// (remove) Token: 0x0600242C RID: 9260
		event EventHandler Deactivated;

		// Token: 0x14000040 RID: 64
		// (add) Token: 0x0600242D RID: 9261
		// (remove) Token: 0x0600242E RID: 9262
		event EventHandler LoadComplete;

		// Token: 0x14000041 RID: 65
		// (add) Token: 0x0600242F RID: 9263
		// (remove) Token: 0x06002430 RID: 9264
		event DesignerTransactionCloseEventHandler TransactionClosed;

		// Token: 0x14000042 RID: 66
		// (add) Token: 0x06002431 RID: 9265
		// (remove) Token: 0x06002432 RID: 9266
		event DesignerTransactionCloseEventHandler TransactionClosing;

		// Token: 0x14000043 RID: 67
		// (add) Token: 0x06002433 RID: 9267
		// (remove) Token: 0x06002434 RID: 9268
		event EventHandler TransactionOpened;

		// Token: 0x14000044 RID: 68
		// (add) Token: 0x06002435 RID: 9269
		// (remove) Token: 0x06002436 RID: 9270
		event EventHandler TransactionOpening;

		// Token: 0x06002437 RID: 9271
		void Activate();

		// Token: 0x06002438 RID: 9272
		IComponent CreateComponent(Type componentClass);

		// Token: 0x06002439 RID: 9273
		IComponent CreateComponent(Type componentClass, string name);

		// Token: 0x0600243A RID: 9274
		DesignerTransaction CreateTransaction();

		// Token: 0x0600243B RID: 9275
		DesignerTransaction CreateTransaction(string description);

		// Token: 0x0600243C RID: 9276
		void DestroyComponent(IComponent component);

		// Token: 0x0600243D RID: 9277
		IDesigner GetDesigner(IComponent component);

		// Token: 0x0600243E RID: 9278
		Type GetType(string typeName);
	}
}
