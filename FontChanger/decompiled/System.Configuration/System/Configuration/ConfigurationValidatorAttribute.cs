using System;

namespace System.Configuration
{
	// Token: 0x02000036 RID: 54
	[AttributeUsage(AttributeTargets.Property)]
	public class ConfigurationValidatorAttribute : Attribute
	{
		// Token: 0x060001EC RID: 492 RVA: 0x000020A8 File Offset: 0x000002A8
		protected ConfigurationValidatorAttribute()
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00007378 File Offset: 0x00005578
		public ConfigurationValidatorAttribute(Type validator)
		{
			this.validatorType = validator;
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060001EE RID: 494 RVA: 0x00007387 File Offset: 0x00005587
		public virtual ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this.instance == null)
				{
					this.instance = (ConfigurationValidatorBase)Activator.CreateInstance(this.validatorType);
				}
				return this.instance;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060001EF RID: 495 RVA: 0x000073AD File Offset: 0x000055AD
		public Type ValidatorType
		{
			get
			{
				return this.validatorType;
			}
		}

		// Token: 0x040000D5 RID: 213
		private Type validatorType;

		// Token: 0x040000D6 RID: 214
		private ConfigurationValidatorBase instance;
	}
}
