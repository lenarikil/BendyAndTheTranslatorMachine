using System;
using System.Collections;

namespace System.ComponentModel
{
	// Token: 0x020003DF RID: 991
	public abstract class PropertyDescriptor : MemberDescriptor
	{
		// Token: 0x0600204C RID: 8268 RVA: 0x0006C2CB File Offset: 0x0006A4CB
		protected PropertyDescriptor(string name, Attribute[] attrs)
			: base(name, attrs)
		{
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x0006C2D5 File Offset: 0x0006A4D5
		protected PropertyDescriptor(MemberDescriptor descr)
			: base(descr)
		{
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x0006C2DE File Offset: 0x0006A4DE
		protected PropertyDescriptor(MemberDescriptor descr, Attribute[] attrs)
			: base(descr, attrs)
		{
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x0600204F RID: 8271
		public abstract Type ComponentType { get; }

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x0006FD18 File Offset: 0x0006DF18
		public virtual TypeConverter Converter
		{
			get
			{
				AttributeCollection attributes = this.Attributes;
				if (this._converter == null)
				{
					TypeConverterAttribute typeConverterAttribute = (TypeConverterAttribute)attributes[typeof(TypeConverterAttribute)];
					if (typeConverterAttribute.ConverterTypeName != null && typeConverterAttribute.ConverterTypeName.Length > 0)
					{
						Type typeFromName = this.GetTypeFromName(typeConverterAttribute.ConverterTypeName);
						if (typeFromName != null && typeof(TypeConverter).IsAssignableFrom(typeFromName))
						{
							this._converter = (TypeConverter)this.CreateInstance(typeFromName);
						}
					}
					if (this._converter == null)
					{
						this._converter = TypeDescriptor.GetConverter(this.PropertyType);
					}
				}
				return this._converter;
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x0006FDB9 File Offset: 0x0006DFB9
		public virtual bool IsLocalizable
		{
			get
			{
				return LocalizableAttribute.Yes.Equals(this.Attributes[typeof(LocalizableAttribute)]);
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x06002052 RID: 8274
		public abstract bool IsReadOnly { get; }

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x0006FDDA File Offset: 0x0006DFDA
		public DesignerSerializationVisibility SerializationVisibility
		{
			get
			{
				return ((DesignerSerializationVisibilityAttribute)this.Attributes[typeof(DesignerSerializationVisibilityAttribute)]).Visibility;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06002054 RID: 8276
		public abstract Type PropertyType { get; }

		// Token: 0x06002055 RID: 8277 RVA: 0x0006FDFC File Offset: 0x0006DFFC
		public virtual void AddValueChanged(object component, EventHandler handler)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (this._valueChangedHandlers == null)
			{
				this._valueChangedHandlers = new Hashtable();
			}
			EventHandler eventHandler = (EventHandler)this._valueChangedHandlers[component];
			this._valueChangedHandlers[component] = Delegate.Combine(eventHandler, handler);
		}

		// Token: 0x06002056 RID: 8278
		public abstract bool CanResetValue(object component);

		// Token: 0x06002057 RID: 8279 RVA: 0x0006FE60 File Offset: 0x0006E060
		public override bool Equals(object obj)
		{
			try
			{
				if (obj == this)
				{
					return true;
				}
				if (obj == null)
				{
					return false;
				}
				PropertyDescriptor propertyDescriptor = obj as PropertyDescriptor;
				if (propertyDescriptor != null && propertyDescriptor.NameHashCode == this.NameHashCode && propertyDescriptor.PropertyType == this.PropertyType && propertyDescriptor.Name.Equals(this.Name))
				{
					return true;
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x0006FED8 File Offset: 0x0006E0D8
		protected object CreateInstance(Type type)
		{
			Type[] array = new Type[] { typeof(Type) };
			if (type.GetConstructor(array) != null)
			{
				return TypeDescriptor.CreateInstance(null, type, array, new object[] { this.PropertyType });
			}
			return TypeDescriptor.CreateInstance(null, type, null, null);
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x0006FF29 File Offset: 0x0006E129
		protected override void FillAttributes(IList attributeList)
		{
			this._converter = null;
			this._editors = null;
			this._editorTypes = null;
			this._editorCount = 0;
			base.FillAttributes(attributeList);
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x0006FF4E File Offset: 0x0006E14E
		public PropertyDescriptorCollection GetChildProperties()
		{
			return this.GetChildProperties(null, null);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x0006FF58 File Offset: 0x0006E158
		public PropertyDescriptorCollection GetChildProperties(Attribute[] filter)
		{
			return this.GetChildProperties(null, filter);
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x0006FF62 File Offset: 0x0006E162
		public PropertyDescriptorCollection GetChildProperties(object instance)
		{
			return this.GetChildProperties(instance, null);
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x0006FF6C File Offset: 0x0006E16C
		public virtual PropertyDescriptorCollection GetChildProperties(object instance, Attribute[] filter)
		{
			if (instance == null)
			{
				return TypeDescriptor.GetProperties(this.PropertyType, filter);
			}
			return TypeDescriptor.GetProperties(instance, filter);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x0006FF88 File Offset: 0x0006E188
		public virtual object GetEditor(Type editorBaseType)
		{
			object obj = null;
			AttributeCollection attributes = this.Attributes;
			if (this._editorTypes != null)
			{
				for (int i = 0; i < this._editorCount; i++)
				{
					if (this._editorTypes[i] == editorBaseType)
					{
						return this._editors[i];
					}
				}
			}
			if (obj == null)
			{
				for (int j = 0; j < attributes.Count; j++)
				{
					EditorAttribute editorAttribute = attributes[j] as EditorAttribute;
					if (editorAttribute != null)
					{
						Type typeFromName = this.GetTypeFromName(editorAttribute.EditorBaseTypeName);
						if (editorBaseType == typeFromName)
						{
							Type typeFromName2 = this.GetTypeFromName(editorAttribute.EditorTypeName);
							if (typeFromName2 != null)
							{
								obj = this.CreateInstance(typeFromName2);
								break;
							}
						}
					}
				}
				if (obj == null)
				{
					obj = TypeDescriptor.GetEditor(this.PropertyType, editorBaseType);
				}
				if (this._editorTypes == null)
				{
					this._editorTypes = new Type[5];
					this._editors = new object[5];
				}
				if (this._editorCount >= this._editorTypes.Length)
				{
					Type[] array = new Type[this._editorTypes.Length * 2];
					object[] array2 = new object[this._editors.Length * 2];
					Array.Copy(this._editorTypes, array, this._editorTypes.Length);
					Array.Copy(this._editors, array2, this._editors.Length);
					this._editorTypes = array;
					this._editors = array2;
				}
				this._editorTypes[this._editorCount] = editorBaseType;
				object[] editors = this._editors;
				int editorCount = this._editorCount;
				this._editorCount = editorCount + 1;
				editors[editorCount] = obj;
			}
			return obj;
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000700FD File Offset: 0x0006E2FD
		public override int GetHashCode()
		{
			return this.NameHashCode ^ this.PropertyType.GetHashCode();
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x00070114 File Offset: 0x0006E314
		protected override object GetInvocationTarget(Type type, object instance)
		{
			object obj = base.GetInvocationTarget(type, instance);
			ICustomTypeDescriptor customTypeDescriptor = obj as ICustomTypeDescriptor;
			if (customTypeDescriptor != null)
			{
				obj = customTypeDescriptor.GetPropertyOwner(this);
			}
			return obj;
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x00070140 File Offset: 0x0006E340
		protected Type GetTypeFromName(string typeName)
		{
			if (typeName == null || typeName.Length == 0)
			{
				return null;
			}
			Type type = Type.GetType(typeName);
			Type type2 = null;
			if (this.ComponentType != null && (type == null || this.ComponentType.Assembly.FullName.Equals(type.Assembly.FullName)))
			{
				int num = typeName.IndexOf(',');
				if (num != -1)
				{
					typeName = typeName.Substring(0, num);
				}
				type2 = this.ComponentType.Assembly.GetType(typeName);
			}
			return type2 ?? type;
		}

		// Token: 0x06002062 RID: 8290
		public abstract object GetValue(object component);

		// Token: 0x06002063 RID: 8291 RVA: 0x000701CB File Offset: 0x0006E3CB
		protected virtual void OnValueChanged(object component, EventArgs e)
		{
			if (component != null)
			{
				Hashtable valueChangedHandlers = this._valueChangedHandlers;
				EventHandler eventHandler = (EventHandler)((valueChangedHandlers != null) ? valueChangedHandlers[component] : null);
				if (eventHandler == null)
				{
					return;
				}
				eventHandler(component, e);
			}
		}

		// Token: 0x06002064 RID: 8292 RVA: 0x000701F4 File Offset: 0x0006E3F4
		public virtual void RemoveValueChanged(object component, EventHandler handler)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			if (this._valueChangedHandlers != null)
			{
				EventHandler eventHandler = (EventHandler)this._valueChangedHandlers[component];
				eventHandler = (EventHandler)Delegate.Remove(eventHandler, handler);
				if (eventHandler != null)
				{
					this._valueChangedHandlers[component] = eventHandler;
					return;
				}
				this._valueChangedHandlers.Remove(component);
			}
		}

		// Token: 0x06002065 RID: 8293 RVA: 0x00070261 File Offset: 0x0006E461
		protected internal EventHandler GetValueChangedHandler(object component)
		{
			if (component != null && this._valueChangedHandlers != null)
			{
				return (EventHandler)this._valueChangedHandlers[component];
			}
			return null;
		}

		// Token: 0x06002066 RID: 8294
		public abstract void ResetValue(object component);

		// Token: 0x06002067 RID: 8295
		public abstract void SetValue(object component, object value);

		// Token: 0x06002068 RID: 8296
		public abstract bool ShouldSerializeValue(object component);

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x00003062 File Offset: 0x00001262
		public virtual bool SupportsChangeEvents
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04000FBF RID: 4031
		private TypeConverter _converter;

		// Token: 0x04000FC0 RID: 4032
		private Hashtable _valueChangedHandlers;

		// Token: 0x04000FC1 RID: 4033
		private object[] _editors;

		// Token: 0x04000FC2 RID: 4034
		private Type[] _editorTypes;

		// Token: 0x04000FC3 RID: 4035
		private int _editorCount;
	}
}
