using System;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x0200029A RID: 666
	internal struct FloatTween : ITweenValue
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06001C11 RID: 7185 RVA: 0x0009D421 File Offset: 0x0009B621
		// (set) Token: 0x06001C12 RID: 7186 RVA: 0x0009D429 File Offset: 0x0009B629
		public float startValue
		{
			get
			{
				return this.m_StartValue;
			}
			set
			{
				this.m_StartValue = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06001C13 RID: 7187 RVA: 0x0009D432 File Offset: 0x0009B632
		// (set) Token: 0x06001C14 RID: 7188 RVA: 0x0009D43A File Offset: 0x0009B63A
		public float targetValue
		{
			get
			{
				return this.m_TargetValue;
			}
			set
			{
				this.m_TargetValue = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06001C15 RID: 7189 RVA: 0x0009D443 File Offset: 0x0009B643
		// (set) Token: 0x06001C16 RID: 7190 RVA: 0x0009D44B File Offset: 0x0009B64B
		public float duration
		{
			get
			{
				return this.m_Duration;
			}
			set
			{
				this.m_Duration = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06001C17 RID: 7191 RVA: 0x0009D454 File Offset: 0x0009B654
		// (set) Token: 0x06001C18 RID: 7192 RVA: 0x0009D45C File Offset: 0x0009B65C
		public bool ignoreTimeScale
		{
			get
			{
				return this.m_IgnoreTimeScale;
			}
			set
			{
				this.m_IgnoreTimeScale = value;
			}
		}

		// Token: 0x06001C19 RID: 7193 RVA: 0x0009D468 File Offset: 0x0009B668
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			float num = Mathf.Lerp(this.m_StartValue, this.m_TargetValue, floatPercentage);
			this.m_Target.Invoke(num);
		}

		// Token: 0x06001C1A RID: 7194 RVA: 0x0009D49D File Offset: 0x0009B69D
		public void AddOnChangedCallback(UnityAction<float> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new FloatTween.FloatTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x06001C1B RID: 7195 RVA: 0x0009D4BE File Offset: 0x0009B6BE
		public bool GetIgnoreTimescale()
		{
			return this.m_IgnoreTimeScale;
		}

		// Token: 0x06001C1C RID: 7196 RVA: 0x0009D4C6 File Offset: 0x0009B6C6
		public float GetDuration()
		{
			return this.m_Duration;
		}

		// Token: 0x06001C1D RID: 7197 RVA: 0x0009D4CE File Offset: 0x0009B6CE
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x04001848 RID: 6216
		private FloatTween.FloatTweenCallback m_Target;

		// Token: 0x04001849 RID: 6217
		private float m_StartValue;

		// Token: 0x0400184A RID: 6218
		private float m_TargetValue;

		// Token: 0x0400184B RID: 6219
		private float m_Duration;

		// Token: 0x0400184C RID: 6220
		private bool m_IgnoreTimeScale;

		// Token: 0x020005E7 RID: 1511
		public class FloatTweenCallback : UnityEvent<float>
		{
		}
	}
}
