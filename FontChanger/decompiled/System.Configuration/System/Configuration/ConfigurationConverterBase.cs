using System;
using System.ComponentModel;

namespace System.Configuration
{
	// Token: 0x02000018 RID: 24
	public abstract class ConfigurationConverterBase : TypeConverter
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000035AB File Offset: 0x000017AB
		public override bool CanConvertFrom(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string) || base.CanConvertFrom(ctx, type);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x000035C9 File Offset: 0x000017C9
		public override bool CanConvertTo(ITypeDescriptorContext ctx, Type type)
		{
			return type == typeof(string) || base.CanConvertTo(ctx, type);
		}
	}
}
