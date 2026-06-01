using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200040E RID: 1038
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ComponentConverter : ReferenceConverter
	{
		// Token: 0x0600218E RID: 8590 RVA: 0x00072ADB File Offset: 0x00070CDB
		public ComponentConverter(Type type)
			: base(type)
		{
		}

		// Token: 0x0600218F RID: 8591 RVA: 0x0006C934 File Offset: 0x0006AB34
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return TypeDescriptor.GetProperties(value, attributes);
		}

		// Token: 0x06002190 RID: 8592 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
