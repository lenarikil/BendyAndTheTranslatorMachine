using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000072 RID: 114
	[Serializable]
	public sealed class Vector2Parameter : ParameterOverride<Vector2>
	{
		// Token: 0x060001D6 RID: 470 RVA: 0x0000E808 File Offset: 0x0000CA08
		public override void Interp(Vector2 from, Vector2 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000E857 File Offset: 0x0000CA57
		public static implicit operator Vector3(Vector2Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000E864 File Offset: 0x0000CA64
		public static implicit operator Vector4(Vector2Parameter prop)
		{
			return prop.value;
		}
	}
}
