using System;
using TMG.Core;
using UnityEngine;

// Token: 0x020001A8 RID: 424
public class LightFlicker : TMGMonoBehaviour
{
	// Token: 0x1700015C RID: 348
	// (get) Token: 0x06001264 RID: 4708 RVA: 0x00066AB1 File Offset: 0x00064CB1
	public Color OriginalColor
	{
		get
		{
			return this.m_OriginalColor;
		}
	}

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x06001265 RID: 4709 RVA: 0x00066AB9 File Offset: 0x00064CB9
	public Light Light
	{
		get
		{
			return this.m_Light;
		}
	}

	// Token: 0x06001266 RID: 4710 RVA: 0x00066AC1 File Offset: 0x00064CC1
	public override void Init()
	{
		base.Init();
		this.m_Light = base.GetComponent<Light>();
		this.m_OriginalColor = this.m_Light.color;
		this.m_OrigintalIntensity = this.m_Light.intensity;
	}

	// Token: 0x06001267 RID: 4711 RVA: 0x00066AF7 File Offset: 0x00064CF7
	public void Update()
	{
		if (this.m_IsOff || GameManager.Instance.isPaused)
		{
			return;
		}
		this.m_Light.color = this.m_OriginalColor * this.EvalWave();
	}

	// Token: 0x06001268 RID: 4712 RVA: 0x00066B2A File Offset: 0x00064D2A
	public void TurnOff()
	{
		this.m_IsOff = true;
		this.m_Light.color = this.m_OriginalColor;
		this.m_Light.intensity = this.m_OrigintalIntensity;
	}

	// Token: 0x06001269 RID: 4713 RVA: 0x00066B55 File Offset: 0x00064D55
	public void TurnOn()
	{
		this.m_IsOff = false;
	}

	// Token: 0x0600126A RID: 4714 RVA: 0x00066B60 File Offset: 0x00064D60
	private float EvalWave()
	{
		float num = (Time.time + this.m_Phase) * this.m_Frequency;
		num -= Mathf.Floor(num);
		float num2;
		switch (this.m_WaveType)
		{
		case LightFlicker.WaveType.SIN:
			num2 = Mathf.Sin(num * 2f * 3.1415927f);
			break;
		case LightFlicker.WaveType.TRI:
			if (num < 0.5f)
			{
				num2 = 4f * num - 1f;
			}
			else
			{
				num2 = -4f * num + 3f;
			}
			break;
		case LightFlicker.WaveType.SQR:
			if (num < 0.5f)
			{
				num2 = 1f;
			}
			else
			{
				num2 = -1f;
			}
			break;
		case LightFlicker.WaveType.SAW:
			num2 = num;
			break;
		case LightFlicker.WaveType.INV:
			num2 = 1f - num;
			break;
		case LightFlicker.WaveType.NOISE:
			num2 = 1f - Random.value * 2f;
			break;
		default:
			num2 = 1f;
			break;
		}
		return num2 * this.m_Amplitude + this.m_Base;
	}

	// Token: 0x0600126B RID: 4715 RVA: 0x00066C43 File Offset: 0x00064E43
	protected override void OnDisposed()
	{
		this.m_Light = null;
		base.OnDisposed();
	}

	// Token: 0x040011AC RID: 4524
	[SerializeField]
	private LightFlicker.WaveType m_WaveType;

	// Token: 0x040011AD RID: 4525
	[SerializeField]
	private float m_Base;

	// Token: 0x040011AE RID: 4526
	[SerializeField]
	private float m_Amplitude;

	// Token: 0x040011AF RID: 4527
	[SerializeField]
	private float m_Phase;

	// Token: 0x040011B0 RID: 4528
	[SerializeField]
	private float m_Frequency;

	// Token: 0x040011B1 RID: 4529
	private Color m_OriginalColor;

	// Token: 0x040011B2 RID: 4530
	private float m_OrigintalIntensity;

	// Token: 0x040011B3 RID: 4531
	private Light m_Light;

	// Token: 0x040011B4 RID: 4532
	private bool m_IsOff;

	// Token: 0x02000589 RID: 1417
	private enum WaveType
	{
		// Token: 0x04002227 RID: 8743
		SIN,
		// Token: 0x04002228 RID: 8744
		TRI,
		// Token: 0x04002229 RID: 8745
		SQR,
		// Token: 0x0400222A RID: 8746
		SAW,
		// Token: 0x0400222B RID: 8747
		INV,
		// Token: 0x0400222C RID: 8748
		NOISE
	}
}
