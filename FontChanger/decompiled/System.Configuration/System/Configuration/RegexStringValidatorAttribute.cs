using System;

namespace System.Configuration
{
	// Token: 0x02000064 RID: 100
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class RegexStringValidatorAttribute : ConfigurationValidatorAttribute
	{
		// Token: 0x0600033B RID: 827 RVA: 0x00008F68 File Offset: 0x00007168
		public RegexStringValidatorAttribute(string regex)
		{
			this.regex = regex;
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600033C RID: 828 RVA: 0x00008F77 File Offset: 0x00007177
		public string Regex
		{
			get
			{
				return this.regex;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600033D RID: 829 RVA: 0x00008F7F File Offset: 0x0000717F
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this.instance == null)
				{
					this.instance = new RegexStringValidator(this.regex);
				}
				return this.instance;
			}
		}

		// Token: 0x0400012D RID: 301
		private string regex;

		// Token: 0x0400012E RID: 302
		private ConfigurationValidatorBase instance;
	}
}
