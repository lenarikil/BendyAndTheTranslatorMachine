using System;
using System.IO;
using System.Reflection;

namespace System.Drawing
{
	// Token: 0x0200008E RID: 142
	[AttributeUsage(AttributeTargets.Class)]
	public class ToolboxBitmapAttribute : Attribute
	{
		// Token: 0x060007AA RID: 1962 RVA: 0x00002064 File Offset: 0x00000264
		private ToolboxBitmapAttribute()
		{
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00002064 File Offset: 0x00000264
		public ToolboxBitmapAttribute(string imageFile)
		{
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00016760 File Offset: 0x00014960
		public ToolboxBitmapAttribute(Type t)
		{
			this.smallImage = ToolboxBitmapAttribute.GetImageFromResource(t, null, false);
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00016776 File Offset: 0x00014976
		public ToolboxBitmapAttribute(Type t, string name)
		{
			this.smallImage = ToolboxBitmapAttribute.GetImageFromResource(t, name, false);
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x0001678C File Offset: 0x0001498C
		public override bool Equals(object value)
		{
			return value is ToolboxBitmapAttribute && (value == this || ((ToolboxBitmapAttribute)value).smallImage == this.smallImage);
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000167B1 File Offset: 0x000149B1
		public override int GetHashCode()
		{
			return this.smallImage.GetHashCode() ^ this.bigImage.GetHashCode();
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000167CA File Offset: 0x000149CA
		public Image GetImage(object component)
		{
			return this.GetImage(component.GetType(), null, false);
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x000167DA File Offset: 0x000149DA
		public Image GetImage(object component, bool large)
		{
			return this.GetImage(component.GetType(), null, large);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x000167EA File Offset: 0x000149EA
		public Image GetImage(Type type)
		{
			return this.GetImage(type, null, false);
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x000167F5 File Offset: 0x000149F5
		public Image GetImage(Type type, bool large)
		{
			return this.GetImage(type, null, large);
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00016800 File Offset: 0x00014A00
		public Image GetImage(Type type, string imgName, bool large)
		{
			if (this.smallImage == null)
			{
				this.smallImage = ToolboxBitmapAttribute.GetImageFromResource(type, imgName, false);
			}
			if (large)
			{
				if (this.bigImage == null)
				{
					this.bigImage = new Bitmap(this.smallImage, 32, 32);
				}
				return this.bigImage;
			}
			return this.smallImage;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00016850 File Offset: 0x00014A50
		public static Image GetImageFromResource(Type t, string imageName, bool large)
		{
			if (imageName == null)
			{
				imageName = t.Name + ".bmp";
			}
			Image image;
			try
			{
				Bitmap bitmap;
				using (Stream manifestResourceStream = t.GetTypeInfo().Assembly.GetManifestResourceStream(t.Namespace + "." + imageName))
				{
					if (manifestResourceStream == null)
					{
						return null;
					}
					bitmap = new Bitmap(manifestResourceStream, false);
				}
				if (large)
				{
					image = new Bitmap(bitmap, 32, 32);
				}
				else
				{
					image = bitmap;
				}
			}
			catch
			{
				image = null;
			}
			return image;
		}

		// Token: 0x04000592 RID: 1426
		private Image smallImage;

		// Token: 0x04000593 RID: 1427
		private Image bigImage;

		// Token: 0x04000594 RID: 1428
		public static readonly ToolboxBitmapAttribute Default = new ToolboxBitmapAttribute();
	}
}
