using System;
using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000421 RID: 1057
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class TypeConverter
	{
		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x0600225C RID: 8796 RVA: 0x000778CA File Offset: 0x00075ACA
		private static bool UseCompatibleTypeConversion
		{
			get
			{
				return TypeConverter.useCompatibleTypeConversion;
			}
		}

		// Token: 0x0600225D RID: 8797 RVA: 0x000778D3 File Offset: 0x00075AD3
		public bool CanConvertFrom(Type sourceType)
		{
			return this.CanConvertFrom(null, sourceType);
		}

		// Token: 0x0600225E RID: 8798 RVA: 0x000778DD File Offset: 0x00075ADD
		public virtual bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			return sourceType == typeof(InstanceDescriptor);
		}

		// Token: 0x0600225F RID: 8799 RVA: 0x000778F4 File Offset: 0x00075AF4
		public bool CanConvertTo(Type destinationType)
		{
			return this.CanConvertTo(null, destinationType);
		}

		// Token: 0x06002260 RID: 8800 RVA: 0x000778FE File Offset: 0x00075AFE
		public virtual bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			return destinationType == typeof(string);
		}

		// Token: 0x06002261 RID: 8801 RVA: 0x00077910 File Offset: 0x00075B10
		public object ConvertFrom(object value)
		{
			return this.ConvertFrom(null, CultureInfo.CurrentCulture, value);
		}

		// Token: 0x06002262 RID: 8802 RVA: 0x00077920 File Offset: 0x00075B20
		public virtual object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			InstanceDescriptor instanceDescriptor = value as InstanceDescriptor;
			if (instanceDescriptor != null)
			{
				return instanceDescriptor.Invoke();
			}
			throw this.GetConvertFromException(value);
		}

		// Token: 0x06002263 RID: 8803 RVA: 0x00077945 File Offset: 0x00075B45
		public object ConvertFromInvariantString(string text)
		{
			return this.ConvertFromString(null, CultureInfo.InvariantCulture, text);
		}

		// Token: 0x06002264 RID: 8804 RVA: 0x00077954 File Offset: 0x00075B54
		public object ConvertFromInvariantString(ITypeDescriptorContext context, string text)
		{
			return this.ConvertFromString(context, CultureInfo.InvariantCulture, text);
		}

		// Token: 0x06002265 RID: 8805 RVA: 0x00077963 File Offset: 0x00075B63
		public object ConvertFromString(string text)
		{
			return this.ConvertFrom(null, null, text);
		}

		// Token: 0x06002266 RID: 8806 RVA: 0x0007796E File Offset: 0x00075B6E
		public object ConvertFromString(ITypeDescriptorContext context, string text)
		{
			return this.ConvertFrom(context, CultureInfo.CurrentCulture, text);
		}

		// Token: 0x06002267 RID: 8807 RVA: 0x0007797D File Offset: 0x00075B7D
		public object ConvertFromString(ITypeDescriptorContext context, CultureInfo culture, string text)
		{
			return this.ConvertFrom(context, culture, text);
		}

		// Token: 0x06002268 RID: 8808 RVA: 0x00077988 File Offset: 0x00075B88
		public object ConvertTo(object value, Type destinationType)
		{
			return this.ConvertTo(null, null, value, destinationType);
		}

		// Token: 0x06002269 RID: 8809 RVA: 0x00077994 File Offset: 0x00075B94
		public virtual object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType == null)
			{
				throw new ArgumentNullException("destinationType");
			}
			if (!(destinationType == typeof(string)))
			{
				throw this.GetConvertToException(value, destinationType);
			}
			if (value == null)
			{
				return string.Empty;
			}
			if (culture != null && culture != CultureInfo.CurrentCulture)
			{
				IFormattable formattable = value as IFormattable;
				if (formattable != null)
				{
					return formattable.ToString(null, culture);
				}
			}
			return value.ToString();
		}

		// Token: 0x0600226A RID: 8810 RVA: 0x00077A00 File Offset: 0x00075C00
		public string ConvertToInvariantString(object value)
		{
			return this.ConvertToString(null, CultureInfo.InvariantCulture, value);
		}

		// Token: 0x0600226B RID: 8811 RVA: 0x00077A0F File Offset: 0x00075C0F
		public string ConvertToInvariantString(ITypeDescriptorContext context, object value)
		{
			return this.ConvertToString(context, CultureInfo.InvariantCulture, value);
		}

		// Token: 0x0600226C RID: 8812 RVA: 0x00077A1E File Offset: 0x00075C1E
		public string ConvertToString(object value)
		{
			return (string)this.ConvertTo(null, CultureInfo.CurrentCulture, value, typeof(string));
		}

		// Token: 0x0600226D RID: 8813 RVA: 0x00077A3C File Offset: 0x00075C3C
		public string ConvertToString(ITypeDescriptorContext context, object value)
		{
			return (string)this.ConvertTo(context, CultureInfo.CurrentCulture, value, typeof(string));
		}

		// Token: 0x0600226E RID: 8814 RVA: 0x00077A5A File Offset: 0x00075C5A
		public string ConvertToString(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			return (string)this.ConvertTo(context, culture, value, typeof(string));
		}

		// Token: 0x0600226F RID: 8815 RVA: 0x00077A74 File Offset: 0x00075C74
		public object CreateInstance(IDictionary propertyValues)
		{
			return this.CreateInstance(null, propertyValues);
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual object CreateInstance(ITypeDescriptorContext context, IDictionary propertyValues)
		{
			return null;
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x00077A80 File Offset: 0x00075C80
		protected Exception GetConvertFromException(object value)
		{
			string text;
			if (value == null)
			{
				text = SR.GetString("(null)");
			}
			else
			{
				text = value.GetType().FullName;
			}
			throw new NotSupportedException(SR.GetString("{0} cannot convert from {1}.", new object[]
			{
				base.GetType().Name,
				text
			}));
		}

		// Token: 0x06002272 RID: 8818 RVA: 0x00077AD0 File Offset: 0x00075CD0
		protected Exception GetConvertToException(object value, Type destinationType)
		{
			string text;
			if (value == null)
			{
				text = SR.GetString("(null)");
			}
			else
			{
				text = value.GetType().FullName;
			}
			throw new NotSupportedException(SR.GetString("'{0}' is unable to convert '{1}' to '{2}'.", new object[]
			{
				base.GetType().Name,
				text,
				destinationType.FullName
			}));
		}

		// Token: 0x06002273 RID: 8819 RVA: 0x00077B29 File Offset: 0x00075D29
		public bool GetCreateInstanceSupported()
		{
			return this.GetCreateInstanceSupported(null);
		}

		// Token: 0x06002274 RID: 8820 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool GetCreateInstanceSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06002275 RID: 8821 RVA: 0x00077B32 File Offset: 0x00075D32
		public PropertyDescriptorCollection GetProperties(object value)
		{
			return this.GetProperties(null, value);
		}

		// Token: 0x06002276 RID: 8822 RVA: 0x00077B3C File Offset: 0x00075D3C
		public PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value)
		{
			return this.GetProperties(context, value, new Attribute[] { BrowsableAttribute.Yes });
		}

		// Token: 0x06002277 RID: 8823 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
		{
			return null;
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x00077B54 File Offset: 0x00075D54
		public bool GetPropertiesSupported()
		{
			return this.GetPropertiesSupported(null);
		}

		// Token: 0x06002279 RID: 8825 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x0600227A RID: 8826 RVA: 0x00077B5D File Offset: 0x00075D5D
		public ICollection GetStandardValues()
		{
			return this.GetStandardValues(null);
		}

		// Token: 0x0600227B RID: 8827 RVA: 0x00002F6A File Offset: 0x0000116A
		public virtual TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			return null;
		}

		// Token: 0x0600227C RID: 8828 RVA: 0x00077B66 File Offset: 0x00075D66
		public bool GetStandardValuesExclusive()
		{
			return this.GetStandardValuesExclusive(null);
		}

		// Token: 0x0600227D RID: 8829 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool GetStandardValuesExclusive(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x0600227E RID: 8830 RVA: 0x00077B6F File Offset: 0x00075D6F
		public bool GetStandardValuesSupported()
		{
			return this.GetStandardValuesSupported(null);
		}

		// Token: 0x0600227F RID: 8831 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool GetStandardValuesSupported(ITypeDescriptorContext context)
		{
			return false;
		}

		// Token: 0x06002280 RID: 8832 RVA: 0x00077B78 File Offset: 0x00075D78
		public bool IsValid(object value)
		{
			return this.IsValid(null, value);
		}

		// Token: 0x06002281 RID: 8833 RVA: 0x00077B84 File Offset: 0x00075D84
		public virtual bool IsValid(ITypeDescriptorContext context, object value)
		{
			if (TypeConverter.UseCompatibleTypeConversion)
			{
				return true;
			}
			bool flag = true;
			try
			{
				if (value == null || this.CanConvertFrom(context, value.GetType()))
				{
					this.ConvertFrom(context, CultureInfo.InvariantCulture, value);
				}
				else
				{
					flag = false;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x00077BD8 File Offset: 0x00075DD8
		protected PropertyDescriptorCollection SortProperties(PropertyDescriptorCollection props, string[] names)
		{
			props.Sort(names);
			return props;
		}

		// Token: 0x0400106D RID: 4205
		private const string s_UseCompatibleTypeConverterBehavior = "UseCompatibleTypeConverterBehavior";

		// Token: 0x0400106E RID: 4206
		private static volatile bool useCompatibleTypeConversion;

		// Token: 0x02000422 RID: 1058
		protected abstract class SimplePropertyDescriptor : PropertyDescriptor
		{
			// Token: 0x06002284 RID: 8836 RVA: 0x00077BE3 File Offset: 0x00075DE3
			protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType)
				: this(componentType, name, propertyType, new Attribute[0])
			{
			}

			// Token: 0x06002285 RID: 8837 RVA: 0x00077BF4 File Offset: 0x00075DF4
			protected SimplePropertyDescriptor(Type componentType, string name, Type propertyType, Attribute[] attributes)
				: base(name, attributes)
			{
				this.componentType = componentType;
				this.propertyType = propertyType;
			}

			// Token: 0x1700071B RID: 1819
			// (get) Token: 0x06002286 RID: 8838 RVA: 0x00077C0D File Offset: 0x00075E0D
			public override Type ComponentType
			{
				get
				{
					return this.componentType;
				}
			}

			// Token: 0x1700071C RID: 1820
			// (get) Token: 0x06002287 RID: 8839 RVA: 0x00077C15 File Offset: 0x00075E15
			public override bool IsReadOnly
			{
				get
				{
					return this.Attributes.Contains(ReadOnlyAttribute.Yes);
				}
			}

			// Token: 0x1700071D RID: 1821
			// (get) Token: 0x06002288 RID: 8840 RVA: 0x00077C27 File Offset: 0x00075E27
			public override Type PropertyType
			{
				get
				{
					return this.propertyType;
				}
			}

			// Token: 0x06002289 RID: 8841 RVA: 0x00077C30 File Offset: 0x00075E30
			public override bool CanResetValue(object component)
			{
				DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)this.Attributes[typeof(DefaultValueAttribute)];
				return defaultValueAttribute != null && defaultValueAttribute.Value.Equals(this.GetValue(component));
			}

			// Token: 0x0600228A RID: 8842 RVA: 0x00077C70 File Offset: 0x00075E70
			public override void ResetValue(object component)
			{
				DefaultValueAttribute defaultValueAttribute = (DefaultValueAttribute)this.Attributes[typeof(DefaultValueAttribute)];
				if (defaultValueAttribute != null)
				{
					this.SetValue(component, defaultValueAttribute.Value);
				}
			}

			// Token: 0x0600228B RID: 8843 RVA: 0x00003062 File Offset: 0x00001262
			public override bool ShouldSerializeValue(object component)
			{
				return false;
			}

			// Token: 0x0400106F RID: 4207
			private Type componentType;

			// Token: 0x04001070 RID: 4208
			private Type propertyType;
		}

		// Token: 0x02000423 RID: 1059
		public class StandardValuesCollection : ICollection, IEnumerable
		{
			// Token: 0x0600228C RID: 8844 RVA: 0x00077CA8 File Offset: 0x00075EA8
			public StandardValuesCollection(ICollection values)
			{
				if (values == null)
				{
					values = new object[0];
				}
				Array array = values as Array;
				if (array != null)
				{
					this.valueArray = array;
				}
				this.values = values;
			}

			// Token: 0x1700071E RID: 1822
			// (get) Token: 0x0600228D RID: 8845 RVA: 0x00077CDE File Offset: 0x00075EDE
			public int Count
			{
				get
				{
					if (this.valueArray != null)
					{
						return this.valueArray.Length;
					}
					return this.values.Count;
				}
			}

			// Token: 0x1700071F RID: 1823
			public object this[int index]
			{
				get
				{
					if (this.valueArray != null)
					{
						return this.valueArray.GetValue(index);
					}
					IList list = this.values as IList;
					if (list != null)
					{
						return list[index];
					}
					this.valueArray = new object[this.values.Count];
					this.values.CopyTo(this.valueArray, 0);
					return this.valueArray.GetValue(index);
				}
			}

			// Token: 0x0600228F RID: 8847 RVA: 0x00077D6D File Offset: 0x00075F6D
			public void CopyTo(Array array, int index)
			{
				this.values.CopyTo(array, index);
			}

			// Token: 0x06002290 RID: 8848 RVA: 0x00077D7C File Offset: 0x00075F7C
			public IEnumerator GetEnumerator()
			{
				return this.values.GetEnumerator();
			}

			// Token: 0x17000720 RID: 1824
			// (get) Token: 0x06002291 RID: 8849 RVA: 0x00077D89 File Offset: 0x00075F89
			int ICollection.Count
			{
				get
				{
					return this.Count;
				}
			}

			// Token: 0x17000721 RID: 1825
			// (get) Token: 0x06002292 RID: 8850 RVA: 0x00003062 File Offset: 0x00001262
			bool ICollection.IsSynchronized
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000722 RID: 1826
			// (get) Token: 0x06002293 RID: 8851 RVA: 0x00002F6A File Offset: 0x0000116A
			object ICollection.SyncRoot
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002294 RID: 8852 RVA: 0x00077D91 File Offset: 0x00075F91
			void ICollection.CopyTo(Array array, int index)
			{
				this.CopyTo(array, index);
			}

			// Token: 0x06002295 RID: 8853 RVA: 0x00077D9B File Offset: 0x00075F9B
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x04001071 RID: 4209
			private ICollection values;

			// Token: 0x04001072 RID: 4210
			private Array valueArray;
		}
	}
}
