using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x020003E4 RID: 996
	public class ReferenceConverter : TypeConverter
	{
		// Token: 0x060020B2 RID: 8370 RVA: 0x00070D52 File Offset: 0x0006EF52
		public ReferenceConverter(Type type)
		{
			this._type = type;
		}

		// Token: 0x060020B3 RID: 8371 RVA: 0x00070D61 File Offset: 0x0006EF61
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return (sourceType == typeof(string) && context != null) || base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060020B4 RID: 8372 RVA: 0x00070D84 File Offset: 0x0006EF84
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				string text = ((string)value).Trim();
				if (!string.Equals(text, ReferenceConverter.s_none) && context != null)
				{
					IReferenceService referenceService = (IReferenceService)context.GetService(typeof(IReferenceService));
					if (referenceService != null)
					{
						object reference = referenceService.GetReference(text);
						if (reference != null)
						{
							return reference;
						}
					}
					IContainer container = context.Container;
					if (container != null)
					{
						object obj = container.Components[text];
						if (obj != null)
						{
							return obj;
						}
					}
				}
				return null;
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060020B5 RID: 8373 RVA: 0x00070E08 File Offset: 0x0006F008
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				return base.ConvertTo(context, culture, value, destinationType);
			}
			if (value != null)
			{
				IReferenceService referenceService = (IReferenceService)((context != null) ? context.GetService(typeof(IReferenceService)) : null);
				if (referenceService != null)
				{
					string name = referenceService.GetName(value);
					if (name != null)
					{
						return name;
					}
				}
				if (!Marshal.IsComObject(value) && value is IComponent)
				{
					ISite site = ((IComponent)value).Site;
					string text = ((site != null) ? site.Name : null);
					if (text != null)
					{
						return text;
					}
				}
				return string.Empty;
			}
			return ReferenceConverter.s_none;
		}

		// Token: 0x060020B6 RID: 8374 RVA: 0x00070EB0 File Offset: 0x0006F0B0
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			object[] array = null;
			if (context != null)
			{
				List<object> list = new List<object>();
				list.Add(null);
				IReferenceService referenceService = (IReferenceService)context.GetService(typeof(IReferenceService));
				if (referenceService != null)
				{
					object[] references = referenceService.GetReferences(this._type);
					int num = references.Length;
					for (int i = 0; i < num; i++)
					{
						if (this.IsValueAllowed(context, references[i]))
						{
							list.Add(references[i]);
						}
					}
				}
				else
				{
					IContainer container = context.Container;
					if (container != null)
					{
						foreach (object obj in container.Components)
						{
							IComponent component = (IComponent)obj;
							if (component != null && this._type.IsInstanceOfType(component) && this.IsValueAllowed(context, component))
							{
								list.Add(component);
							}
						}
					}
				}
				array = list.ToArray();
				Array.Sort(array, 0, array.Length, new ReferenceConverter.ReferenceComparer(this));
			}
			return new TypeConverter.StandardValuesCollection(array);
		}

		// Token: 0x060020B7 RID: 8375 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060020B8 RID: 8376 RVA: 0x0000390E File Offset: 0x00001B0E
		public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return true;
		}

		// Token: 0x060020B9 RID: 8377 RVA: 0x0000390E File Offset: 0x00001B0E
		protected virtual bool IsValueAllowed(ITypeDescriptorContext context, object value)
		{
			return true;
		}

		// Token: 0x04000FD7 RID: 4055
		private static readonly string s_none = "(none)";

		// Token: 0x04000FD8 RID: 4056
		private Type _type;

		// Token: 0x020003E5 RID: 997
		private class ReferenceComparer : IComparer
		{
			// Token: 0x060020BB RID: 8379 RVA: 0x00070FD0 File Offset: 0x0006F1D0
			public ReferenceComparer(ReferenceConverter converter)
			{
				this._converter = converter;
			}

			// Token: 0x060020BC RID: 8380 RVA: 0x00070FE0 File Offset: 0x0006F1E0
			public int Compare(object item1, object item2)
			{
				string text = this._converter.ConvertToString(item1);
				string text2 = this._converter.ConvertToString(item2);
				return string.Compare(text, text2, false, CultureInfo.InvariantCulture);
			}

			// Token: 0x04000FD9 RID: 4057
			private ReferenceConverter _converter;
		}
	}
}
