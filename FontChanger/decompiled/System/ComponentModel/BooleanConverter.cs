using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x02000386 RID: 902
	public class BooleanConverter : TypeConverter
	{
		// Token: 0x06001DC6 RID: 7622 RVA: 0x0001846B File Offset: 0x0001666B
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06001DC7 RID: 7623 RVA: 0x000698A0 File Offset: 0x00067AA0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
				try
				{
					return bool.Parse(text);
				}
				catch (FormatException ex)
				{
					throw new FormatException(SR.Format("{0} is not a valid value for {1}.", (string)value, "Boolean"), ex);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x00069904 File Offset: 0x00067B04
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			TypeConverter.StandardValuesCollection standardValuesCollection;
			if ((standardValuesCollection = BooleanConverter.s_values) == null)
			{
				standardValuesCollection = (BooleanConverter.s_values = new TypeConverter.StandardValuesCollection(new object[] { true, false }));
			}
			return standardValuesCollection;
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x04000EF5 RID: 3829
		private static volatile TypeConverter.StandardValuesCollection s_values;
	}
}
