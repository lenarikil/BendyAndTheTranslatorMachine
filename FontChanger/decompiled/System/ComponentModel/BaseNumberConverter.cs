using System;
using System.Globalization;

namespace System.ComponentModel
{
	// Token: 0x02000381 RID: 897
	public abstract class BaseNumberConverter : TypeConverter
	{
		// Token: 0x06001D77 RID: 7543 RVA: 0x00018550 File Offset: 0x00016750
		internal BaseNumberConverter()
		{
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001D78 RID: 7544 RVA: 0x0000390E File Offset: 0x00001B0E
		internal virtual bool AllowHex
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001D79 RID: 7545
		internal abstract Type TargetType { get; }

		// Token: 0x06001D7A RID: 7546
		internal abstract object FromString(string value, int radix);

		// Token: 0x06001D7B RID: 7547
		internal abstract object FromString(string value, NumberFormatInfo formatInfo);

		// Token: 0x06001D7C RID: 7548
		internal abstract string ToString(object value, NumberFormatInfo formatInfo);

		// Token: 0x06001D7D RID: 7549 RVA: 0x0001846B File Offset: 0x0001666B
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x00068FAC File Offset: 0x000671AC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text != null)
			{
				text = text.Trim();
				try
				{
					if (this.AllowHex && text[0] == '#')
					{
						return this.FromString(text.Substring(1), 16);
					}
					if ((this.AllowHex && text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)) || text.StartsWith("&h", StringComparison.OrdinalIgnoreCase))
					{
						return this.FromString(text.Substring(2), 16);
					}
					if (culture == null)
					{
						culture = CultureInfo.CurrentCulture;
					}
					NumberFormatInfo numberFormatInfo = (NumberFormatInfo)culture.GetFormat(typeof(NumberFormatInfo));
					return this.FromString(text, numberFormatInfo);
				}
				catch (Exception ex)
				{
					throw new ArgumentException(SR.Format("{0} is not a valid value for {1}.", text, this.TargetType.Name), "value", ex);
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x00069094 File Offset: 0x00067294
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (destinationType == typeof(string) && value != null && this.TargetType.IsInstanceOfType(value))
			{
				if (culture == null)
				{
					culture = CultureInfo.CurrentCulture;
				}
				NumberFormatInfo numberFormatInfo = (NumberFormatInfo)culture.GetFormat(typeof(NumberFormatInfo));
				return this.ToString(value, numberFormatInfo);
			}
			if (destinationType.IsPrimitive)
			{
				return Convert.ChangeType(value, destinationType, culture);
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00069121 File Offset: 0x00067321
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return base.CanConvertTo(context, destinationType) || destinationType.IsPrimitive;
		}
	}
}
