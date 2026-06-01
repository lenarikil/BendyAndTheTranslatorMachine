using System;
using System.Collections;
using System.IO;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000480 RID: 1152
	public abstract class ComponentSerializationService
	{
		// Token: 0x060024F4 RID: 9460
		public abstract SerializationStore CreateStore();

		// Token: 0x060024F5 RID: 9461
		public abstract SerializationStore LoadStore(Stream stream);

		// Token: 0x060024F6 RID: 9462
		public abstract void Serialize(SerializationStore store, object value);

		// Token: 0x060024F7 RID: 9463
		public abstract void SerializeAbsolute(SerializationStore store, object value);

		// Token: 0x060024F8 RID: 9464
		public abstract void SerializeMember(SerializationStore store, object owningObject, MemberDescriptor member);

		// Token: 0x060024F9 RID: 9465
		public abstract void SerializeMemberAbsolute(SerializationStore store, object owningObject, MemberDescriptor member);

		// Token: 0x060024FA RID: 9466
		public abstract ICollection Deserialize(SerializationStore store);

		// Token: 0x060024FB RID: 9467
		public abstract ICollection Deserialize(SerializationStore store, IContainer container);

		// Token: 0x060024FC RID: 9468
		public abstract void DeserializeTo(SerializationStore store, IContainer container, bool validateRecycledTypes, bool applyDefaults);

		// Token: 0x060024FD RID: 9469 RVA: 0x000829E6 File Offset: 0x00080BE6
		public void DeserializeTo(SerializationStore store, IContainer container)
		{
			this.DeserializeTo(store, container, true, true);
		}

		// Token: 0x060024FE RID: 9470 RVA: 0x000829F2 File Offset: 0x00080BF2
		public void DeserializeTo(SerializationStore store, IContainer container, bool validateRecycledTypes)
		{
			this.DeserializeTo(store, container, validateRecycledTypes, true);
		}
	}
}
