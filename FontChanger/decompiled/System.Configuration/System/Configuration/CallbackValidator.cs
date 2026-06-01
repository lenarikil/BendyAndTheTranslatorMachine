using System;

namespace System.Configuration
{
	// Token: 0x0200000C RID: 12
	public sealed class CallbackValidator : ConfigurationValidatorBase
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000022C6 File Offset: 0x000004C6
		public CallbackValidator(Type type, ValidatorCallback callback)
		{
			this.type = type;
			this.callback = callback;
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000022DC File Offset: 0x000004DC
		public override bool CanValidate(Type type)
		{
			return type == this.type;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x000022EA File Offset: 0x000004EA
		public override void Validate(object value)
		{
			this.callback(value);
		}

		// Token: 0x0400002F RID: 47
		private Type type;

		// Token: 0x04000030 RID: 48
		private ValidatorCallback callback;
	}
}
