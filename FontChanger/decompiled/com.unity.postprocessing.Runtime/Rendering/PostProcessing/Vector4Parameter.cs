using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public sealed class Vector4Parameter : ParameterOverride<Vector4>
	{
		// Token: 0x060001DE RID: 478 RVA: 0x0000E910 File Offset: 0x0000CB10
		public override void Interp(Vector4 from, Vector4 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
			this.value.w = from.w + (to.w - from.w) * t;
		}

		// Token: 0x060001DF RID: 479 RVA: 0x0000E9A1 File Offset: 0x0000CBA1
		public static implicit operator Vector2(Vector4Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000E9AE File Offset: 0x0000CBAE
		public static implicit operator Vector3(Vector4Parameter prop)
		{
			return prop.value;
		}
	}
}
