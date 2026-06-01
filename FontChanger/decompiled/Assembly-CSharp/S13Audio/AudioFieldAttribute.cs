using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000235 RID: 565
	public class AudioFieldAttribute : PropertyAttribute
	{
		// Token: 0x060017EB RID: 6123 RVA: 0x0007E28A File Offset: 0x0007C48A
		public AudioFieldAttribute(string label, float minValue, float maxValue)
		{
			this.label = label;
			this.minFloatValue = minValue;
			this.maxFloatValue = maxValue;
			this.propertyType = PropertyType.Float;
		}

		// Token: 0x060017EC RID: 6124 RVA: 0x0007E2AE File Offset: 0x0007C4AE
		public AudioFieldAttribute(string label, int minValue, int maxValue)
		{
			this.label = label;
			this.minIntValue = minValue;
			this.maxIntValue = maxValue;
			this.propertyType = PropertyType.Int;
		}

		// Token: 0x0400159D RID: 5533
		public readonly string label;

		// Token: 0x0400159E RID: 5534
		public readonly float minFloatValue;

		// Token: 0x0400159F RID: 5535
		public readonly float maxFloatValue;

		// Token: 0x040015A0 RID: 5536
		public readonly int minIntValue;

		// Token: 0x040015A1 RID: 5537
		public readonly int maxIntValue;

		// Token: 0x040015A2 RID: 5538
		public readonly PropertyType propertyType;
	}
}
