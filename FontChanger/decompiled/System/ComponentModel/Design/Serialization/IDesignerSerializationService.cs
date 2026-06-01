using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x0200048A RID: 1162
	public interface IDesignerSerializationService
	{
		// Token: 0x0600252E RID: 9518
		ICollection Deserialize(object serializationData);

		// Token: 0x0600252F RID: 9519
		object Serialize(ICollection objects);
	}
}
