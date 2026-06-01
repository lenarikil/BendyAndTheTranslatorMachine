using System;
using System.Collections;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000488 RID: 1160
	public interface IDesignerSerializationManager : IServiceProvider
	{
		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x0600251E RID: 9502
		ContextStack Context { get; }

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x0600251F RID: 9503
		PropertyDescriptorCollection Properties { get; }

		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06002520 RID: 9504
		// (remove) Token: 0x06002521 RID: 9505
		event ResolveNameEventHandler ResolveName;

		// Token: 0x14000049 RID: 73
		// (add) Token: 0x06002522 RID: 9506
		// (remove) Token: 0x06002523 RID: 9507
		event EventHandler SerializationComplete;

		// Token: 0x06002524 RID: 9508
		void AddSerializationProvider(IDesignerSerializationProvider provider);

		// Token: 0x06002525 RID: 9509
		object CreateInstance(Type type, ICollection arguments, string name, bool addToContainer);

		// Token: 0x06002526 RID: 9510
		object GetInstance(string name);

		// Token: 0x06002527 RID: 9511
		string GetName(object value);

		// Token: 0x06002528 RID: 9512
		object GetSerializer(Type objectType, Type serializerType);

		// Token: 0x06002529 RID: 9513
		Type GetType(string typeName);

		// Token: 0x0600252A RID: 9514
		void RemoveSerializationProvider(IDesignerSerializationProvider provider);

		// Token: 0x0600252B RID: 9515
		void ReportError(object errorInformation);

		// Token: 0x0600252C RID: 9516
		void SetName(object instance, string name);
	}
}
