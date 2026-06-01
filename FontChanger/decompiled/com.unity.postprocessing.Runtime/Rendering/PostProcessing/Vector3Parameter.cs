using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000073 RID: 115
	[Serializable]
	public sealed class Vector3Parameter : ParameterOverride<Vector3>
	{
		// Token: 0x060001DA RID: 474 RVA: 0x0000E87C File Offset: 0x0000CA7C
		public override void Interp(Vector3 from, Vector3 to, float t)
		{
			this.value.x = from.x + (to.x - from.x) * t;
			this.value.y = from.y + (to.y - from.y) * t;
			this.value.z = from.z + (to.z - from.z) * t;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		public static implicit operator Vector2(Vector3Parameter prop)
		{
			return prop.value;
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000E8F9 File Offset: 0x0000CAF9
		public static implicit operator Vector4(Vector3Parameter prop)
		{
			return prop.value;
		}
	}
}
