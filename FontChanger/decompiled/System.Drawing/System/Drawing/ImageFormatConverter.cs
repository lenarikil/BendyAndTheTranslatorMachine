using System;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Imaging;
using System.Globalization;
using System.Reflection;

namespace System.Drawing
{
	// Token: 0x02000083 RID: 131
	public class ImageFormatConverter : TypeConverter
	{
		// Token: 0x06000637 RID: 1591 RVA: 0x00003338 File Offset: 0x00001538
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0000BB98 File Offset: 0x00009D98
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string) || destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000120F0 File Offset: 0x000102F0
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			string text = value as string;
			if (text == null)
			{
				return base.ConvertFrom(context, culture, value);
			}
			if (text[0] == '[')
			{
				if (text.Equals(ImageFormat.Bmp.ToString()))
				{
					return ImageFormat.Bmp;
				}
				if (text.Equals(ImageFormat.Emf.ToString()))
				{
					return ImageFormat.Emf;
				}
				if (text.Equals(ImageFormat.Exif.ToString()))
				{
					return ImageFormat.Exif;
				}
				if (text.Equals(ImageFormat.Gif.ToString()))
				{
					return ImageFormat.Gif;
				}
				if (text.Equals(ImageFormat.Icon.ToString()))
				{
					return ImageFormat.Icon;
				}
				if (text.Equals(ImageFormat.Jpeg.ToString()))
				{
					return ImageFormat.Jpeg;
				}
				if (text.Equals(ImageFormat.MemoryBmp.ToString()))
				{
					return ImageFormat.MemoryBmp;
				}
				if (text.Equals(ImageFormat.Png.ToString()))
				{
					return ImageFormat.Png;
				}
				if (text.Equals(ImageFormat.Tiff.ToString()))
				{
					return ImageFormat.Tiff;
				}
				if (text.Equals(ImageFormat.Wmf.ToString()))
				{
					return ImageFormat.Wmf;
				}
			}
			else
			{
				if (string.Compare(text, "Bmp", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Bmp;
				}
				if (string.Compare(text, "Emf", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Emf;
				}
				if (string.Compare(text, "Exif", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Exif;
				}
				if (string.Compare(text, "Gif", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Gif;
				}
				if (string.Compare(text, "Icon", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Icon;
				}
				if (string.Compare(text, "Jpeg", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Jpeg;
				}
				if (string.Compare(text, "MemoryBmp", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.MemoryBmp;
				}
				if (string.Compare(text, "Png", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Png;
				}
				if (string.Compare(text, "Tiff", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Tiff;
				}
				if (string.Compare(text, "Wmf", StringComparison.OrdinalIgnoreCase) == 0)
				{
					return ImageFormat.Wmf;
				}
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x000122E4 File Offset: 0x000104E4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (value is ImageFormat)
			{
				ImageFormat imageFormat = (ImageFormat)value;
				string text = null;
				if (imageFormat.Guid.Equals(ImageFormat.Bmp.Guid))
				{
					text = "Bmp";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Emf.Guid))
				{
					text = "Emf";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Exif.Guid))
				{
					text = "Exif";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Gif.Guid))
				{
					text = "Gif";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Icon.Guid))
				{
					text = "Icon";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Jpeg.Guid))
				{
					text = "Jpeg";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.MemoryBmp.Guid))
				{
					text = "MemoryBmp";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Png.Guid))
				{
					text = "Png";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Tiff.Guid))
				{
					text = "Tiff";
				}
				else if (imageFormat.Guid.Equals(ImageFormat.Wmf.Guid))
				{
					text = "Wmf";
				}
				if (destinationType == typeof(string))
				{
					if (text == null)
					{
						return imageFormat.ToString();
					}
					return text;
				}
				else if (destinationType == typeof(InstanceDescriptor))
				{
					if (text != null)
					{
						return new InstanceDescriptor(typeof(ImageFormat).GetTypeInfo().GetProperty(text), null);
					}
					return new InstanceDescriptor(typeof(ImageFormat).GetTypeInfo().GetConstructor(new Type[] { typeof(Guid) }), new object[] { imageFormat.Guid });
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x0600063B RID: 1595 RVA: 0x00012508 File Offset: 0x00010708
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return new TypeConverter.StandardValuesCollection(new ImageFormat[]
			{
				ImageFormat.MemoryBmp,
				ImageFormat.Bmp,
				ImageFormat.Emf,
				ImageFormat.Wmf,
				ImageFormat.Gif,
				ImageFormat.Jpeg,
				ImageFormat.Png,
				ImageFormat.Tiff,
				ImageFormat.Exif,
				ImageFormat.Icon
			});
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x00003610 File Offset: 0x00001810
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
