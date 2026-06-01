using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public sealed class IntParameter : ParameterOverride<int>
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x0000E73B File Offset: 0x0000C93B
		public override void Interp(int from, int to, float t)
		{
			this.value = (int)((float)from + (float)(to - from) * t);
		}
	}
}
