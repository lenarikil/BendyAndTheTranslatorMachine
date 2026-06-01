using System;
using DG.Tweening;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x020001BD RID: 445
public class WinnableMiniGameBaseController : TMGMonoBehaviour
{
	// Token: 0x1400009D RID: 157
	// (add) Token: 0x06001381 RID: 4993 RVA: 0x0006B994 File Offset: 0x00069B94
	// (remove) Token: 0x06001382 RID: 4994 RVA: 0x0006B9CC File Offset: 0x00069BCC
	public event EventHandler OnWin;

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06001383 RID: 4995 RVA: 0x0006BA01 File Offset: 0x00069C01
	public Transform HeldObject
	{
		get
		{
			return this.m_HeldObjectAnimatedTransform;
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06001384 RID: 4996 RVA: 0x0006BA09 File Offset: 0x00069C09
	// (set) Token: 0x06001385 RID: 4997 RVA: 0x0006BA11 File Offset: 0x00069C11
	public WinnableMiniGameBaseController.MiniGameState CurrentState { get; private set; }

	// Token: 0x06001386 RID: 4998 RVA: 0x0006BA1C File Offset: 0x00069C1C
	public override void Init()
	{
		base.Init();
		this.SetHeldObjectVisible(false);
		this.m_PickupStartingPosition = this.m_InteractGameStart.transform.position;
		if (this.m_HeldItemPositionTransform != null)
		{
			this.m_HeldItemReferencePosition = this.m_HeldItemPositionTransform.localPosition;
		}
		this.m_CharacterLook.Init(this.m_LocalLookTransform);
	}

	// Token: 0x06001387 RID: 4999 RVA: 0x0006BA7C File Offset: 0x00069C7C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_InteractGameStart.OnInteracted += this.HandleOnGameStart;
	}

	// Token: 0x06001388 RID: 5000 RVA: 0x0006BA9C File Offset: 0x00069C9C
	public virtual void Update()
	{
		if (GameManager.Instance.isPaused || (GameManager.Instance.Player && GameManager.Instance.Player.CurrentStatus != CombatStatus.Hiding))
		{
			return;
		}
		if ((this.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE || this.CurrentState == WinnableMiniGameBaseController.MiniGameState.PREPPING) && this.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			if (PlayerInput.InteractOnPressed())
			{
				this.CurrentState = WinnableMiniGameBaseController.MiniGameState.INACTIVE;
				this.ForceExitGame();
			}
			this.m_CharacterLook.GetInput();
		}
	}

	// Token: 0x06001389 RID: 5001 RVA: 0x0006BB13 File Offset: 0x00069D13
	private void FixedUpdate()
	{
		if (GameManager.Instance.isPaused || this.CurrentState != WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			return;
		}
		if (this.m_FreeRoamCam)
		{
			this.m_CharacterLook.Rotation(this.m_LocalLookTransform, this.m_FreeRoamCam);
		}
	}

	// Token: 0x0600138A RID: 5002 RVA: 0x0006BB4F File Offset: 0x00069D4F
	private void HandleOnGameStart(object sender, EventArgs e)
	{
		this.m_InteractGameStart.OnInteracted -= this.HandleOnGameStart;
		this.m_InteractGameStart.SetActive(false);
		this.PrepPlayerForGame();
	}

	// Token: 0x0600138B RID: 5003 RVA: 0x0006BB7C File Offset: 0x00069D7C
	private void PrepPlayerForGame()
	{
		Vector3 vector = GameManager.Instance.Player.transform.position - GameManager.Instance.Player.transform.forward * 5f;
		GameManager.Instance.Player.SetCollision(false);
		this.m_FreeRoamCam = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		this.m_LocalLookTransform.localRotation = Quaternion.identity;
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		if (this.m_HeldItemPositionTransform != null)
		{
			sequence.Insert(num, this.m_HeldItemPositionTransform.DOLocalMoveY(-5f, 0.65f, false).SetEase(Ease.InOutQuad));
		}
		if (this.m_PickUpInteractionObject)
		{
			sequence.InsertCallback(num, new TweenCallback(this.OnPickupObject));
			sequence.Insert(num, this.m_InteractGameStart.transform.DOMove(vector, 0.65f, false).SetEase(Ease.InOutQuad));
			num += 0.3f;
			sequence.InsertCallback(num, delegate
			{
				this.m_InteractGameStart.gameObject.SetActive(false);
			});
		}
		if (GameManager.Instance.Player.WeaponGameObject != null)
		{
			sequence.Insert(num, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalMoveY(-5f, 0.25f, false).SetEase(Ease.InQuad));
			sequence.Insert(num, GameManager.Instance.Player.WeaponGameObject.transform.DOLocalRotate(new Vector3(180f, 0f, 0f), 0.2f, RotateMode.LocalAxisAdd).SetEase(Ease.InQuad));
			sequence.InsertCallback(num + 0.1f, delegate
			{
				GameManager.Instance.Player.WeaponGameObject.SetActive(false);
				GameManager.Instance.Player.UnEquipWeapon();
			});
		}
		num += 0.15f;
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(this.m_LocalLookTransform.position, 0.65f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_LocalLookTransform.eulerAngles, 0.7f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.5f;
		sequence.OnComplete(new TweenCallback(this.HandleOnPlayerPrepped));
	}

	// Token: 0x0600138C RID: 5004 RVA: 0x0006BDC4 File Offset: 0x00069FC4
	private void HandleOnPlayerPrepped()
	{
		this.m_FreeRoamCam.SetParent(this.m_LocalLookTransform);
		this.m_CharacterLook.Init(this.m_LocalLookTransform, this.m_FreeRoamCam);
		this.m_CharacterLook.HorizontalClampSetActive(true);
		this.m_CharacterLook.SetHorizontalClamp(this.m_ViewAngleLock);
		this.m_CharacterLook.SetHorizontalClamp(this.m_ViewAngleLock);
		GameManager.Instance.Player.SetCombatStatus(CombatStatus.Hiding);
		this.CurrentState = WinnableMiniGameBaseController.MiniGameState.PREPPING;
		this.HandleGameStartupSequence();
	}

	// Token: 0x0600138D RID: 5005 RVA: 0x0006BE44 File Offset: 0x0006A044
	public virtual void HandleGameStartupSequence()
	{
	}

	// Token: 0x0600138E RID: 5006 RVA: 0x0006BE48 File Offset: 0x0006A048
	public void HandleOnPrepHeldObject()
	{
		if (this.m_HeldItemPositionTransform != null)
		{
			this.SetHeldObjectVisible(true);
			this.m_HeldItemPositionTransform.SetParent(this.m_FreeRoamCam);
		}
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		if (this.m_HeldItemPositionTransform != null)
		{
			sequence.Insert(num, this.m_HeldItemPositionTransform.DOLocalMove(this.m_HeldItemReferencePosition, 0.65f, false).SetEase(Ease.InOutQuad));
		}
		num += 0.25f;
		sequence.OnComplete(new TweenCallback(this.HandleBeginGame));
	}

	// Token: 0x0600138F RID: 5007 RVA: 0x0006BED5 File Offset: 0x0006A0D5
	protected virtual void OnPickupObject()
	{
	}

	// Token: 0x06001390 RID: 5008 RVA: 0x0006BED7 File Offset: 0x0006A0D7
	public void HandleBeginGame()
	{
		this.CurrentState = WinnableMiniGameBaseController.MiniGameState.ACTIVE;
		this.BeginGameLoops();
	}

	// Token: 0x06001391 RID: 5009 RVA: 0x0006BEE6 File Offset: 0x0006A0E6
	public virtual void BeginGameLoops()
	{
	}

	// Token: 0x06001392 RID: 5010 RVA: 0x0006BEE8 File Offset: 0x0006A0E8
	public virtual void AddScore(int Ammount)
	{
	}

	// Token: 0x06001393 RID: 5011 RVA: 0x0006BEEA File Offset: 0x0006A0EA
	protected void ExitGame()
	{
		this.HandleOnQuitGame();
	}

	// Token: 0x06001394 RID: 5012 RVA: 0x0006BEF4 File Offset: 0x0006A0F4
	private void HandleOnQuitGame()
	{
		if (this.m_MusicObject)
		{
			this.m_MusicObject.Stop();
			this.m_MusicObject = null;
		}
		this.m_FreeRoamCam.SetParent(null);
		GameManager.Instance.Player.GoToAndLookAt(this.m_PlayerEndPosition);
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		if (this.m_HeldItemPositionTransform != null)
		{
			sequence.Insert(num, this.m_HeldItemPositionTransform.DOLocalMoveY(-10f, 0.65f, false).SetEase(Ease.InOutQuad));
		}
		num += 0.05f;
		sequence.Insert(num, this.m_FreeRoamCam.DOMove(GameManager.Instance.Player.HeadContainer.position, 0.65f, false).SetEase(Ease.InOutQuad));
		sequence.Insert(num, this.m_FreeRoamCam.DORotate(this.m_PlayerEndPosition.eulerAngles, 0.7f, RotateMode.Fast).SetEase(Ease.InOutQuad));
		num += 0.25f;
		if (this.m_PickUpInteractionObject)
		{
			sequence.InsertCallback(num, delegate
			{
				this.m_InteractGameStart.gameObject.SetActive(true);
				this.OnPlaceObject();
			});
			sequence.Insert(num, this.m_InteractGameStart.transform.DOMove(this.m_PickupStartingPosition, 0.35f, false).SetEase(Ease.InOutQuad));
			num += 0.25f;
		}
		sequence.OnComplete(new TweenCallback(this.EnablePlayer));
	}

	// Token: 0x06001395 RID: 5013 RVA: 0x0006C04D File Offset: 0x0006A24D
	protected virtual void OnPlaceObject()
	{
	}

	// Token: 0x06001396 RID: 5014 RVA: 0x0006C04F File Offset: 0x0006A24F
	protected virtual void ForceExitGame()
	{
		this.ExitGameSequence.Kill(false);
		this.SetState(WinnableMiniGameBaseController.MiniGameState.INACTIVE);
		this.ExitGame();
	}

	// Token: 0x06001397 RID: 5015 RVA: 0x0006C06A File Offset: 0x0006A26A
	private void HandelOnResetMinigame()
	{
		this.SetHeldObjectVisible(false);
		this.m_InteractGameStart.SetActive(true);
		this.m_InteractGameStart.OnInteracted += this.HandleOnGameStart;
	}

	// Token: 0x06001398 RID: 5016 RVA: 0x0006C098 File Offset: 0x0006A298
	private void EnablePlayer()
	{
		GameManager.Instance.Player.SetCollision(true);
		GameManager.Instance.GameCamera.ExitFreeRoamCam();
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
		GameManager.Instance.Player.SetCombatStatus(CombatStatus.Idle);
		this.HandelOnResetMinigame();
	}

	// Token: 0x06001399 RID: 5017 RVA: 0x0006C1E4 File Offset: 0x0006A3E4
	private void SetHeldObjectVisible(bool isVisible)
	{
		for (int i = 0; i < this.m_HeldObjectVisuals.Length; i++)
		{
			this.m_HeldObjectVisuals[i].enabled = isVisible;
			this.m_HeldObjectVisuals[i].gameObject.layer = LayerMask.NameToLayer("Weapon");
		}
	}

	// Token: 0x0600139A RID: 5018 RVA: 0x0006C22E File Offset: 0x0006A42E
	public void SetState(WinnableMiniGameBaseController.MiniGameState newState)
	{
		this.CurrentState = newState;
	}

	// Token: 0x0600139B RID: 5019 RVA: 0x0006C237 File Offset: 0x0006A437
	public void SendOnWin()
	{
		this.OnWin.Send(this);
	}

	// Token: 0x04001270 RID: 4720
	[Header("Interactibles")]
	[SerializeField]
	protected Interactable m_InteractGameStart;

	// Token: 0x04001271 RID: 4721
	[Header("Visuals")]
	[SerializeField]
	private MeshRenderer[] m_HeldObjectVisuals;

	// Token: 0x04001272 RID: 4722
	[Header("Reference points")]
	[SerializeField]
	private Transform m_LocalLookTransform;

	// Token: 0x04001273 RID: 4723
	[SerializeField]
	private Transform m_PlayerEndPosition;

	// Token: 0x04001274 RID: 4724
	[Header("Look Transform Override: leave blank for camera")]
	[SerializeField]
	private Transform m_LookTransformOverrideY;

	// Token: 0x04001275 RID: 4725
	[SerializeField]
	private Transform m_LookTransformOverrideZ;

	// Token: 0x04001276 RID: 4726
	[Header("Held Object Transforms")]
	[SerializeField]
	private Transform m_HeldObjectAnimatedTransform;

	// Token: 0x04001277 RID: 4727
	[SerializeField]
	private Transform m_HeldItemPositionTransform;

	// Token: 0x04001278 RID: 4728
	[Header("Game Properties")]
	[SerializeField]
	private float m_ViewAngleLock;

	// Token: 0x04001279 RID: 4729
	[SerializeField]
	private bool m_PickUpInteractionObject;

	// Token: 0x0400127A RID: 4730
	[SerializeField]
	private CharacterLook m_CharacterLook;

	// Token: 0x0400127C RID: 4732
	private Vector3 m_PickupStartingPosition;

	// Token: 0x0400127D RID: 4733
	private Vector3 m_HeldItemReferencePosition;

	// Token: 0x0400127E RID: 4734
	private Transform m_FreeRoamCam;

	// Token: 0x0400127F RID: 4735
	protected AudioObject m_MusicObject;

	// Token: 0x04001280 RID: 4736
	protected Sequence ExitGameSequence;

	// Token: 0x0200058E RID: 1422
	public enum MiniGameState
	{
		// Token: 0x04002239 RID: 8761
		INACTIVE,
		// Token: 0x0400223A RID: 8762
		PREPPING,
		// Token: 0x0400223B RID: 8763
		ACTIVE,
		// Token: 0x0400223C RID: 8764
		LOCKED
	}
}
