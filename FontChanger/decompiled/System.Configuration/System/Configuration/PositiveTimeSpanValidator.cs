using System;

namespace System.Configuration
{
	// Token: 0x02000056 RID: 86
	public class PositiveTimeSpanValidator : ConfigurationValidatorBase
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x000087A7 File Offset: 0x000069A7
		public override bool CanValidate(Type type)
		{
			return type == typeof(TimeSpan);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x000087B9 File Offset: 0x000069B9
		public override void Validate(object value)
		{
			if ((TimeSpan)value <= new TimeSpan(0L))
			{
				throw new ArgumentException("The time span value must be positive");
			}
		}
	}
}
