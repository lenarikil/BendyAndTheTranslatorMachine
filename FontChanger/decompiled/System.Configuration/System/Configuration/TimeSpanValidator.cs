using System;

namespace System.Configuration
{
	// Token: 0x02000072 RID: 114
	public class TimeSpanValidator : ConfigurationValidatorBase
	{
		// Token: 0x060003CB RID: 971 RVA: 0x0000ABE5 File Offset: 0x00008DE5
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue)
			: this(minValue, maxValue, false, 0L)
		{
		}

		// Token: 0x060003CC RID: 972 RVA: 0x0000ABF2 File Offset: 0x00008DF2
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue, bool rangeIsExclusive)
			: this(minValue, maxValue, rangeIsExclusive, 0L)
		{
		}

		// Token: 0x060003CD RID: 973 RVA: 0x0000ABFF File Offset: 0x00008DFF
		public TimeSpanValidator(TimeSpan minValue, TimeSpan maxValue, bool rangeIsExclusive, long resolutionInSeconds)
		{
			this.minValue = minValue;
			this.maxValue = maxValue;
			this.rangeIsExclusive = rangeIsExclusive;
			this.resolutionInSeconds = resolutionInSeconds;
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000087A7 File Offset: 0x000069A7
		public override bool CanValidate(Type type)
		{
			return type == typeof(TimeSpan);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x0000AC24 File Offset: 0x00008E24
		public override void Validate(object value)
		{
			TimeSpan timeSpan = (TimeSpan)value;
			if (!this.rangeIsExclusive)
			{
				if (timeSpan < this.minValue || timeSpan > this.maxValue)
				{
					throw new ArgumentException("The value must be in the range " + this.minValue.ToString() + " - " + this.maxValue.ToString());
				}
			}
			else if (timeSpan >= this.minValue && timeSpan <= this.maxValue)
			{
				throw new ArgumentException("The value must not be in the range " + this.minValue.ToString() + " - " + this.maxValue.ToString());
			}
			if (this.resolutionInSeconds != 0L && timeSpan.Ticks % (10000000L * this.resolutionInSeconds) != 0L)
			{
				throw new ArgumentException("The value must have a resolution of " + TimeSpan.FromTicks(10000000L * this.resolutionInSeconds).ToString());
			}
		}

		// Token: 0x04000156 RID: 342
		private bool rangeIsExclusive;

		// Token: 0x04000157 RID: 343
		private TimeSpan minValue;

		// Token: 0x04000158 RID: 344
		private TimeSpan maxValue;

		// Token: 0x04000159 RID: 345
		private long resolutionInSeconds;
	}
}
