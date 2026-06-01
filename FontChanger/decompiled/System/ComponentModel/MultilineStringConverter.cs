using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x020003DA RID: 986
	public class MultilineStringConverter : TypeConverter
	{
		// Token: 0x06002022 RID: 8226 RVA: 0x0006F708 File Offset: 0x0006D908
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value is string)
			{
				return "(Text)";
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00002F6A File Offset: 0x0000116A
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x00003062 File Offset: 0x00001262
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}
	}
}
