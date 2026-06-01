using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000AE RID: 174
public class CH3SafehouseLever : TMGMonoBehaviour
{
	// Token: 0x14000022 RID: 34
	// (add) Token: 0x06000813 RID: 2067 RVA: 0x000336E0 File Offset: 0x000318E0
	// (remove) Token: 0x06000814 RID: 2068 RVA: 0x00033718 File Offset: 0x00031918
	public event EventHandler OnComplete;

	// Token: 0x06000815 RID: 2069 RVA: 0x00033750 File Offset: 0x00031950
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HandlePickupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_safehousehandlepickup");
		this.m_HandlePlaceClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_safehousehandleplace");
		this.m_LeverPullClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_LeverPull");
		this.m_Light.enabled = false;
		this.m_Panel.SetActive(false);
		this.m_Lever.SetActive(false);
		this.m_Innards.SetActive(false);
		this.m_Handle.SetActive(false);
		this.m_Handle.gameObject.SetActive(false);
	}

	// Token: 0x06000816 RID: 2070 RVA: 0x000337F0 File Offset: 0x000319F0
	public void Activate()
	{
		this.m_Innards.SetActive(true);
		this.m_Handle.gameObject.SetActive(true);
		this.m_Handle.SetActive(true);
		this.m_Handle.OnInteracted += this.HandleHandleOnInteracted;
		this.m_Handle.SetActive(true);
	}

	// Token: 0x06000817 RID: 2071 RVA: 0x0003384C File Offset: 0x00031A4C
	public void ForceComplete()
	{
		this.m_Innards.SetActive(true);
		this.m_Lever.SetActive(true);
		this.m_Lever.transform.localPosition = this.m_OnPosition.localPosition;
		this.m_Light.enabled = true;
	}

	// Token: 0x06000818 RID: 2072 RVA: 0x00033898 File Offset: 0x00031A98
	private void HandleHandleOnInteracted(object sender, EventArgs e)
	{
		this.m_Handle.OnInteracted -= this.HandleHandleOnInteracted;
		this.m_Handle.Dispose();
		GameManager.Instance.AudioManager.Play(this.m_HandlePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH3_OBJECTIVE_05", "OBJECTIVES/CH3_OBJECTIVE_05_TIP", 4f, false, 0f));
		this.m_Panel.OnInteracted += this.HandlePanelOnInteracted;
		this.m_Panel.SetActive(true);
	}

	// Token: 0x06000819 RID: 2073 RVA: 0x0003392C File Offset: 0x00031B2C
	private void HandlePanelOnInteracted(object sender, EventArgs e)
	{
		this.m_Panel.OnInteracted -= this.HandlePanelOnInteracted;
		this.m_Panel.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_HandlePlaceClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Lever.SetActive(true);
		this.m_Panel.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Panel.SetActive(true);
	}

	// Token: 0x0600081A RID: 2074 RVA: 0x000339A4 File Offset: 0x00031BA4
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Panel.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Panel.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_LeverPullClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Lever.transform.DOKill(false);
		this.m_Lever.transform.DOLocalMove(this.m_OnPosition.localPosition, 0.5f, false).SetEase(Ease.InOutBack).OnComplete(new TweenCallback(this.LeverOnComplete));
	}

	// Token: 0x0600081B RID: 2075 RVA: 0x00033A39 File Offset: 0x00031C39
	private void LeverOnComplete()
	{
		this.m_Light.enabled = true;
		this.OnComplete.Send(this);
	}

	// Token: 0x0600081C RID: 2076 RVA: 0x00033A54 File Offset: 0x00031C54
	protected override void OnDisposed()
	{
		this.m_Lever.transform.DOKill(false);
		this.OnComplete = null;
		this.m_Panel.OnInteracted -= this.HandlePanelOnInteracted;
		this.m_Handle.OnInteracted -= this.HandleHandleOnInteracted;
		this.m_HandlePickupClip = null;
		this.m_HandlePlaceClip = null;
		this.m_LeverPullClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400071F RID: 1823
	[Header("GameObjects")]
	[SerializeField]
	private GameObject m_Lever;

	// Token: 0x04000720 RID: 1824
	[SerializeField]
	private GameObject m_Innards;

	// Token: 0x04000721 RID: 1825
	[Header("Transforms")]
	[SerializeField]
	private Transform m_OffPosition;

	// Token: 0x04000722 RID: 1826
	[SerializeField]
	private Transform m_OnPosition;

	// Token: 0x04000723 RID: 1827
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_Panel;

	// Token: 0x04000724 RID: 1828
	[SerializeField]
	private Interactable m_Handle;

	// Token: 0x04000725 RID: 1829
	[Header("Lights")]
	[SerializeField]
	private Light m_Light;

	// Token: 0x04000726 RID: 1830
	private AudioClip m_HandlePickupClip;

	// Token: 0x04000727 RID: 1831
	private AudioClip m_HandlePlaceClip;

	// Token: 0x04000728 RID: 1832
	private AudioClip m_LeverPullClip;
}
