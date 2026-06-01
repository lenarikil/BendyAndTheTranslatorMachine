using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000034 RID: 52
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class MinMaxAttribute : Attribute
	{
		// Token: 0x0600010C RID: 268 RVA: 0x00007821 File Offset: 0x00005A21
		public MinMaxAttribute(float min, float max)
		{
			this.min = min;
			this.max = max;
		}

		// Token: 0x04000085 RID: 133
		public readonly float min;

		// Token: 0x04000086 RID: 134
		public readonly float max;
	}
}
