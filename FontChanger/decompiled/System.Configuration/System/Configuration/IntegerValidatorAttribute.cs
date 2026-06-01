using System;

namespace System.Configuration
{
	// Token: 0x02000048 RID: 72
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class IntegerValidatorAttribute : ConfigurationValidatorAttribute
	{
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000259 RID: 601 RVA: 0x00007C6F File Offset: 0x00005E6F
		// (set) Token: 0x0600025A RID: 602 RVA: 0x00007C77 File Offset: 0x00005E77
		public bool ExcludeRange
		{
			get
			{
				return this.excludeRange;
			}
			set
			{
				this.excludeRange = value;
				this.instance = null;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600025B RID: 603 RVA: 0x00007C87 File Offset: 0x00005E87
		// (set) Token: 0x0600025C RID: 604 RVA: 0x00007C8F File Offset: 0x00005E8F
		public int MaxValue
		{
			get
			{
				return this.maxValue;
			}
			set
			{
				this.maxValue = value;
				this.instance = null;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600025D RID: 605 RVA: 0x00007C9F File Offset: 0x00005E9F
		// (set) Token: 0x0600025E RID: 606 RVA: 0x00007CA7 File Offset: 0x00005EA7
		public int MinValue
		{
			get
			{
				return this.minValue;
			}
			set
			{
				this.minValue = value;
				this.instance = null;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600025F RID: 607 RVA: 0x00007CB7 File Offset: 0x00005EB7
		public override ConfigurationValidatorBase ValidatorInstance
		{
			get
			{
				if (this.instance == null)
				{
					this.instance = new IntegerValidator(this.minValue, this.maxValue, this.excludeRange);
				}
				return this.instance;
			}
		}

		// Token: 0x040000F1 RID: 241
		private bool excludeRange;

		// Token: 0x040000F2 RID: 242
		private int maxValue;

		// Token: 0x040000F3 RID: 243
		private int minValue;

		// Token: 0x040000F4 RID: 244
		private ConfigurationValidatorBase instance;
	}
}
