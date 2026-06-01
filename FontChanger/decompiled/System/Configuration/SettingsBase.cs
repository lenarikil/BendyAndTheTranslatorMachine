using System;
using System.ComponentModel;

namespace System.Configuration
{
	// Token: 0x020001C3 RID: 451
	public abstract class SettingsBase
	{
		// Token: 0x06000BDB RID: 3035 RVA: 0x00031A5D File Offset: 0x0002FC5D
		public void Initialize(SettingsContext context, SettingsPropertyCollection properties, SettingsProviderCollection providers)
		{
			this.context = context;
			this.properties = properties;
			this.providers = providers;
		}

		// Token: 0x06000BDC RID: 3036 RVA: 0x00031A74 File Offset: 0x0002FC74
		public virtual void Save()
		{
			if (this.sync)
			{
				lock (this)
				{
					this.SaveCore();
					return;
				}
			}
			this.SaveCore();
		}

		// Token: 0x06000BDD RID: 3037 RVA: 0x00031AC0 File Offset: 0x0002FCC0
		private void SaveCore()
		{
			foreach (object obj in this.Providers)
			{
				SettingsProvider settingsProvider = (SettingsProvider)obj;
				SettingsPropertyValueCollection settingsPropertyValueCollection = new SettingsPropertyValueCollection();
				foreach (object obj2 in this.PropertyValues)
				{
					SettingsPropertyValue settingsPropertyValue = (SettingsPropertyValue)obj2;
					if (settingsPropertyValue.Property.Provider == settingsProvider)
					{
						settingsPropertyValueCollection.Add(settingsPropertyValue);
					}
				}
				if (settingsPropertyValueCollection.Count > 0)
				{
					settingsProvider.SetPropertyValues(this.Context, settingsPropertyValueCollection);
				}
			}
		}

		// Token: 0x06000BDE RID: 3038 RVA: 0x00031B90 File Offset: 0x0002FD90
		public static SettingsBase Synchronized(SettingsBase settingsBase)
		{
			settingsBase.sync = true;
			return settingsBase;
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00031B9A File Offset: 0x0002FD9A
		public virtual SettingsContext Context
		{
			get
			{
				return this.context;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x00031BA2 File Offset: 0x0002FDA2
		[Browsable(false)]
		public bool IsSynchronized
		{
			get
			{
				return this.sync;
			}
		}

		// Token: 0x170001FB RID: 507
		public virtual object this[string propertyName]
		{
			get
			{
				if (this.sync)
				{
					lock (this)
					{
						return this.GetPropertyValue(propertyName);
					}
				}
				return this.GetPropertyValue(propertyName);
			}
			set
			{
				if (this.sync)
				{
					lock (this)
					{
						this.SetPropertyValue(propertyName, value);
						return;
					}
				}
				this.SetPropertyValue(propertyName, value);
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00031C4C File Offset: 0x0002FE4C
		public virtual SettingsPropertyCollection Properties
		{
			get
			{
				return this.properties;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00031C54 File Offset: 0x0002FE54
		public virtual SettingsPropertyValueCollection PropertyValues
		{
			get
			{
				if (this.sync)
				{
					lock (this)
					{
						return this.values;
					}
				}
				return this.values;
			}
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00031CA0 File Offset: 0x0002FEA0
		public virtual SettingsProviderCollection Providers
		{
			get
			{
				return this.providers;
			}
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x00031CA8 File Offset: 0x0002FEA8
		private object GetPropertyValue(string propertyName)
		{
			SettingsProperty settingsProperty;
			if (this.Properties == null || (settingsProperty = this.Properties[propertyName]) == null)
			{
				throw new SettingsPropertyNotFoundException(string.Format("The settings property '{0}' was not found", propertyName));
			}
			if (this.values[propertyName] == null)
			{
				foreach (object obj in settingsProperty.Provider.GetPropertyValues(this.Context, this.Properties))
				{
					SettingsPropertyValue settingsPropertyValue = (SettingsPropertyValue)obj;
					this.values.Add(settingsPropertyValue);
				}
			}
			return this.PropertyValues[propertyName].PropertyValue;
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x00031D64 File Offset: 0x0002FF64
		private void SetPropertyValue(string propertyName, object value)
		{
			SettingsProperty settingsProperty;
			if (this.Properties == null || (settingsProperty = this.Properties[propertyName]) == null)
			{
				throw new SettingsPropertyNotFoundException(string.Format("The settings property '{0}' was not found", propertyName));
			}
			if (settingsProperty.IsReadOnly)
			{
				throw new SettingsPropertyIsReadOnlyException(string.Format("The settings property '{0}' is read only", propertyName));
			}
			if (settingsProperty.PropertyType != value.GetType())
			{
				throw new SettingsPropertyWrongTypeException(string.Format("The value supplied is of a type incompatible with the settings property '{0}'", propertyName));
			}
			this.PropertyValues[propertyName].PropertyValue = value;
		}

		// Token: 0x04000790 RID: 1936
		private bool sync;

		// Token: 0x04000791 RID: 1937
		private SettingsContext context;

		// Token: 0x04000792 RID: 1938
		private SettingsPropertyCollection properties;

		// Token: 0x04000793 RID: 1939
		private SettingsProviderCollection providers;

		// Token: 0x04000794 RID: 1940
		private SettingsPropertyValueCollection values = new SettingsPropertyValueCollection();
	}
}
