using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200006E RID: 110
	[Serializable]
	public sealed class FloatParameter : ParameterOverride<float>
	{
		// Token: 0x060001CE RID: 462 RVA: 0x0000E724 File Offset: 0x0000C924
		public override void Interp(float from, float to, float t)
		{
			this.value = from + (to - from) * t;
		}
	}
}
