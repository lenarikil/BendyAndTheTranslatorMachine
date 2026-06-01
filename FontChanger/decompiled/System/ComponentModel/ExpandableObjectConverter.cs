using System;

namespace System.ComponentModel
{
	// Token: 0x020003A9 RID: 937
	public class ExpandableObjectConverter : TypeConverter
	{
		// Token: 0x06001EB9 RID: 7865 RVA: 0x0006C934 File Offset: 0x0006AB34
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(value, attributes);
		}

		// Token: 0x06001EBA RID: 7866 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
