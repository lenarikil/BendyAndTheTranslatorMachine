using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000234 RID: 564
	public class AudioSliderAttribute : PropertyAttribute
	{
		// Token: 0x060017E9 RID: 6121 RVA: 0x0007E242 File Offset: 0x0007C442
		public AudioSliderAttribute(string label, float minValue, float maxValue)
		{
			this.label = label;
			this.minFloatValue = minValue;
			this.maxFloatValue = maxValue;
			this.propertyType = PropertyType.Float;
		}

		// Token: 0x060017EA RID: 6122 RVA: 0x0007E266 File Offset: 0x0007C466
		public AudioSliderAttribute(string label, int minValue, int maxValue)
		{
			this.label = label;
			this.minIntValue = minValue;
			this.maxIntValue = maxValue;
			this.propertyType = PropertyType.Int;
		}

		// Token: 0x04001597 RID: 5527
		public readonly string label;

		// Token: 0x04001598 RID: 5528
		public readonly float minFloatValue;

		// Token: 0x04001599 RID: 5529
		public readonly float maxFloatValue;

		// Token: 0x0400159A RID: 5530
		public readonly int minIntValue;

		// Token: 0x0400159B RID: 5531
		public readonly int maxIntValue;

		// Token: 0x0400159C RID: 5532
		public readonly PropertyType propertyType;
	}
}
