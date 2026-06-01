using System;

namespace System.Configuration
{
	// Token: 0x02000052 RID: 82
	public class LongValidator : ConfigurationValidatorBase
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x000084F9 File Offset: 0x000066F9
		public LongValidator(long minValue, long maxValue, bool rangeIsExclusive, long resolution)
		{
			this.minValue = minValue;
			this.maxValue = maxValue;
			this.rangeIsExclusive = rangeIsExclusive;
			this.resolution = resolution;
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000851E File Offset: 0x0000671E
		public LongValidator(long minValue, long maxValue, bool rangeIsExclusive)
			: this(minValue, maxValue, rangeIsExclusive, 0L)
		{
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000852B File Offset: 0x0000672B
		public LongValidator(long minValue, long maxValue)
			: this(minValue, maxValue, false, 0L)
		{
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00008538 File Offset: 0x00006738
		public override bool CanValidate(Type type)
		{
			return type == typeof(long);
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000854C File Offset: 0x0000674C
		public override void Validate(object value)
		{
			long num = (long)value;
			if (!this.rangeIsExclusive)
			{
				if (num < this.minValue || num > this.maxValue)
				{
					throw new ArgumentException("The value must be in the range " + this.minValue.ToString() + " - " + this.maxValue.ToString());
				}
			}
			else if (num >= this.minValue && num <= this.maxValue)
			{
				throw new ArgumentException("The value must not be in the range " + this.minValue.ToString() + " - " + this.maxValue.ToString());
			}
			if (this.resolution != 0L && num % this.resolution != 0L)
			{
				throw new ArgumentException("The value must have a resolution of " + this.resolution.ToString());
			}
		}

		// Token: 0x04000103 RID: 259
		private bool rangeIsExclusive;

		// Token: 0x04000104 RID: 260
		private long minValue;

		// Token: 0x04000105 RID: 261
		private long maxValue;

		// Token: 0x04000106 RID: 262
		private long resolution;
	}
}
