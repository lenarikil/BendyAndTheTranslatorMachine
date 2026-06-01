using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;

namespace System.Drawing.Design
{
	// Token: 0x0200012F RID: 303
	public class UITypeEditor
	{
		// Token: 0x06000DC1 RID: 3521 RVA: 0x0001F0D0 File Offset: 0x0001D2D0
		static UITypeEditor()
		{
			Hashtable hashtable = new Hashtable();
			hashtable[typeof(DateTime)] = "System.ComponentModel.Design.DateTimeEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(Array)] = "System.ComponentModel.Design.ArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(IList)] = "System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(ICollection)] = "System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(byte[])] = "System.ComponentModel.Design.BinaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(Stream)] = "System.ComponentModel.Design.BinaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(string[])] = "System.Windows.Forms.Design.StringArrayEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			hashtable[typeof(Collection<string>)] = "System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a";
			TypeDescriptor.AddEditorTable(typeof(UITypeEditor), hashtable);
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x06000DC3 RID: 3523 RVA: 0x0000C228 File Offset: 0x0000A428
		public virtual bool IsDropDownResizable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000DC4 RID: 3524 RVA: 0x0001F19B File Offset: 0x0001D39B
		public object EditValue(IServiceProvider provider, object value)
		{
			return this.EditValue(null, provider, value);
		}

		// Token: 0x06000DC5 RID: 3525 RVA: 0x0001F1A6 File Offset: 0x0001D3A6
		public virtual object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			return value;
		}

		// Token: 0x06000DC6 RID: 3526 RVA: 0x0001F1A9 File Offset: 0x0001D3A9
		public UITypeEditorEditStyle GetEditStyle()
		{
			return this.GetEditStyle(null);
		}

		// Token: 0x06000DC7 RID: 3527 RVA: 0x0001F1B2 File Offset: 0x0001D3B2
		public bool GetPaintValueSupported()
		{
			return this.GetPaintValueSupported(null);
		}

		// Token: 0x06000DC8 RID: 3528 RVA: 0x0000C228 File Offset: 0x0000A428
		public virtual bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06000DC9 RID: 3529 RVA: 0x00003610 File Offset: 0x00001810
		public virtual UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.None;
		}

		// Token: 0x06000DCA RID: 3530 RVA: 0x0001F1BB File Offset: 0x0001D3BB
		public void PaintValue(object value, Graphics canvas, Rectangle rectangle)
		{
			this.PaintValue(new PaintValueEventArgs(null, value, canvas, rectangle));
		}

		// Token: 0x06000DCB RID: 3531 RVA: 0x000049FE File Offset: 0x00002BFE
		public virtual void PaintValue(PaintValueEventArgs e)
		{
		}
	}
}
