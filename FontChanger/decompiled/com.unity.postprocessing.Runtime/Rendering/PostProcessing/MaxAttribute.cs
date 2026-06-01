using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000033 RID: 51
	[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
	public sealed class MaxAttribute : Attribute
	{
		// Token: 0x0600010B RID: 267 RVA: 0x00007812 File Offset: 0x00005A12
		public MaxAttribute(float max)
		{
			this.max = max;
		}

		// Token: 0x04000084 RID: 132
		public readonly float max;
	}
}
