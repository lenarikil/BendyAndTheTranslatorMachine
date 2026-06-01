using System;
using System.Text.RegularExpressions;

namespace System.Configuration
{
	// Token: 0x02000063 RID: 99
	public class RegexStringValidator : ConfigurationValidatorBase
	{
		// Token: 0x06000338 RID: 824 RVA: 0x00008F21 File Offset: 0x00007121
		public RegexStringValidator(string regex)
		{
			this.regex = regex;
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00008F30 File Offset: 0x00007130
		public override bool CanValidate(Type type)
		{
			return type == typeof(string);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x00008F42 File Offset: 0x00007142
		public override void Validate(object value)
		{
			if (!Regex.IsMatch((string)value, this.regex))
			{
				throw new ArgumentException("The string must match the regexp `{0}'", this.regex);
			}
		}

		// Token: 0x0400012C RID: 300
		private string regex;
	}
}
