using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000466 RID: 1126
	public interface IReferenceService
	{
		// Token: 0x06002461 RID: 9313
		IComponent GetComponent(object reference);

		// Token: 0x06002462 RID: 9314
		object GetReference(string name);

		// Token: 0x06002463 RID: 9315
		string GetName(object reference);

		// Token: 0x06002464 RID: 9316
		object[] GetReferences();

		// Token: 0x06002465 RID: 9317
		object[] GetReferences(Type baseType);
	}
}
