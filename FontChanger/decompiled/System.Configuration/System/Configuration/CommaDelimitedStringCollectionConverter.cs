using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;

namespace System.Configuration
{
	// Token: 0x02000010 RID: 16
	public sealed class CommaDelimitedStringCollectionConverter : ConfigurationConverterBase
	{
		// Token: 0x06000037 RID: 55 RVA: 0x00002594 File Offset: 0x00000794
		public override object ConvertFrom(ITypeDescriptorContext ctx, CultureInfo ci, object data)
		{
			CommaDelimitedStringCollection commaDelimitedStringCollection = new CommaDelimitedStringCollection();
			foreach (string text in ((string)data).Split(',', StringSplitOptions.None))
			{
				commaDelimitedStringCollection.Add(text.Trim());
			}
			commaDelimitedStringCollection.UpdateStringHash();
			return commaDelimitedStringCollection;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000025DB File Offset: 0x000007DB
		public override object ConvertTo(ITypeDescriptorContext ctx, CultureInfo ci, object value, Type type)
		{
			if (value == null)
			{
				return null;
			}
			if (!typeof(StringCollection).IsAssignableFrom(value.GetType()))
			{
				throw new ArgumentException();
			}
			return value.ToString();
		}
	}
}
