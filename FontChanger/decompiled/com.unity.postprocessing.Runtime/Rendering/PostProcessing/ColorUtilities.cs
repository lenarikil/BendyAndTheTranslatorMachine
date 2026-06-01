using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000088 RID: 136
	public static class ColorUtilities
	{
		// Token: 0x0600029D RID: 669 RVA: 0x000123FF File Offset: 0x000105FF
		public static float StandardIlluminantY(float x)
		{
			return 2.87f * x - 3f * x * x - 0.27509508f;
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00012418 File Offset: 0x00010618
		public static Vector3 CIExyToLMS(float x, float y)
		{
			float num = 1f;
			float num2 = num * x / y;
			float num3 = num * (1f - x - y) / y;
			float num4 = 0.7328f * num2 + 0.4296f * num - 0.1624f * num3;
			float num5 = -0.7036f * num2 + 1.6975f * num + 0.0061f * num3;
			float num6 = 0.003f * num2 + 0.0136f * num + 0.9834f * num3;
			return new Vector3(num4, num5, num6);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00012490 File Offset: 0x00010690
		public static Vector3 ComputeColorBalance(float temperature, float tint)
		{
			float num = temperature / 60f;
			float num2 = tint / 60f;
			float num3 = 0.31271f - num * ((num < 0f) ? 0.1f : 0.05f);
			float num4 = ColorUtilities.StandardIlluminantY(num3) + num2 * 0.05f;
			Vector3 vector = new Vector3(0.949237f, 1.03542f, 1.08728f);
			Vector3 vector2 = ColorUtilities.CIExyToLMS(num3, num4);
			return new Vector3(vector.x / vector2.x, vector.y / vector2.y, vector.z / vector2.z);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00012528 File Offset: 0x00010728
		public static Vector3 ColorToLift(Vector4 color)
		{
			Vector3 vector = new Vector3(color.x, color.y, color.z);
			float num = vector.x * 0.2126f + vector.y * 0.7152f + vector.z * 0.0722f;
			vector = new Vector3(vector.x - num, vector.y - num, vector.z - num);
			float w = color.w;
			return new Vector3(vector.x + w, vector.y + w, vector.z + w);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x000125B8 File Offset: 0x000107B8
		public static Vector3 ColorToInverseGamma(Vector4 color)
		{
			Vector3 vector = new Vector3(color.x, color.y, color.z);
			float num = vector.x * 0.2126f + vector.y * 0.7152f + vector.z * 0.0722f;
			vector = new Vector3(vector.x - num, vector.y - num, vector.z - num);
			float num2 = color.w + 1f;
			return new Vector3(1f / Mathf.Max(vector.x + num2, 0.001f), 1f / Mathf.Max(vector.y + num2, 0.001f), 1f / Mathf.Max(vector.z + num2, 0.001f));
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x00012680 File Offset: 0x00010880
		public static Vector3 ColorToGain(Vector4 color)
		{
			Vector3 vector = new Vector3(color.x, color.y, color.z);
			float num = vector.x * 0.2126f + vector.y * 0.7152f + vector.z * 0.0722f;
			vector = new Vector3(vector.x - num, vector.y - num, vector.z - num);
			float num2 = color.w + 1f;
			return new Vector3(vector.x + num2, vector.y + num2, vector.z + num2);
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00012716 File Offset: 0x00010916
		public static float LogCToLinear(float x)
		{
			if (x <= 0.1530537f)
			{
				return (x - 0.092819f) / 5.301883f;
			}
			return (Mathf.Pow(10f, (x - 0.386036f) / 0.244161f) - 0.047996f) / 5.555556f;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00012751 File Offset: 0x00010951
		public static float LinearToLogC(float x)
		{
			if (x <= 0.011361f)
			{
				return 5.301883f * x + 0.092819f;
			}
			return 0.244161f * Mathf.Log10(5.555556f * x + 0.047996f) + 0.386036f;
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00012788 File Offset: 0x00010988
		public static uint ToHex(Color c)
		{
			return ((uint)(c.a * 255f) << 24) | ((uint)(c.r * 255f) << 16) | ((uint)(c.g * 255f) << 8) | (uint)(c.b * 255f);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x000127D4 File Offset: 0x000109D4
		public static Color ToRGBA(uint hex)
		{
			return new Color(((hex >> 16) & 255U) / 255f, ((hex >> 8) & 255U) / 255f, (hex & 255U) / 255f, ((hex >> 24) & 255U) / 255f);
		}

		// Token: 0x04000204 RID: 516
		private const float logC_cut = 0.011361f;

		// Token: 0x04000205 RID: 517
		private const float logC_a = 5.555556f;

		// Token: 0x04000206 RID: 518
		private const float logC_b = 0.047996f;

		// Token: 0x04000207 RID: 519
		private const float logC_c = 0.244161f;

		// Token: 0x04000208 RID: 520
		private const float logC_d = 0.386036f;

		// Token: 0x04000209 RID: 521
		private const float logC_e = 5.301883f;

		// Token: 0x0400020A RID: 522
		private const float logC_f = 0.092819f;
	}
}
