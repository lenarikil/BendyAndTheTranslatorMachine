using System;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x020000C2 RID: 194
public class CH4VentController : BaseController
{
	// Token: 0x06000963 RID: 2403 RVA: 0x0003CE31 File Offset: 0x0003B031
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_VentExitTrigger.SetActive(false);
		this.m_BendyJumpscareTrigger.SetActive(false);
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0003CE54 File Offset: 0x0003B054
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH4Data.VentObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_BendyJumpscareTrigger.OnEnter += this.HandleBendyJumpscareTriggerOnEnter;
		this.m_BendyJumpscareTrigger.SetActive(true);
		this.m_VentExitTrigger.OnEnter += this.HandleVentExitTriggerOnEnter;
		this.m_VentExitTrigger.SetActive(true);
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0003CED0 File Offset: 0x0003B0D0
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH4_save_point_05", 0f);
		RenderSettings.ambientIntensity = 1f;
		GameManager.Instance.Player.WeaponGameObject.SetActive(true);
		Object weaponGameObject = GameManager.Instance.Player.WeaponGameObject;
		GameManager.Instance.Player.UnEquipWeapon();
		GameManager.Instance.Player.SetVent(false);
		Object.Destroy(weaponGameObject);
		base.SendOnComplete();
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x0003CF49 File Offset: 0x0003B149
	private void HandleBendyJumpscareTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_BendyJumpscareTrigger.OnEnter -= this.HandleBendyJumpscareTriggerOnEnter;
		this.m_Bendy.Activate();
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0003CF70 File Offset: 0x0003B170
	private void HandleVentExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_VentExitTrigger.OnEnter -= this.HandleVentExitTriggerOnEnter;
		S13AudioManager.Instance.InvokeEvent("evt_vent_exit", 0f);
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, transform.DORotate(this.m_VentExitPos.eulerAngles, 1f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.Insert(num, DOTweenUtil.DOAmbientLightColor(1f, 0.5f, null).SetEase(Ease.Linear));
		sequence.Insert(num, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(-1f, 0.5f, false).SetEase(Ease.InOutQuad));
		num += 1f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.Player.transform.position = this.m_VentExitPos.position;
			GameManager.Instance.Player.transform.eulerAngles = this.m_VentExitPos.eulerAngles;
			GameObject weaponGameObject = GameManager.Instance.Player.WeaponGameObject;
			if (weaponGameObject)
			{
				weaponGameObject.SetActive(false);
			}
		});
		num += 0.1f;
		sequence.Insert(num, transform.DOMove(this.m_VentExitPos.position + GameManager.Instance.GameCamera.HeadContainer.localPosition, 0.6f, false).SetEase(Ease.InQuad));
		sequence.Insert(num, transform.DORotate(this.m_VentExitPos.eulerAngles, 0.6f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.6f;
		sequence.Insert(num, transform.DOMove(this.m_VentExitPos.position + Vector3.up, 0.1f, false).SetEase(Ease.OutQuad));
		num += 0.1f;
		sequence.Insert(num, transform.DOMove(this.m_VentExitPos.position + GameManager.Instance.GameCamera.HeadContainer.localPosition, 0.4f, false).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(this.HandleExitVentOnComplete));
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x0003D150 File Offset: 0x0003B350
	private void HandleExitVentOnComplete()
	{
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
		GameManager.Instance.Player.SetVent(false);
		GameObject weaponGameObject = GameManager.Instance.Player.WeaponGameObject;
		if (weaponGameObject)
		{
			Object.Destroy(weaponGameObject);
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH4Data.VentObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x0003D1D0 File Offset: 0x0003B3D0
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x0400085D RID: 2141
	[Header("Jumpscare:")]
	[SerializeField]
	private EventTrigger m_BendyJumpscareTrigger;

	// Token: 0x0400085E RID: 2142
	[SerializeField]
	private CH4BendyVent m_Bendy;

	// Token: 0x0400085F RID: 2143
	[Header("Objective: Exit The Vent")]
	[SerializeField]
	private Transform m_VentExitPos;

	// Token: 0x04000860 RID: 2144
	[SerializeField]
	private EventTrigger m_VentExitTrigger;
}
