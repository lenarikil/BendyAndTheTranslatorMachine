using System;

namespace System.Diagnostics
{
	// Token: 0x02000269 RID: 617
	public class InstanceData
	{
		// Token: 0x0600136C RID: 4972 RVA: 0x000517CC File Offset: 0x0004F9CC
		public InstanceData(string instanceName, CounterSample sample)
		{
			this.instanceName = instanceName;
			this.sample = sample;
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600136D RID: 4973 RVA: 0x000517E2 File Offset: 0x0004F9E2
		public string InstanceName
		{
			get
			{
				return this.instanceName;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600136E RID: 4974 RVA: 0x000517EA File Offset: 0x0004F9EA
		public long RawValue
		{
			get
			{
				return this.sample.RawValue;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600136F RID: 4975 RVA: 0x000517F7 File Offset: 0x0004F9F7
		public CounterSample Sample
		{
			get
			{
				return this.sample;
			}
		}

		// Token: 0x04000B00 RID: 2816
		private string instanceName;

		// Token: 0x04000B01 RID: 2817
		private CounterSample sample;
	}
}
