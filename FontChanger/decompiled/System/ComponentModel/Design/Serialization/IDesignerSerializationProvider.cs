using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000489 RID: 1161
	public interface IDesignerSerializationProvider
	{
		// Token: 0x0600252D RID: 9517
		object GetSerializer(IDesignerSerializationManager manager, object currentSerializer, Type objectType, Type serializerType);
	}
}
