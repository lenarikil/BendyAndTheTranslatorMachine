using System;

namespace UnityEngine.PostProcessing
{
	// Token: 0x0200002E RID: 46
	[Serializable]
	public sealed class ColorGradingCurve
	{
		// Token: 0x060000F6 RID: 246 RVA: 0x0000716C File Offset: 0x0000536C
		public ColorGradingCurve(AnimationCurve curve, float zeroValue, bool loop, Vector2 bounds)
		{
			this.curve = curve;
			this.m_ZeroValue = zeroValue;
			this.m_Loop = loop;
			this.m_Range = bounds.magnitude;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00007198 File Offset: 0x00005398
		public void Cache()
		{
			if (!this.m_Loop)
			{
				return;
			}
			int length = this.curve.length;
			if (length < 2)
			{
				return;
			}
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

		// Token: 0x060000F8 RID: 248 RVA: 0x00007248 File Offset: 0x00005448
		public float Evaluate(float t)
		{
			if (this.curve.length == 0)
			{
				return this.m_ZeroValue;
			}
			if (!this.m_Loop || this.curve.length == 1)
			{
				return this.curve.Evaluate(t);
			}
			return this.m_InternalLoopingCurve.Evaluate(t);
		}

		// Token: 0x0400007A RID: 122
		public AnimationCurve curve;

		// Token: 0x0400007B RID: 123
		[SerializeField]
		private bool m_Loop;

		// Token: 0x0400007C RID: 124
		[SerializeField]
		private float m_ZeroValue;

		// Token: 0x0400007D RID: 125
		[SerializeField]
		private float m_Range;

		// Token: 0x0400007E RID: 126
		private AnimationCurve m_InternalLoopingCurve;
	}
}
