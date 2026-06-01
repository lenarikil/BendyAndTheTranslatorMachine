using System;

namespace System.Configuration
{
	// Token: 0x0200006B RID: 107
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class StringValidatorAttribute : ConfigurationValidatorAttribute
	{
		// Token: 0x17000115 RID: 277
		// (get) Token: 0x060003B1 RID: 945 RVA: 0x0000A8ED File Offset: 0x00008AED
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x0000A8F5 File Offset: 0x00008AF5
		public string InvalidCharacters
		{
			get
			{
				return this.invalidCharacters;
			}
			set
			{
				this.invalidCharacters = value;
				this.instance = null;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x0000A905 File Offset: 0x00008B05
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x0000A90D File Offset: 0x00008B0D
		public int MaxLength
		{
			get
			{
				return this.maxLength;
			}
			set
			{
				this.maxLength = value;
				this.instance = null;
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x0000A91D File Offset: 0x00008B1D
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x0000A925 File Offset: 0x00008B25
		public int MinLength
		{
			get
			{
				return this.minLength;
			}
			set
			{
				this.minLength = value;
				this.instance = null;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x0000A935 File Offset: 0x00008B35
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this.instance == null)
				{
					this.instance = new StringValidator(this.minLength, this.maxLength, this.invalidCharacters);
				}
				return this.instance;
			}
		}

		// Token: 0x0400014F RID: 335
		private string invalidCharacters;

		// Token: 0x04000150 RID: 336
		private int maxLength = int.MaxValue;

		// Token: 0x04000151 RID: 337
		private int minLength;

		// Token: 0x04000152 RID: 338
		private ConfigurationValidatorBase instance;
	}
}
