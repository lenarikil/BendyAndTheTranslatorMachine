using System;

namespace System.ComponentModel.Design
{
	// Token: 0x0200046A RID: 1130
	public interface IServiceContainer : IServiceProvider
	{
		// Token: 0x06002474 RID: 9332
		void AddService(Type serviceType, object serviceInstance);

		// Token: 0x06002475 RID: 9333
		void AddService(Type serviceType, object serviceInstance, bool promote);

		// Token: 0x06002476 RID: 9334
		void AddService(Type serviceType, ServiceCreatorCallback callback);

		// Token: 0x06002477 RID: 9335
		void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote);

		// Token: 0x06002478 RID: 9336
		void RemoveService(Type serviceType);

		// Token: 0x06002479 RID: 9337
		void RemoveService(Type serviceType, bool promote);
	}
}
