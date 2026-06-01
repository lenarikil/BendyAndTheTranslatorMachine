using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x02000004 RID: 4
	public sealed class MinAttribute : PropertyAttribute
	{
		// Token: 0x06000004 RID: 4 RVA: 0x000020D2 File Offset: 0x000002D2
		public MinAttribute(float min)
		{
			this.min = min;
		}

		// Token: 0x04000003 RID: 3
		public readonly float min;
	}
}
