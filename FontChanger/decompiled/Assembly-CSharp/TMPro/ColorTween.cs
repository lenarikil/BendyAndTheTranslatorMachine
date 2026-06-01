using System;
using UnityEngine;
using UnityEngine.Events;

namespace TMPro
{
	// Token: 0x02000299 RID: 665
	internal struct ColorTween : ITweenValue
	{
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06001C02 RID: 7170 RVA: 0x0009D2FE File Offset: 0x0009B4FE
		// (set) Token: 0x06001C03 RID: 7171 RVA: 0x0009D306 File Offset: 0x0009B506
		public Color startColor
		{
			get
			{
				return this.m_StartColor;
			}
			set
			{
				this.m_StartColor = value;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06001C04 RID: 7172 RVA: 0x0009D30F File Offset: 0x0009B50F
		// (set) Token: 0x06001C05 RID: 7173 RVA: 0x0009D317 File Offset: 0x0009B517
		public Color targetColor
		{
			get
			{
				return this.m_TargetColor;
			}
			set
			{
				this.m_TargetColor = value;
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06001C06 RID: 7174 RVA: 0x0009D320 File Offset: 0x0009B520
		// (set) Token: 0x06001C07 RID: 7175 RVA: 0x0009D328 File Offset: 0x0009B528
		public ColorTween.ColorTweenMode tweenMode
		{
			get
			{
				return this.m_TweenMode;
			}
			set
			{
				this.m_TweenMode = value;
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06001C08 RID: 7176 RVA: 0x0009D331 File Offset: 0x0009B531
		// (set) Token: 0x06001C09 RID: 7177 RVA: 0x0009D339 File Offset: 0x0009B539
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

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06001C0A RID: 7178 RVA: 0x0009D342 File Offset: 0x0009B542
		// (set) Token: 0x06001C0B RID: 7179 RVA: 0x0009D34A File Offset: 0x0009B54A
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

		// Token: 0x06001C0C RID: 7180 RVA: 0x0009D354 File Offset: 0x0009B554
		public void TweenValue(float floatPercentage)
		{
			if (!this.ValidTarget())
			{
				return;
			}
			Color color = Color.Lerp(this.m_StartColor, this.m_TargetColor, floatPercentage);
			if (this.m_TweenMode == ColorTween.ColorTweenMode.Alpha)
			{
				color.r = this.m_StartColor.r;
				color.g = this.m_StartColor.g;
				color.b = this.m_StartColor.b;
			}
			else if (this.m_TweenMode == ColorTween.ColorTweenMode.RGB)
			{
				color.a = this.m_StartColor.a;
			}
			this.m_Target.Invoke(color);
		}

		// Token: 0x06001C0D RID: 7181 RVA: 0x0009D3E5 File Offset: 0x0009B5E5
		public void AddOnChangedCallback(UnityAction<Color> callback)
		{
			if (this.m_Target == null)
			{
				this.m_Target = new ColorTween.ColorTweenCallback();
			}
			this.m_Target.AddListener(callback);
		}

		// Token: 0x06001C0E RID: 7182 RVA: 0x0009D406 File Offset: 0x0009B606
		public bool GetIgnoreTimescale()
		{
			return this.m_IgnoreTimeScale;
		}

		// Token: 0x06001C0F RID: 7183 RVA: 0x0009D40E File Offset: 0x0009B60E
		public float GetDuration()
		{
			return this.m_Duration;
		}

		// Token: 0x06001C10 RID: 7184 RVA: 0x0009D416 File Offset: 0x0009B616
		public bool ValidTarget()
		{
			return this.m_Target != null;
		}

		// Token: 0x04001842 RID: 6210
		private ColorTween.ColorTweenCallback m_Target;

		// Token: 0x04001843 RID: 6211
		private Color m_StartColor;

		// Token: 0x04001844 RID: 6212
		private Color m_TargetColor;

		// Token: 0x04001845 RID: 6213
		private ColorTween.ColorTweenMode m_TweenMode;

		// Token: 0x04001846 RID: 6214
		private float m_Duration;

		// Token: 0x04001847 RID: 6215
		private bool m_IgnoreTimeScale;

		// Token: 0x020005E5 RID: 1509
		public enum ColorTweenMode
		{
			// Token: 0x04002370 RID: 9072
			All,
			// Token: 0x04002371 RID: 9073
			RGB,
			// Token: 0x04002372 RID: 9074
			Alpha
		}

		// Token: 0x020005E6 RID: 1510
		public class ColorTweenCallback : UnityEvent<Color>
		{
		}
	}
}
