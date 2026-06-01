using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000BB RID: 187
public class CH4HoldingRoomController : BaseController
{
	// Token: 0x06000906 RID: 2310 RVA: 0x0003A32A File Offset: 0x0003852A
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_LostOnesPack.SetActive(true);
		this.m_LostOnesVent.SetActive(false);
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0003A34C File Offset: 0x0003854C
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.VentObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.m_Flashlight.OnInteracted += this.HandleFlashlightOnInteracted;
		this.m_Flashlight.Activate();
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0003A3A4 File Offset: 0x000385A4
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_04", 0f);
		this.m_Flashlight.OnInteracted -= this.HandleFlashlightOnInteracted;
		this.m_Flashlight.Equip();
		GameManager.Instance.Player.SetVent(true);
		RenderSettings.ambientIntensity = 0f;
		this.m_LostOnesPack.SetActive(false);
		this.m_LostOnesVent.SetActive(true);
		base.SendOnComplete();
	}

	// Token: 0x06000909 RID: 2313 RVA: 0x0003A420 File Offset: 0x00038620
	private void HandleFlashlightOnInteracted(object sender, EventArgs e)
	{
		this.m_Flashlight.OnInteracted -= this.HandleFlashlightOnInteracted;
		GameManager.Instance.Player.SetVent(true);
		GameManager.Instance.Player.WeaponGameObject.SetActive(false);
		S13AudioManager.Instance.InvokeEvent("evt_vent_enter", 0f);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.GoToAndLookAt(this.m_VentEntrancePos);
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, transform.DOMove(this.m_VentCamStartPos.position, 0.6f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, transform.DORotate(this.m_VentCamStartPos.eulerAngles, 0.6f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.85f;
		sequence.Insert(num, DOTweenUtil.DOAmbientLightColor(0.6f, 0.5f, null).SetEase(Ease.Linear));
		sequence.Insert(num, transform.DOMove(GameManager.Instance.GameCamera.HeadContainer.position, 1f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, transform.DORotate(this.m_VentEntrancePos.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(this.HandleEnterVentOnComplete));
	}

	// Token: 0x0600090A RID: 2314 RVA: 0x0003A584 File Offset: 0x00038784
	private void HandleEnterVentOnComplete()
	{
		GameManager.Instance.Player.WeaponGameObject.SetActive(true);
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		this.m_LostOnesPack.SetActive(false);
		this.m_LostOnesVent.SetActive(true);
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.VentObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0003A603 File Offset: 0x00038803
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000800 RID: 2048
	[Header("Objective: Enter The Vent")]
	[SerializeField]
	private CH3Flashlight m_Flashlight;

	// Token: 0x04000801 RID: 2049
	[SerializeField]
	private Transform m_VentCamStartPos;

	// Token: 0x04000802 RID: 2050
	[SerializeField]
	private Transform m_VentEntrancePos;

	// Token: 0x04000803 RID: 2051
	[SerializeField]
	private GameObject m_LostOnesPack;

	// Token: 0x04000804 RID: 2052
	[SerializeField]
	private GameObject m_LostOnesVent;
}
