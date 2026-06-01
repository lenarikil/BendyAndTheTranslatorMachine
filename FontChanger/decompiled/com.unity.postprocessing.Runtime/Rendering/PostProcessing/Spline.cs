using System;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000091 RID: 145
	[Serializable]
	public sealed class Spline
	{
		// Token: 0x060002FD RID: 765 RVA: 0x00014644 File Offset: 0x00012844
		public Spline(AnimationCurve curve, float zeroValue, bool loop, Vector2 bounds)
		{
			this.curve = curve;
			this.m_ZeroValue = zeroValue;
			this.m_Loop = loop;
			this.m_Range = bounds.magnitude;
			this.cachedData = new float[128];
		}

		// Token: 0x060002FE RID: 766 RVA: 0x00014690 File Offset: 0x00012890
		public void Cache(int frame)
		{
			if (frame == this.frameCount)
			{
				return;
			}
			int length = this.curve.length;
			if (this.m_Loop && length > 1)
			{
				if (this.m_InternalLoopingCurve == null)
				{
					this.m_InternalLoopingCurve = new AnimationCurve();
				}
				Keyframe keyframe = this.curve[length - 1];
				keyframe.time -= this.m_Range;
				Keyframe keyframe2 = this.curve[0];
				keyframe2.time += this.m_Range;
				this.m_InternalLoopingCurve.keys = this.curve.keys;
				this.m_InternalLoopingCurve.AddKey(keyframe);
				this.m_InternalLoopingCurve.AddKey(keyframe2);
			}
			for (int i = 0; i < 128; i++)
			{
				this.cachedData[i] = this.Evaluate((float)i * 0.0078125f, length);
			}
			this.frameCount = Time.renderedFrameCount;
		}

		// Token: 0x060002FF RID: 767 RVA: 0x0001477E File Offset: 0x0001297E
		public float Evaluate(float t, int length)
		{
			if (length == 0)
			{
				return this.m_ZeroValue;
			}
			if (!this.m_Loop || length == 1)
			{
				return this.curve.Evaluate(t);
			}
			return this.m_InternalLoopingCurve.Evaluate(t);
		}

		// Token: 0x06000300 RID: 768 RVA: 0x000147AF File Offset: 0x000129AF
		public float Evaluate(float t)
		{
			return this.Evaluate(t, this.curve.length);
		}

		// Token: 0x06000301 RID: 769 RVA: 0x000147C3 File Offset: 0x000129C3
		public override int GetHashCode()
		{
			return 17 * 23 + this.curve.GetHashCode();
		}

		// Token: 0x040002A5 RID: 677
		public const int k_Precision = 128;

		// Token: 0x040002A6 RID: 678
		public const float k_Step = 0.0078125f;

		// Token: 0x040002A7 RID: 679
		public AnimationCurve curve;

		// Token: 0x040002A8 RID: 680
		[SerializeField]
		private bool m_Loop;

		// Token: 0x040002A9 RID: 681
		[SerializeField]
		private float m_ZeroValue;

		// Token: 0x040002AA RID: 682
		[SerializeField]
		private float m_Range;

		// Token: 0x040002AB RID: 683
		private AnimationCurve m_InternalLoopingCurve;

		// Token: 0x040002AC RID: 684
		private int frameCount = -1;

		// Token: 0x040002AD RID: 685
		public float[] cachedData;
	}
}
