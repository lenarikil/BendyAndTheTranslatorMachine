using System;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace System.Drawing
{
	// Token: 0x02000070 RID: 112
	public sealed class FontFamily : MarshalByRefObject, IDisposable
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x0000C246 File Offset: 0x0000A446
		internal FontFamily(IntPtr fntfamily)
		{
			this.nativeFontFamily = fntfamily;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000C260 File Offset: 0x0000A460
		internal unsafe void refreshName()
		{
			if (this.nativeFontFamily == IntPtr.Zero)
			{
				return;
			}
			char* ptr = stackalloc char[(UIntPtr)64];
			GDIPlus.CheckStatus(GDIPlus.GdipGetFamilyName(this.nativeFontFamily, (IntPtr)((void*)ptr), 0));
			this.name = Marshal.PtrToStringUni((IntPtr)((void*)ptr));
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000C2B0 File Offset: 0x0000A4B0
		~FontFamily()
		{
			this.Dispose();
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		internal IntPtr NativeObject
		{
			get
			{
				return this.nativeFontFamily;
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		internal IntPtr NativeFamily
		{
			get
			{
				return this.nativeFontFamily;
			}
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000C2E4 File Offset: 0x0000A4E4
		public FontFamily(GenericFontFamilies genericFamily)
		{
			Status status;
			switch (genericFamily)
			{
			case GenericFontFamilies.Serif:
				status = GDIPlus.GdipGetGenericFontFamilySerif(out this.nativeFontFamily);
				goto IL_004D;
			case GenericFontFamilies.SansSerif:
				status = GDIPlus.GdipGetGenericFontFamilySansSerif(out this.nativeFontFamily);
				goto IL_004D;
			}
			status = GDIPlus.GdipGetGenericFontFamilyMonospace(out this.nativeFontFamily);
			IL_004D:
			GDIPlus.CheckStatus(status);
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000C344 File Offset: 0x0000A544
		public FontFamily(string name)
			: this(name, null)
		{
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000C350 File Offset: 0x0000A550
		public FontFamily(string name, FontCollection fontCollection)
		{
			IntPtr intPtr = ((fontCollection == null) ? IntPtr.Zero : fontCollection._nativeFontCollection);
			GDIPlus.CheckStatus(GDIPlus.GdipCreateFontFamilyFromName(name, intPtr, out this.nativeFontFamily));
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x0000C391 File Offset: 0x0000A591
		public string Name
		{
			get
			{
				if (this.nativeFontFamily == IntPtr.Zero)
				{
					throw new ArgumentException("Name", Locale.GetText("Object was disposed."));
				}
				if (this.name == null)
				{
					this.refreshName();
				}
				return this.name;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000C3CE File Offset: 0x0000A5CE
		public static FontFamily GenericMonospace
		{
			get
			{
				return new FontFamily(GenericFontFamilies.Monospace);
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000C3D6 File Offset: 0x0000A5D6
		public static FontFamily GenericSansSerif
		{
			get
			{
				return new FontFamily(GenericFontFamilies.SansSerif);
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000C3DE File Offset: 0x0000A5DE
		public static FontFamily GenericSerif
		{
			get
			{
				return new FontFamily(GenericFontFamilies.Serif);
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000C3E8 File Offset: 0x0000A5E8
		public int GetCellAscent(FontStyle style)
		{
			short num;
			GDIPlus.CheckStatus(GDIPlus.GdipGetCellAscent(this.nativeFontFamily, (int)style, out num));
			return (int)num;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000C40C File Offset: 0x0000A60C
		public int GetCellDescent(FontStyle style)
		{
			short num;
			GDIPlus.CheckStatus(GDIPlus.GdipGetCellDescent(this.nativeFontFamily, (int)style, out num));
			return (int)num;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000C430 File Offset: 0x0000A630
		public int GetEmHeight(FontStyle style)
		{
			short num;
			GDIPlus.CheckStatus(GDIPlus.GdipGetEmHeight(this.nativeFontFamily, (int)style, out num));
			return (int)num;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0000C454 File Offset: 0x0000A654
		public int GetLineSpacing(FontStyle style)
		{
			short num;
			GDIPlus.CheckStatus(GDIPlus.GdipGetLineSpacing(this.nativeFontFamily, (int)style, out num));
			return (int)num;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0000C478 File Offset: 0x0000A678
		[MonoDocumentationNote("When used with libgdiplus this method always return true (styles are created on demand).")]
		public bool IsStyleAvailable(FontStyle style)
		{
			bool flag;
			GDIPlus.CheckStatus(GDIPlus.GdipIsStyleAvailable(this.nativeFontFamily, (int)style, out flag));
			return flag;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0000C499 File Offset: 0x0000A699
		public void Dispose()
		{
			if (this.nativeFontFamily != IntPtr.Zero)
			{
				Status status = GDIPlus.GdipDeleteFontFamily(this.nativeFontFamily);
				this.nativeFontFamily = IntPtr.Zero;
				GC.SuppressFinalize(this);
				GDIPlus.CheckStatus(status);
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000C4D0 File Offset: 0x0000A6D0
		public override bool Equals(object obj)
		{
			FontFamily fontFamily = obj as FontFamily;
			return fontFamily != null && this.Name == fontFamily.Name;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000C4FA File Offset: 0x0000A6FA
		public override int GetHashCode()
		{
			return this.Name.GetHashCode();
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000C507 File Offset: 0x0000A707
		public static FontFamily[] Families
		{
			get
			{
				return new InstalledFontCollection().Families;
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0000C513 File Offset: 0x0000A713
		public static FontFamily[] GetFamilies(Graphics graphics)
		{
			if (graphics == null)
			{
				throw new ArgumentNullException("graphics");
			}
			return new InstalledFontCollection().Families;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0000C52D File Offset: 0x0000A72D
		[MonoLimitation("The language parameter is ignored. We always return the name using the default system language.")]
		public string GetName(int language)
		{
			return this.Name;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0000C535 File Offset: 0x0000A735
		public override string ToString()
		{
			return "[FontFamily: Name=" + this.Name + "]";
		}

		// Token: 0x04000492 RID: 1170
		private string name;

		// Token: 0x04000493 RID: 1171
		private IntPtr nativeFontFamily = IntPtr.Zero;
	}
}
