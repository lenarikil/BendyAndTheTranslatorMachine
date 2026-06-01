using System;

namespace System.ComponentModel
{
	// Token: 0x020003B3 RID: 947
	public interface ICustomTypeDescriptor
	{
		// Token: 0x06001F04 RID: 7940
		AttributeCollection GetAttributes();

		// Token: 0x06001F05 RID: 7941
		string GetClassName();

		// Token: 0x06001F06 RID: 7942
		string GetComponentName();

		// Token: 0x06001F07 RID: 7943
		TypeConverter GetConverter();

		// Token: 0x06001F08 RID: 7944
		EventDescriptor GetDefaultEvent();

		// Token: 0x06001F09 RID: 7945
		PropertyDescriptor GetDefaultProperty();

		// Token: 0x06001F0A RID: 7946
		object GetEditor(Type editorBaseType);

		// Token: 0x06001F0B RID: 7947
		EventDescriptorCollection GetEvents();

		// Token: 0x06001F0C RID: 7948
		EventDescriptorCollection GetEvents(Attribute[] attributes);

		// Token: 0x06001F0D RID: 7949
		PropertyDescriptorCollection GetProperties();

		// Token: 0x06001F0E RID: 7950
		PropertyDescriptorCollection GetProperties(Attribute[] attributes);

		// Token: 0x06001F0F RID: 7951
		object GetPropertyOwner(PropertyDescriptor pd);
	}
}
