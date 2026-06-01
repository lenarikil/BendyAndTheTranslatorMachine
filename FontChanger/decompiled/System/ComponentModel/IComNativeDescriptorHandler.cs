using System;

namespace System.ComponentModel
{
	// Token: 0x020003B2 RID: 946
	[Obsolete("This interface has been deprecated. Add a TypeDescriptionProvider to handle type TypeDescriptor.ComObjectType instead.  https://go.microsoft.com/fwlink/?linkid=14202")]
	public interface IComNativeDescriptorHandler
	{
		// Token: 0x06001EF8 RID: 7928
		AttributeCollection GetAttributes(object component);

		// Token: 0x06001EF9 RID: 7929
		string GetClassName(object component);

		// Token: 0x06001EFA RID: 7930
		TypeConverter GetConverter(object component);

		// Token: 0x06001EFB RID: 7931
		EventDescriptor GetDefaultEvent(object component);

		// Token: 0x06001EFC RID: 7932
		PropertyDescriptor GetDefaultProperty(object component);

		// Token: 0x06001EFD RID: 7933
		object GetEditor(object component, Type baseEditorType);

		// Token: 0x06001EFE RID: 7934
		string GetName(object component);

		// Token: 0x06001EFF RID: 7935
		EventDescriptorCollection GetEvents(object component);

		// Token: 0x06001F00 RID: 7936
		EventDescriptorCollection GetEvents(object component, Attribute[] attributes);

		// Token: 0x06001F01 RID: 7937
		PropertyDescriptorCollection GetProperties(object component, Attribute[] attributes);

		// Token: 0x06001F02 RID: 7938
		object GetPropertyValue(object component, string propertyName, ref bool success);

		// Token: 0x06001F03 RID: 7939
		object GetPropertyValue(object component, int dispid, ref bool success);
	}
}
