using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000089 RID: 137
	public class HableCurve
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x0001282A File Offset: 0x00010A2A
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00012832 File Offset: 0x00010A32
		public float whitePoint { get; private set; }

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x0001283B File Offset: 0x00010A3B
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00012843 File Offset: 0x00010A43
		public float inverseWhitePoint { get; private set; }

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002AB RID: 683 RVA: 0x0001284C File Offset: 0x00010A4C
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00012854 File Offset: 0x00010A54
		public float x0 { get; private set; }

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002AD RID: 685 RVA: 0x0001285D File Offset: 0x00010A5D
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00012865 File Offset: 0x00010A65
		public float x1 { get; private set; }

		// Token: 0x060002AF RID: 687 RVA: 0x00012870 File Offset: 0x00010A70
		public HableCurve()
		{
			for (int i = 0; i < 3; i++)
			{
				this.segments[i] = new HableCurve.Segment();
			}
			this.uniforms = new HableCurve.Uniforms(this);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x000128B4 File Offset: 0x00010AB4
		public float Eval(float x)
		{
			float num = x * this.inverseWhitePoint;
			int num2 = ((num < this.x0) ? 0 : ((num < this.x1) ? 1 : 2));
			return this.segments[num2].Eval(num);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000128F4 File Offset: 0x00010AF4
		public void Init(float toeStrength, float toeLength, float shoulderStrength, float shoulderLength, float shoulderAngle, float gamma)
		{
			HableCurve.DirectParams directParams = default(HableCurve.DirectParams);
			toeLength = Mathf.Pow(Mathf.Clamp01(toeLength), 2.2f);
			toeStrength = Mathf.Clamp01(toeStrength);
			shoulderAngle = Mathf.Clamp01(shoulderAngle);
			shoulderStrength = Mathf.Clamp(shoulderStrength, 1E-05f, 0.99999f);
			shoulderLength = Mathf.Max(0f, shoulderLength);
			gamma = Mathf.Max(1E-05f, gamma);
			float num = toeLength * 0.5f;
			float num2 = (1f - toeStrength) * num;
			float num3 = 1f - num2;
			float num4 = num + num3;
			float num5 = (1f - shoulderStrength) * num3;
			float num6 = num + num5;
			float num7 = num2 + num5;
			float num8 = RuntimeUtilities.Exp2(shoulderLength) - 1f;
			float num9 = num4 + num8;
			directParams.x0 = num;
			directParams.y0 = num2;
			directParams.x1 = num6;
			directParams.y1 = num7;
			directParams.W = num9;
			directParams.gamma = gamma;
			directParams.overshootX = directParams.W * 2f * shoulderAngle * shoulderLength;
			directParams.overshootY = 0.5f * shoulderAngle * shoulderLength;
			this.InitSegments(directParams);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00012A08 File Offset: 0x00010C08
		private void InitSegments(HableCurve.DirectParams srcParams)
		{
			HableCurve.DirectParams directParams = srcParams;
			this.whitePoint = srcParams.W;
			this.inverseWhitePoint = 1f / srcParams.W;
			directParams.W = 1f;
			directParams.x0 /= srcParams.W;
			directParams.x1 /= srcParams.W;
			directParams.overshootX = srcParams.overshootX / srcParams.W;
			float num;
			float num2;
			this.AsSlopeIntercept(out num, out num2, directParams.x0, directParams.x1, directParams.y0, directParams.y1);
			float gamma = srcParams.gamma;
			HableCurve.Segment segment = this.segments[1];
			segment.offsetX = -(num2 / num);
			segment.offsetY = 0f;
			segment.scaleX = 1f;
			segment.scaleY = 1f;
			segment.lnA = gamma * Mathf.Log(num);
			segment.B = gamma;
			float num3 = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x0);
			float num4 = this.EvalDerivativeLinearGamma(num, num2, gamma, directParams.x1);
			directParams.y0 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y0, directParams.gamma));
			directParams.y1 = Mathf.Max(1E-05f, Mathf.Pow(directParams.y1, directParams.gamma));
			directParams.overshootY = Mathf.Pow(1f + directParams.overshootY, directParams.gamma) - 1f;
			this.x0 = directParams.x0;
			this.x1 = directParams.x1;
			HableCurve.Segment segment2 = this.segments[0];
			segment2.offsetX = 0f;
			segment2.offsetY = 0f;
			segment2.scaleX = 1f;
			segment2.scaleY = 1f;
			float num5;
			float num6;
			this.SolveAB(out num5, out num6, directParams.x0, directParams.y0, num3);
			segment2.lnA = num5;
			segment2.B = num6;
			HableCurve.Segment segment3 = this.segments[2];
			float num7 = 1f + directParams.overshootX - directParams.x1;
			float num8 = 1f + directParams.overshootY - directParams.y1;
			float num9;
			float num10;
			this.SolveAB(out num9, out num10, num7, num8, num4);
			segment3.offsetX = 1f + directParams.overshootX;
			segment3.offsetY = 1f + directParams.overshootY;
			segment3.scaleX = -1f;
			segment3.scaleY = -1f;
			segment3.lnA = num9;
			segment3.B = num10;
			float num11 = this.segments[2].Eval(1f);
			float num12 = 1f / num11;
			this.segments[0].offsetY *= num12;
			this.segments[0].scaleY *= num12;
			this.segments[1].offsetY *= num12;
			this.segments[1].scaleY *= num12;
			this.segments[2].offsetY *= num12;
			this.segments[2].scaleY *= num12;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00012D21 File Offset: 0x00010F21
		private void SolveAB(out float lnA, out float B, float x0, float y0, float m)
		{
			B = m * x0 / y0;
			lnA = Mathf.Log(y0) - B * Mathf.Log(x0);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x00012D40 File Offset: 0x00010F40
		private void AsSlopeIntercept(out float m, out float b, float x0, float x1, float y0, float y1)
		{
			float num = y1 - y0;
			float num2 = x1 - x0;
			if (num2 == 0f)
			{
				m = 1f;
			}
			else
			{
				m = num / num2;
			}
			b = y0 - x0 * m;
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00012D77 File Offset: 0x00010F77
		private float EvalDerivativeLinearGamma(float m, float b, float g, float x)
		{
			return g * m * Mathf.Pow(m * x + b, g - 1f);
		}

		// Token: 0x0400020F RID: 527
		public readonly HableCurve.Segment[] segments = new HableCurve.Segment[3];

		// Token: 0x04000210 RID: 528
		public readonly HableCurve.Uniforms uniforms;

		// Token: 0x020000F6 RID: 246
		public class Segment
		{
			// Token: 0x06000374 RID: 884 RVA: 0x0001708C File Offset: 0x0001528C
			public float Eval(float x)
			{
				float num = (x - this.offsetX) * this.scaleX;
				float num2 = 0f;
				if (num > 0f)
				{
					num2 = Mathf.Exp(this.lnA + this.B * Mathf.Log(num));
				}
				return num2 * this.scaleY + this.offsetY;
			}

			// Token: 0x040004CC RID: 1228
			public float offsetX;

			// Token: 0x040004CD RID: 1229
			public float offsetY;

			// Token: 0x040004CE RID: 1230
			public float scaleX;

			// Token: 0x040004CF RID: 1231
			public float scaleY;

			// Token: 0x040004D0 RID: 1232
			public float lnA;

			// Token: 0x040004D1 RID: 1233
			public float B;
		}

		// Token: 0x020000F7 RID: 247
		private struct DirectParams
		{
			// Token: 0x040004D2 RID: 1234
			internal float x0;

			// Token: 0x040004D3 RID: 1235
			internal float y0;

			// Token: 0x040004D4 RID: 1236
			internal float x1;

			// Token: 0x040004D5 RID: 1237
			internal float y1;

			// Token: 0x040004D6 RID: 1238
			internal float W;

			// Token: 0x040004D7 RID: 1239
			internal float overshootX;

			// Token: 0x040004D8 RID: 1240
			internal float overshootY;

			// Token: 0x040004D9 RID: 1241
			internal float gamma;
		}

		// Token: 0x020000F8 RID: 248
		public class Uniforms
		{
			// Token: 0x06000376 RID: 886 RVA: 0x000170E8 File Offset: 0x000152E8
			internal Uniforms(HableCurve parent)
			{
				this.parent = parent;
			}

			// Token: 0x17000091 RID: 145
			// (get) Token: 0x06000377 RID: 887 RVA: 0x000170F7 File Offset: 0x000152F7
			public Vector4 curve
			{
				get
				{
					return new Vector4(this.parent.inverseWhitePoint, this.parent.x0, this.parent.x1, 0f);
				}
			}

			// Token: 0x17000092 RID: 146
			// (get) Token: 0x06000378 RID: 888 RVA: 0x00017124 File Offset: 0x00015324
			public Vector4 toeSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[0];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000093 RID: 147
			// (get) Token: 0x06000379 RID: 889 RVA: 0x0001715C File Offset: 0x0001535C
			public Vector4 toeSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[0];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000094 RID: 148
			// (get) Token: 0x0600037A RID: 890 RVA: 0x00017194 File Offset: 0x00015394
			public Vector4 midSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[1];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000095 RID: 149
			// (get) Token: 0x0600037B RID: 891 RVA: 0x000171CC File Offset: 0x000153CC
			public Vector4 midSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[1];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x17000096 RID: 150
			// (get) Token: 0x0600037C RID: 892 RVA: 0x00017204 File Offset: 0x00015404
			public Vector4 shoSegmentA
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[2];
					return new Vector4(segment.offsetX, segment.offsetY, segment.scaleX, segment.scaleY);
				}
			}

			// Token: 0x17000097 RID: 151
			// (get) Token: 0x0600037D RID: 893 RVA: 0x0001723C File Offset: 0x0001543C
			public Vector4 shoSegmentB
			{
				get
				{
					HableCurve.Segment segment = this.parent.segments[2];
					return new Vector4(segment.lnA, segment.B, 0f, 0f);
				}
			}

			// Token: 0x040004DA RID: 1242
			private HableCurve parent;
		}
	}
}
