using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Text;
using System.Globalization;
using System.Reflection;
using System.Text;

namespace System.Drawing
{
	// Token: 0x0200006D RID: 109
	public class FontConverter : TypeConverter
	{
		// Token: 0x0600047B RID: 1147 RVA: 0x0000BB70 File Offset: 0x00009D70
		~FontConverter()
		{
		}

		// Token: 0x0600047C RID: 1148 RVA: 0x00003338 File Offset: 0x00001538
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x0000BB98 File Offset: 0x00009D98
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x0000BBCC File Offset: 0x00009DCC
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == typeof(string) && value is Font)
			{
				Font font = (Font)value;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append(font.Name).Append(culture.TextInfo.ListSeparator[0].ToString() + " ");
				stringBuilder.Append(font.Size);
				switch (font.Unit)
				{
				case GraphicsUnit.World:
					stringBuilder.Append("world");
					break;
				case GraphicsUnit.Display:
					stringBuilder.Append("display");
					break;
				case GraphicsUnit.Pixel:
					stringBuilder.Append("px");
					break;
				case GraphicsUnit.Point:
					stringBuilder.Append("pt");
					break;
				case GraphicsUnit.Inch:
					stringBuilder.Append("in");
					break;
				case GraphicsUnit.Document:
					stringBuilder.Append("doc");
					break;
				case GraphicsUnit.Millimeter:
					stringBuilder.Append("mm");
					break;
				}
				if (font.Style != FontStyle.Regular)
				{
					stringBuilder.Append(culture.TextInfo.ListSeparator[0].ToString() + " style=").Append(font.Style);
				}
				return stringBuilder.ToString();
			}
			if (destinationType == typeof(InstanceDescriptor) && value is Font)
			{
				Font font2 = (Font)value;
				return new InstanceDescriptor(typeof(Font).GetTypeInfo().GetConstructor(new Type[]
				{
					typeof(string),
					typeof(float),
					typeof(FontStyle),
					typeof(GraphicsUnit)
				}), new object[] { font2.Name, font2.Size, font2.Style, font2.Unit });
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x0000BDEC File Offset: 0x00009FEC
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (!(value is string))
			{
				return base.ConvertFrom(context, culture, value);
			}
			string text = (string)value;
			text = text.Trim();
			if (text.Length == 0)
			{
				return null;
			}
			if (culture == null)
			{
				culture = CultureInfo.CurrentCulture;
			}
			string[] array = text.Split(new char[] { culture.TextInfo.ListSeparator[0] });
			if (array.Length < 1)
			{
				throw new ArgumentException("Failed to parse font format");
			}
			text = array[0];
			float num = 8f;
			string text2 = "px";
			GraphicsUnit graphicsUnit = GraphicsUnit.Pixel;
			if (array.Length > 1)
			{
				for (int i = 0; i < array[1].Length; i++)
				{
					if (char.IsLetter(array[1][i]))
					{
						num = (float)TypeDescriptor.GetConverter(typeof(float)).ConvertFromString(context, culture, array[1].Substring(0, i));
						text2 = array[1].Substring(i);
						break;
					}
				}
				if (text2 == "display")
				{
					graphicsUnit = GraphicsUnit.Display;
				}
				else if (text2 == "doc")
				{
					graphicsUnit = GraphicsUnit.Document;
				}
				else if (text2 == "pt")
				{
					graphicsUnit = GraphicsUnit.Point;
				}
				else if (text2 == "in")
				{
					graphicsUnit = GraphicsUnit.Inch;
				}
				else if (text2 == "mm")
				{
					graphicsUnit = GraphicsUnit.Millimeter;
				}
				else if (text2 == "px")
				{
					graphicsUnit = GraphicsUnit.Pixel;
				}
				else if (text2 == "world")
				{
					graphicsUnit = GraphicsUnit.World;
				}
			}
			FontStyle fontStyle = FontStyle.Regular;
			if (array.Length > 2)
			{
				for (int j = 2; j < array.Length; j++)
				{
					string text3 = array[j];
					if (text3.IndexOf("Regular") != -1)
					{
						fontStyle |= FontStyle.Regular;
					}
					if (text3.IndexOf("Bold") != -1)
					{
						fontStyle |= FontStyle.Bold;
					}
					if (text3.IndexOf("Italic") != -1)
					{
						fontStyle |= FontStyle.Italic;
					}
					if (text3.IndexOf("Strikeout") != -1)
					{
						fontStyle |= FontStyle.Strikeout;
					}
					if (text3.IndexOf("Underline") != -1)
					{
						fontStyle |= FontStyle.Underline;
					}
				}
			}
			return new Font(text, num, fontStyle, graphicsUnit);
		}

		// Token: 0x06000480 RID: 1152 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		public override object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			byte b = 1;
			float num = 8f;
			string text = null;
			bool flag = false;
			FontStyle fontStyle = FontStyle.Regular;
			FontFamily fontFamily = null;
			GraphicsUnit graphicsUnit = GraphicsUnit.Point;
			object obj;
			if ((obj = propertyValues["GdiCharSet"]) != null)
			{
				b = (byte)obj;
			}
			if ((obj = propertyValues["Size"]) != null)
			{
				num = (float)obj;
			}
			if ((obj = propertyValues["Unit"]) != null)
			{
				graphicsUnit = (GraphicsUnit)obj;
			}
			if ((obj = propertyValues["Name"]) != null)
			{
				text = (string)obj;
			}
			if ((obj = propertyValues["GdiVerticalFont"]) != null)
			{
				flag = (bool)obj;
			}
			if ((obj = propertyValues["Bold"]) != null && (bool)obj)
			{
				fontStyle |= FontStyle.Bold;
			}
			if ((obj = propertyValues["Italic"]) != null && (bool)obj)
			{
				fontStyle |= FontStyle.Italic;
			}
			if ((obj = propertyValues["Strikeout"]) != null && (bool)obj)
			{
				fontStyle |= FontStyle.Strikeout;
			}
			if ((obj = propertyValues["Underline"]) != null && (bool)obj)
			{
				fontStyle |= FontStyle.Underline;
			}
			if (text == null)
			{
				fontFamily = new FontFamily("Tahoma");
			}
			else
			{
				text = text.ToLower();
				foreach (FontFamily fontFamily2 in new InstalledFontCollection().Families)
				{
					if (text == fontFamily2.Name.ToLower())
					{
						fontFamily = fontFamily2;
						break;
					}
				}
				if (fontFamily == null)
				{
					foreach (FontFamily fontFamily3 in new PrivateFontCollection().Families)
					{
						if (text == fontFamily3.Name.ToLower())
						{
							fontFamily = fontFamily3;
							break;
						}
					}
				}
				if (fontFamily == null)
				{
					fontFamily = FontFamily.GenericSansSerif;
				}
			}
			return new Font(fontFamily, num, fontStyle, graphicsUnit, b, flag);
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x00003610 File Offset: 0x00001810
		public override bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000C1A0 File Offset: 0x0000A3A0
		public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			if (value is Font)
			{
				return TypeDescriptor.GetProperties(value, attributes);
			}
			return base.GetProperties(context, value, attributes);
		}

		// Token: 0x06000483 RID: 1155 RVA: 0x00003610 File Offset: 0x00001810
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x0200006E RID: 110
		public sealed class FontNameConverter : TypeConverter, IDisposable
		{
			// Token: 0x06000484 RID: 1156 RVA: 0x0000C1BB File Offset: 0x0000A3BB
			public FontNameConverter()
			{
				this.fonts = FontFamily.Families;
			}

			// Token: 0x06000485 RID: 1157 RVA: 0x000049FE File Offset: 0x00002BFE
			void IDisposable.Dispose()
			{
			}

			// Token: 0x06000486 RID: 1158 RVA: 0x00003338 File Offset: 0x00001538
			public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
			{
				return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
			}

			// Token: 0x06000487 RID: 1159 RVA: 0x0000C1CE File Offset: 0x0000A3CE
			public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
			{
				if (value is string)
				{
					return value;
				}
				return base.ConvertFrom(context, culture, value);
			}

			// Token: 0x06000488 RID: 1160 RVA: 0x0000C1E4 File Offset: 0x0000A3E4
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				string[] array = new string[this.fonts.Length];
				int i = this.fonts.Length;
				while (i > 0)
				{
					i--;
					array[i] = this.fonts[i].Name;
				}
				return new TypeConverter.StandardValuesCollection(array);
			}

			// Token: 0x06000489 RID: 1161 RVA: 0x0000C228 File Offset: 0x0000A428
			public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
			{
				return false;
			}

			// Token: 0x0600048A RID: 1162 RVA: 0x00003610 File Offset: 0x00001810
			public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
			{
				return true;
			}

			// Token: 0x04000491 RID: 1169
			private FontFamily[] fonts;
		}

		// Token: 0x0200006F RID: 111
		public class FontUnitConverter : EnumConverter
		{
			// Token: 0x0600048B RID: 1163 RVA: 0x0000C22B File Offset: 0x0000A42B
			public FontUnitConverter()
				: base(typeof(GraphicsUnit))
			{
			}

			// Token: 0x0600048C RID: 1164 RVA: 0x0000C23D File Offset: 0x0000A43D
			public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
			{
				return base.GetStandardValues(context);
			}
		}
	}
}
