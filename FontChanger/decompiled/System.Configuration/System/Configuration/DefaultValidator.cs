using System;

namespace System.Configuration
{
	// Token: 0x0200003D RID: 61
	public sealed class DefaultValidator : ConfigurationValidatorBase
	{
		// Token: 0x06000220 RID: 544 RVA: 0x00004919 File Offset: 0x00002B19
		public override bool CanValidate(Type type)
		{
			return true;
		}

		// Token: 0x06000221 RID: 545 RVA: 0x000023B9 File Offset: 0x000005B9
		public override void Validate(object value)
		{
		}
	}
}
