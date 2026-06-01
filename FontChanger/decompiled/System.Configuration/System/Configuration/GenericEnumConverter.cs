using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000042 RID: 66
	public sealed class GenericEnumConverter : ConfigurationConverterBase
	{
		// Token: 0x06000240 RID: 576 RVA: 0x000079FD File Offset: 0x00005BFD
		public GenericEnumConverter(Type typeEnum)
		{
			if (typeEnum == null)
			{
				throw new ArgumentNullException("typeEnum");
			}
			this.typeEnum = typeEnum;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x00007A20 File Offset: 0x00005C20
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			if (data == null)
			{
				throw new ArgumentException();
			}
			return Enum.Parse(this.typeEnum, (string)data);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00007A3C File Offset: 0x00005C3C
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			return value.ToString();
		}

		// Token: 0x040000EA RID: 234
		private Type typeEnum;
	}
}
