using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A9 RID: 169
public class CH3LeverLight : TMGMonoBehaviour
{
	// Token: 0x14000018 RID: 24
	// (add) Token: 0x060007BA RID: 1978 RVA: 0x000321AC File Offset: 0x000303AC
	// (remove) Token: 0x060007BB RID: 1979 RVA: 0x000321E4 File Offset: 0x000303E4
	public event EventHandler OnComplete;

	// Token: 0x14000019 RID: 25
	// (add) Token: 0x060007BC RID: 1980 RVA: 0x0003221C File Offset: 0x0003041C
	// (remove) Token: 0x060007BD RID: 1981 RVA: 0x00032254 File Offset: 0x00030454
	public event EventHandler OnInteracted;

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060007BE RID: 1982 RVA: 0x00032289 File Offset: 0x00030489
	// (set) Token: 0x060007BF RID: 1983 RVA: 0x00032291 File Offset: 0x00030491
	public bool IsComplete { get; private set; }

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0003229A File Offset: 0x0003049A
	public Interactable Interactable
	{
		get
		{
			return this.m_Lever;
		}
	}

	// Token: 0x060007C1 RID: 1985 RVA: 0x000322A2 File Offset: 0x000304A2
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OriginalPosition = this.m_Lever.transform.localPosition;
		this.m_LightFlicker.Light.gameObject.SetActive(false);
		this.m_LightFlicker.enabled = false;
	}

	// Token: 0x060007C2 RID: 1986 RVA: 0x000322E4 File Offset: 0x000304E4
	public void Activate(bool isAlreadyActive = false)
	{
		if (!isAlreadyActive)
		{
			if (!this.m_IsEnabled)
			{
				this.m_LightFlicker.enabled = true;
				this.m_LightFlicker.Light.gameObject.SetActive(true);
				this.m_Lever.SetActive(true);
				this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
				return;
			}
		}
		else
		{
			this.m_LightFlicker.enabled = true;
			this.m_LightFlicker.Light.gameObject.SetActive(true);
			this.m_LightFlicker.TurnOff();
			this.m_Lever.SetActive(false);
			this.m_Lever.transform.localPosition = this.m_EndPosition.localPosition;
			this.Complete();
		}
	}

	// Token: 0x060007C3 RID: 1987 RVA: 0x000323A0 File Offset: 0x000305A0
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(false);
		if (this.m_IsEnabled)
		{
			return;
		}
		this.m_IsEnabled = true;
		GameManager.Instance.AudioManager.Play("Audio/SFX/CH3/SFX_CH3_LeverPull", AudioObjectType.SOUND_EFFECT, 0, false);
		this.OnInteracted.Send(this);
		this.m_Lever.transform.DOLocalMove(this.m_EndPosition.localPosition, 0.5f, false).SetEase(Ease.InOutBack).OnComplete(new TweenCallback(this.LeverInteractOnComplete));
	}

	// Token: 0x060007C4 RID: 1988 RVA: 0x0003243E File Offset: 0x0003063E
	private void LeverInteractOnComplete()
	{
		this.m_LightFlicker.TurnOff();
		this.Complete();
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00032451 File Offset: 0x00030651
	private void Complete()
	{
		this.IsComplete = true;
		this.OnComplete.Send(this);
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x00032468 File Offset: 0x00030668
	public void DOReset()
	{
		this.m_Lever.transform.DOKill(false);
		this.m_Lever.transform.DOLocalMove(this.m_OriginalPosition, 0.5f, false).SetEase(Ease.InOutBack).OnComplete(new TweenCallback(this.Reset));
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x000324BC File Offset: 0x000306BC
	public void Reset()
	{
		this.m_IsEnabled = false;
		this.m_LightFlicker.enabled = true;
		this.m_LightFlicker.Light.gameObject.SetActive(true);
		this.m_LightFlicker.TurnOn();
		this.m_Lever.transform.localPosition = this.m_OriginalPosition;
		this.m_Lever.SetActive(true);
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00032538 File Offset: 0x00030738
	public void Disable()
	{
		this.m_IsEnabled = false;
		this.m_LightFlicker.TurnOn();
		this.m_LightFlicker.Light.gameObject.SetActive(false);
		this.m_LightFlicker.enabled = false;
		this.m_OriginalPosition = this.m_Lever.transform.localPosition;
		this.m_Lever.SetActive(false);
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x000325B2 File Offset: 0x000307B2
	public void TurnOnLights(bool isFlickering = true)
	{
		this.m_LightFlicker.enabled = true;
		this.m_LightFlicker.Light.gameObject.SetActive(true);
		if (!isFlickering)
		{
			this.m_LightFlicker.TurnOff();
		}
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x000325E4 File Offset: 0x000307E4
	public void SetSingleInteraction(bool active)
	{
		this.m_Lever.SetSingleInteraction(active);
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x000325F4 File Offset: 0x000307F4
	public void ForceComplete()
	{
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(false);
		this.m_IsEnabled = true;
		this.m_Lever.transform.localPosition = this.m_EndPosition.localPosition;
		this.TurnOnLights(false);
		this.IsComplete = true;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x00032654 File Offset: 0x00030854
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006EE RID: 1774
	[SerializeField]
	private Interactable m_Lever;

	// Token: 0x040006EF RID: 1775
	[SerializeField]
	private LightFlicker m_LightFlicker;

	// Token: 0x040006F0 RID: 1776
	[SerializeField]
	private Transform m_EndPosition;

	// Token: 0x040006F1 RID: 1777
	private Vector3 m_OriginalPosition;

	// Token: 0x040006F2 RID: 1778
	private bool m_IsActive;

	// Token: 0x040006F3 RID: 1779
	private bool m_IsEnabled;
}
