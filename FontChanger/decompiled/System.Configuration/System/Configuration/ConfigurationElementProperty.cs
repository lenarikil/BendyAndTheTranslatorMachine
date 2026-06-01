using System;

namespace System.Configuration
{
	// Token: 0x0200001F RID: 31
	public sealed class ConfigurationElementProperty
	{
		// Token: 0x0600010E RID: 270 RVA: 0x00005518 File Offset: 0x00003718
		public ConfigurationElementProperty(ConfigurationValidatorBase validator)
		{
			this.validator = validator;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00005527 File Offset: 0x00003727
		public ConfigurationValidatorBase Validator
		{
			get
			{
				return this.validator;
			}
		}

		// Token: 0x04000085 RID: 133
		private ConfigurationValidatorBase validator;
	}
}
