using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000074 RID: 116
	public sealed class TypeNameConverter : ConfigurationConverterBase
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0000ADE5 File Offset: 0x00008FE5
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			return Type.GetType((string)data);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000ADF2 File Offset: 0x00008FF2
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value == null)
			{
				return null;
			}
			if (!(value is Type))
			{
				throw new ArgumentException("value");
			}
			return ((Type)value).AssemblyQualifiedName;
		}
	}
}
