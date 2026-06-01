using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000071 RID: 113
	[Serializable]
	public sealed class ColorParameter : ParameterOverride<Color>
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x0000E760 File Offset: 0x0000C960
		public override void Interp(Color from, Color to, float t)
		{
			this.value.r = from.r + (to.r - from.r) * t;
			this.value.g = from.g + (to.g - from.g) * t;
			this.value.b = from.b + (to.b - from.b) * t;
			this.value.a = from.a + (to.a - from.a) * t;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000E7F1 File Offset: 0x0000C9F1
		public static implicit operator Vector4(ColorParameter prop)
		{
			return prop.value;
		}
	}
}
