using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Reflection;
using System.Text.RegularExpressions;

namespace System.Drawing.Printing
{
	// Token: 0x020000CC RID: 204
	public class MarginsConverter : ExpandableObjectConverter
	{
		// Token: 0x06000AD4 RID: 2772 RVA: 0x00003338 File Offset: 0x00001538
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x0000BB98 File Offset: 0x00009D98
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000AD6 RID: 2774 RVA: 0x000187A4 File Offset: 0x000169A4
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				return base.ConvertFrom(context, culture, value);
			}
			if (value == null)
			{
				return new Margins();
			}
			string text = "( |\\t)*";
			text = text + ";" + text;
			Match match = new Regex(string.Concat(new string[] { "(?<left>\\d+)", text, "(?<right>\\d+)", text, "(?<top>\\d+)", text, "(?<bottom>\\d+)" })).Match(value as string);
			if (!match.Success)
			{
				throw new ArgumentException("value");
			}
			int num;
			int num2;
			int num3;
			int num4;
			try
			{
				num = int.Parse(match.Groups["left"].Value);
				num2 = int.Parse(match.Groups["right"].Value);
				num3 = int.Parse(match.Groups["top"].Value);
				num4 = int.Parse(match.Groups["bottom"].Value);
			}
			catch (Exception ex)
			{
				throw new ArgumentException("value", ex);
			}
			return new Margins(num, num2, num3, num4);
		}

		// Token: 0x06000AD7 RID: 2775 RVA: 0x000188D8 File Offset: 0x00016AD8
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && value is Margins)
			{
				Margins margins = value as Margins;
				return string.Format("{0}; {1}; {2}; {3}", new object[] { margins.Left, margins.Right, margins.Top, margins.Bottom });
			}
			if (destinationType == typeof(InstanceDescriptor) && value is Margins)
			{
				Margins margins2 = (Margins)value;
				return new InstanceDescriptor(typeof(Margins).GetTypeInfo().GetConstructor(new Type[]
				{
					typeof(int),
					typeof(int),
					typeof(int),
					typeof(int)
				}), new object[] { margins2.Left, margins2.Right, margins2.Top, margins2.Bottom });
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x00003610 File Offset: 0x00001810
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x00018A18 File Offset: 0x00016C18
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			object obj;
			try
			{
				obj = new Margins
				{
					Left = int.Parse(propertyValues["Left"].ToString()),
					Right = int.Parse(propertyValues["Right"].ToString()),
					Top = int.Parse(propertyValues["Top"].ToString()),
					Bottom = int.Parse(propertyValues["Bottom"].ToString())
				};
			}
			catch (Exception)
			{
				obj = null;
			}
			return obj;
		}
	}
}
