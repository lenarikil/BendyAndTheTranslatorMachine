using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x0200015A RID: 346
public class LittleMiracleStationController : TMGMonoBehaviour
{
	// Token: 0x1400007F RID: 127
	// (add) Token: 0x060010BC RID: 4284 RVA: 0x0005F448 File Offset: 0x0005D648
	// (remove) Token: 0x060010BD RID: 4285 RVA: 0x0005F480 File Offset: 0x0005D680
	public event EventHandler OnInteract;

	// Token: 0x14000080 RID: 128
	// (add) Token: 0x060010BE RID: 4286 RVA: 0x0005F4B8 File Offset: 0x0005D6B8
	// (remove) Token: 0x060010BF RID: 4287 RVA: 0x0005F4F0 File Offset: 0x0005D6F0
	public event EventHandler OnEnter;

	// Token: 0x14000081 RID: 129
	// (add) Token: 0x060010C0 RID: 4288 RVA: 0x0005F528 File Offset: 0x0005D728
	// (remove) Token: 0x060010C1 RID: 4289 RVA: 0x0005F560 File Offset: 0x0005D760
	public event EventHandler OnExit;

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0005F595 File Offset: 0x0005D795
	// (set) Token: 0x060010C3 RID: 4291 RVA: 0x0005F59D File Offset: 0x0005D79D
	public bool isHiding { get; private set; }

	// Token: 0x060010C4 RID: 4292 RVA: 0x0005F5A6 File Offset: 0x0005D7A6
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_DoorInteractable.OnInteracted += this.HandleDoorInteractableOnInteracted;
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x0005F5C8 File Offset: 0x0005D7C8
	private void Update()
	{
		if (!this.isHiding || this.m_IsDead || GameManager.Instance.isPaused)
		{
			return;
		}
		if (GameManager.Instance.GameCamera != null)
		{
			this.m_CharacterLook.Rotation(this.m_CameraLook, GameManager.Instance.GameCamera.FreeRoamCam);
			this.m_CharacterLook.GetInput();
		}
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x0005F630 File Offset: 0x0005D830
	private void HandleDoorInteractableOnInteracted(object sender, EventArgs e)
	{
		this.m_DoorInteractable.OnInteracted -= this.HandleDoorInteractableOnInteracted;
		GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandlePlayerOnDeath;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnSpawned;
		this.m_Player = GameManager.Instance.Player;
		this.m_Player.SetLockedMovement(true);
		this.m_Player.SetCollision(false);
		GameManager.Instance.HideCrosshair();
		Transform freeRoamCam = GameManager.Instance.GameCamera.FreeRoamCam;
		freeRoamCam.position = GameManager.Instance.GameCamera.CameraContainer.position;
		freeRoamCam.rotation = GameManager.Instance.GameCamera.CameraContainer.rotation;
		GameManager.Instance.GameCamera.CameraContainer.SetParent(freeRoamCam);
		GameManager.Instance.GameCamera.CameraContainer.localScale = Vector3.one;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		if (GameManager.Instance.Player.WeaponGameObject != null)
		{
			sequence.Insert(num, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(-5f, 0.25f, false).SetEase(Ease.InQuad));
			sequence.Insert(num, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalRotate(new Vector3(180f, 0f, 0f), 0.2f, RotateMode.LocalAxisAdd).SetEase(Ease.InQuad));
			sequence.InsertCallback(num + 0.25f, delegate
			{
				GameManager.Instance.Player.WeaponGameObject.SetActive(false);
				GameManager.Instance.Player.UnEquipWeapon();
			});
		}
		num += 0.25f;
		sequence.Insert(num, freeRoamCam.DOMove(this.m_BackupPosition.position, 0.4f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, freeRoamCam.DORotate(this.m_BackupPosition.eulerAngles, 0.4f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.4f;
		sequence.Insert(num, this.m_Door.DOLocalRotate(new Vector3(0f, 90f, 0f), 0.8f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		S13AudioManager.Instance.InvokeEvent("evt_miracle_station_enter", 0f);
		num += 0.5f;
		sequence.Insert(num, freeRoamCam.DOMove(this.m_CameraLook.position, 0.65f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, freeRoamCam.DORotate(this.m_CameraLook.eulerAngles, 0.7f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.25f;
		sequence.Insert(num, this.m_Door.DOLocalRotate(Vector3.zero, 0.7f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		sequence.OnComplete(new TweenCallback(this.HandleEntranceOnComplete));
		this.OnInteract.Send(this);
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x0005F93C File Offset: 0x0005DB3C
	private void HandleEntranceOnComplete()
	{
		if (this.m_IsDead)
		{
			return;
		}
		GameManager.Instance.GameCamera.FreeRoamCam.SetParent(this.m_CameraLook);
		this.m_CharacterLook.Init(this.m_CameraLook, GameManager.Instance.GameCamera.FreeRoamCam);
		this.m_CharacterLook.HorizontalClampSetActive(true);
		this.m_CharacterLook.SetHorizontalClamp(5f);
		this.isHiding = true;
		GameManager.Instance.Player.SetCombatStatus(CombatStatus.Hiding);
		this.OnEnter.Send(this);
		this.m_DoorInteractable.OnInteracted += this.HandleDoorExitOnInteracted;
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x0005F9E4 File Offset: 0x0005DBE4
	private void HandleDoorExitOnInteracted(object sender, EventArgs e)
	{
		this.m_DoorInteractable.OnInteracted -= this.HandleDoorExitOnInteracted;
		this.isHiding = false;
		this.m_Player.transform.position = new Vector3(this.m_ExitPosition.position.x, this.m_Player.transform.position.y, this.m_ExitPosition.position.z);
		this.m_Player.transform.rotation = this.m_ExitPosition.rotation;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		sequence.Insert(num, this.m_Door.DOLocalRotate(new Vector3(0f, 90f, 0f), 1f, RotateMode.Fast));
		S13AudioManager.Instance.InvokeEvent("evt_miracle_station_exit", 0f);
		num += 0.5f;
		sequence.Insert(num, GameManager.Instance.GameCamera.FreeRoamCam.DOMove(GameManager.Instance.GameCamera.HeadContainer.position, 0.75f, false));
		num += 0.75f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.GameCamera.CameraContainer.SetParent(GameManager.Instance.GameCamera.HeadContainer);
			GameManager.Instance.GameCamera.CameraContainer.localPosition = Vector3.zero;
			GameManager.Instance.GameCamera.CameraContainer.localScale = Vector3.one;
			Vector3 zero = Vector3.zero;
			zero.x = GameManager.Instance.GameCamera.FreeRoamCam.eulerAngles.x;
			Vector3 eulerAngles = this.m_ExitPosition.eulerAngles;
			eulerAngles.y += this.m_CameraLook.localEulerAngles.y;
			GameManager.Instance.Player.LookRotation(Quaternion.Euler(eulerAngles), Quaternion.Euler(zero));
		});
		sequence.Insert(num, this.m_Door.DOLocalRotate(Vector3.zero, 1f, RotateMode.Fast));
		sequence.InsertCallback(num, new TweenCallback(this.EnablePlayer));
		sequence.OnComplete(new TweenCallback(this.HandleExitOnComplete));
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x0005FB60 File Offset: 0x0005DD60
	private void EnablePlayer()
	{
		this.m_Player.SetLockedMovement(false);
		this.m_Player.SetCollision(true);
		GameManager.Instance.GameCamera.FreeRoamCam.SetParent(null);
		GameManager.Instance.ShowCrosshair();
		if (GameManager.Instance.Player.WeaponGameObject != null)
		{
			GameManager.Instance.Player.WeaponGameObject.SetActive(true);
			GameManager.Instance.Player.WeaponGameObject.transform.localEulerAngles = new Vector3(180f, 0f, 0f);
			GameManager.Instance.Player.WeaponGameObject.transform.DOLocalRotate(new Vector3(-180f, 0f, 0f), 0.45f, RotateMode.LocalAxisAdd).SetEase(Ease.InQuad).OnComplete(delegate
			{
				GameManager.Instance.Player.WeaponGameObject.transform.localEulerAngles = Vector3.zero;
			});
			GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(0f, 0.5f, false).SetEase(Ease.OutQuad).OnComplete(delegate
			{
				GameManager.Instance.Player.EquipWeapon();
			});
		}
		this.isHiding = false;
		GameManager.Instance.Player.SetCombatStatus(CombatStatus.Idle);
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x0005FCC4 File Offset: 0x0005DEC4
	private void HandleExitOnComplete()
	{
		this.OnExit.Send(this);
		this.m_DoorInteractable.OnInteracted += this.HandleDoorInteractableOnInteracted;
	}

	// Token: 0x060010CB RID: 4299 RVA: 0x0005FCEC File Offset: 0x0005DEEC
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		GameManager.Instance.GameCamera.CameraContainer.SetParent(GameManager.Instance.GameCamera.HeadContainer);
		GameManager.Instance.GameCamera.CameraContainer.localPosition = Vector3.zero;
		GameManager.Instance.GameCamera.CameraContainer.localScale = Vector3.one;
		this.m_IsDead = true;
		this.EnablePlayer();
	}

	// Token: 0x060010CC RID: 4300 RVA: 0x0005FD7C File Offset: 0x0005DF7C
	private void HandlePlayerOnSpawned(object sender, EventArgs e)
	{
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		this.m_IsDead = false;
		this.m_DoorInteractable.OnInteracted -= this.HandleDoorExitOnInteracted;
		this.m_DoorInteractable.OnInteracted -= this.HandleDoorInteractableOnInteracted;
		this.m_DoorInteractable.OnInteracted += this.HandleDoorInteractableOnInteracted;
	}

	// Token: 0x060010CD RID: 4301 RVA: 0x0005FDF5 File Offset: 0x0005DFF5
	protected override void OnDisposed()
	{
		this.m_Player = null;
		base.OnDisposed();
	}

	// Token: 0x04000DF8 RID: 3576
	[Header("Transforms")]
	[SerializeField]
	private Transform m_CameraLook;

	// Token: 0x04000DF9 RID: 3577
	[SerializeField]
	private Transform m_Door;

	// Token: 0x04000DFA RID: 3578
	[SerializeField]
	private Transform m_BackupPosition;

	// Token: 0x04000DFB RID: 3579
	[SerializeField]
	private Transform m_HidePosition;

	// Token: 0x04000DFC RID: 3580
	[SerializeField]
	private Transform m_ExitPosition;

	// Token: 0x04000DFD RID: 3581
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_DoorInteractable;

	// Token: 0x04000DFE RID: 3582
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x04000DFF RID: 3583
	private PlayerController m_Player;

	// Token: 0x04000E00 RID: 3584
	private bool m_IsDead;
}
