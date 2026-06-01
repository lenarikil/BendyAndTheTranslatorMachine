using System;

namespace System.Configuration
{
	// Token: 0x020001CC RID: 460
	public class SettingsProperty
	{
		// Token: 0x06000BF9 RID: 3065 RVA: 0x00031E70 File Offset: 0x00030070
		public SettingsProperty(SettingsProperty propertyToCopy)
			: this(propertyToCopy.Name, propertyToCopy.PropertyType, propertyToCopy.Provider, propertyToCopy.IsReadOnly, propertyToCopy.DefaultValue, propertyToCopy.SerializeAs, new SettingsAttributeDictionary(propertyToCopy.Attributes), propertyToCopy.ThrowOnErrorDeserializing, propertyToCopy.ThrowOnErrorSerializing)
		{
		}

		// Token: 0x06000BFA RID: 3066 RVA: 0x00031EC0 File Offset: 0x000300C0
		public SettingsProperty(string name)
			: this(name, null, null, false, null, SettingsSerializeAs.String, new SettingsAttributeDictionary(), false, false)
		{
		}

		// Token: 0x06000BFB RID: 3067 RVA: 0x00031EE0 File Offset: 0x000300E0
		public SettingsProperty(string name, Type propertyType, SettingsProvider provider, bool isReadOnly, object defaultValue, SettingsSerializeAs serializeAs, SettingsAttributeDictionary attributes, bool throwOnErrorDeserializing, bool throwOnErrorSerializing)
		{
			this.name = name;
			this.propertyType = propertyType;
			this.provider = provider;
			this.isReadOnly = isReadOnly;
			this.defaultValue = defaultValue;
			this.serializeAs = serializeAs;
			this.attributes = attributes;
			this.throwOnErrorDeserializing = throwOnErrorDeserializing;
			this.throwOnErrorSerializing = throwOnErrorSerializing;
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00031F38 File Offset: 0x00030138
		public virtual SettingsAttributeDictionary Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00031F40 File Offset: 0x00030140
		// (set) Token: 0x06000BFE RID: 3070 RVA: 0x00031F48 File Offset: 0x00030148
		public virtual object DefaultValue
		{
			get
			{
				return this.defaultValue;
			}
			set
			{
				this.defaultValue = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00031F51 File Offset: 0x00030151
		// (set) Token: 0x06000C00 RID: 3072 RVA: 0x00031F59 File Offset: 0x00030159
		public virtual bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
			set
			{
				this.isReadOnly = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00031F62 File Offset: 0x00030162
		// (set) Token: 0x06000C02 RID: 3074 RVA: 0x00031F6A File Offset: 0x0003016A
		public virtual string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00031F73 File Offset: 0x00030173
		// (set) Token: 0x06000C04 RID: 3076 RVA: 0x00031F7B File Offset: 0x0003017B
		public virtual Type PropertyType
		{
			get
			{
				return this.propertyType;
			}
			set
			{
				this.propertyType = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00031F84 File Offset: 0x00030184
		// (set) Token: 0x06000C06 RID: 3078 RVA: 0x00031F8C File Offset: 0x0003018C
		public virtual SettingsProvider Provider
		{
			get
			{
				return this.provider;
			}
			set
			{
				this.provider = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00031F95 File Offset: 0x00030195
		// (set) Token: 0x06000C08 RID: 3080 RVA: 0x00031F9D File Offset: 0x0003019D
		public virtual SettingsSerializeAs SerializeAs
		{
			get
			{
				return this.serializeAs;
			}
			set
			{
				this.serializeAs = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000C09 RID: 3081 RVA: 0x00031FA6 File Offset: 0x000301A6
		// (set) Token: 0x06000C0A RID: 3082 RVA: 0x00031FAE File Offset: 0x000301AE
		public bool ThrowOnErrorDeserializing
		{
			get
			{
				return this.throwOnErrorDeserializing;
			}
			set
			{
				this.throwOnErrorDeserializing = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000C0B RID: 3083 RVA: 0x00031FB7 File Offset: 0x000301B7
		// (set) Token: 0x06000C0C RID: 3084 RVA: 0x00031FBF File Offset: 0x000301BF
		public bool ThrowOnErrorSerializing
		{
			get
			{
				return this.throwOnErrorSerializing;
			}
			set
			{
				this.throwOnErrorSerializing = value;
			}
		}

		// Token: 0x0400079D RID: 1949
		private string name;

		// Token: 0x0400079E RID: 1950
		private Type propertyType;

		// Token: 0x0400079F RID: 1951
		private SettingsProvider provider;

		// Token: 0x040007A0 RID: 1952
		private bool isReadOnly;

		// Token: 0x040007A1 RID: 1953
		private object defaultValue;

		// Token: 0x040007A2 RID: 1954
		private SettingsSerializeAs serializeAs;

		// Token: 0x040007A3 RID: 1955
		private SettingsAttributeDictionary attributes;

		// Token: 0x040007A4 RID: 1956
		private bool throwOnErrorDeserializing;

		// Token: 0x040007A5 RID: 1957
		private bool throwOnErrorSerializing;
	}
}
