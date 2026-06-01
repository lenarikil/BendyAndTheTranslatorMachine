using System;
using DG.Tweening;
using TMG.Controls;
using TMG.Core;
using UnityEngine;

// Token: 0x02000103 RID: 259
public class CH5DemonWorthy : TMGMonoBehaviour
{
	// Token: 0x1400003F RID: 63
	// (add) Token: 0x06000C2C RID: 3116 RVA: 0x0004D440 File Offset: 0x0004B640
	// (remove) Token: 0x06000C2D RID: 3117 RVA: 0x0004D478 File Offset: 0x0004B678
	public event EventHandler OnThrottled;

	// Token: 0x14000040 RID: 64
	// (add) Token: 0x06000C2E RID: 3118 RVA: 0x0004D4B0 File Offset: 0x0004B6B0
	// (remove) Token: 0x06000C2F RID: 3119 RVA: 0x0004D4E8 File Offset: 0x0004B6E8
	public event EventHandler OnReleased;

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06000C30 RID: 3120 RVA: 0x0004D51D File Offset: 0x0004B71D
	public Transform Content
	{
		get
		{
			return this.m_Content;
		}
	}

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x06000C31 RID: 3121 RVA: 0x0004D525 File Offset: 0x0004B725
	public Transform HandLocation
	{
		get
		{
			return this.m_HandLocation;
		}
	}

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x06000C32 RID: 3122 RVA: 0x0004D52D File Offset: 0x0004B72D
	public Transform HandStartLocation
	{
		get
		{
			return this.m_HandStartLocation;
		}
	}

	// Token: 0x06000C33 RID: 3123 RVA: 0x0004D538 File Offset: 0x0004B738
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_EngineOffPosition = this.m_EngineButton.transform.localPosition;
		this.m_LeverOnPosition = this.m_LeverOn.localPosition;
		this.m_LeverOffPosition = this.m_Lever.transform.localPosition;
		this.m_EngineButton.SetActive(false);
		this.m_EngineLight.SetActive(false);
		this.m_Lever.SetActive(false);
		this.m_LeverLight.SetActive(false);
		this.m_InteriorCollider.SetActive(false);
		this.m_ThickInkPickup = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_swollensearcherpop");
		this.m_BoatAudioControl = this.m_Content.GetComponentInChildren<BoatAudioControl>();
	}

	// Token: 0x06000C34 RID: 3124 RVA: 0x0004D5EA File Offset: 0x0004B7EA
	public void Activate()
	{
		this.m_Byoyancy.Buoyancy(true);
		this.m_ExteriorCollider.SetActive(false);
		this.ActivateEngine();
	}

	// Token: 0x06000C35 RID: 3125 RVA: 0x0004D60A File Offset: 0x0004B80A
	public void Update()
	{
		if (!this.m_IsActive)
		{
			return;
		}
		if (PlayerInput.InteractOnReleased())
		{
			this.Release();
		}
	}

	// Token: 0x06000C36 RID: 3126 RVA: 0x0004D622 File Offset: 0x0004B822
	private void ActivateEngine()
	{
		this.m_EngineButton.OnInteracted += this.HandleEngineOnInteracted;
		this.m_EngineButton.SetActive(true);
	}

	// Token: 0x06000C37 RID: 3127 RVA: 0x0004D648 File Offset: 0x0004B848
	private void HandleEngineOnInteracted(object sender, EventArgs e)
	{
		this.m_EngineButton.OnInteracted -= this.HandleEngineOnInteracted;
		this.m_BoatAudioControl.EngineOn();
		this.m_EngineLight.SetActive(true);
		this.m_EngineButton.transform.DOLocalMove(this.m_EnginePushLocation.localPosition, 0.75f, false).SetEase(Ease.OutQuad).OnComplete(new TweenCallback(this.ActivateLever));
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_FOLLOW_THE_INK_RIVER", "OBJECTIVES/CH5_OBJECTIVE_FOLLOW_THE_INK_RIVER_TIP", 4f, false, 0f));
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x0004D6E5 File Offset: 0x0004B8E5
	private void ActivateLever()
	{
		this.m_IsActive = false;
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(true);
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0004D714 File Offset: 0x0004B914
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		if (this.m_IsClogged)
		{
			return;
		}
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.AllowShimmer(false);
		this.m_Lever.ForceRemoveEffects();
		this.m_InteriorCollider.SetActive(true);
		this.m_IsActive = true;
		this.m_Lever.transform.DOKill(false);
		this.m_Lever.transform.DOLocalMove(this.m_LeverOnPosition, 0.25f, false).SetEase(Ease.InOutQuad);
		this.m_LeverLight.SetActive(true);
		GameManager.Instance.Player.transform.SetParent(this.m_Content);
		GameManager.Instance.Player.SetLockedMovement(true);
		GameManager.Instance.Player.LockRotation(40f, 35f);
		this.ThrottleSequence();
		this.m_BoatAudioControl.ThrottleOn();
		this.OnThrottled.Send(this);
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x0004D810 File Offset: 0x0004BA10
	private Sequence ThrottleSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_BoatSequence.Insert(num, this.m_Content.DOLocalMove(this.m_BehindLocation.localPosition, 6f, false).SetEase(Ease.InOutQuad));
		num += 2f;
		this.m_BoatSequence.Insert(num, this.m_Content.DOLocalMove(Vector3.zero, 18f, false).SetEase(Ease.InOutQuad));
		return this.m_BoatSequence;
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x0004D890 File Offset: 0x0004BA90
	public void Release()
	{
		this.OnReleased.Send(this);
		this.m_BoatAudioControl.ThrottleOff();
		if (!this.m_IsActive)
		{
			this.ResetBoat();
			this.ActivateLever();
			return;
		}
		this.m_IsActive = false;
		this.ResetBoat();
		this.ReleaseSequence().OnComplete(new TweenCallback(this.ActivateLever));
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x0004D8F0 File Offset: 0x0004BAF0
	private void ResetBoat()
	{
		this.m_Lever.transform.DOKill(false);
		this.m_Lever.transform.DOLocalMove(this.m_LeverOffPosition, 0.25f, false).SetEase(Ease.InOutQuad);
		this.m_LeverLight.SetActive(false);
		GameManager.Instance.Player.SetLockedMovement(false);
		GameManager.Instance.Player.UnlockRotation();
		this.m_Lever.AllowShimmer(false);
		this.m_Lever.ForceRemoveEffects();
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x0004D974 File Offset: 0x0004BB74
	public Sequence ReleaseSequence()
	{
		this.ResetSequence();
		float num = 0f;
		this.m_BoatSequence.Insert(num, this.m_Content.DOLocalMove(this.m_ForwardLocation.localPosition, 3f, false).SetEase(Ease.OutQuad));
		return this.m_BoatSequence;
	}

	// Token: 0x06000C3E RID: 3134 RVA: 0x0004D9C2 File Offset: 0x0004BBC2
	public void ForceFinalPosition()
	{
		this.m_Content.localPosition = this.m_ForwardLocation.localPosition;
	}

	// Token: 0x06000C3F RID: 3135 RVA: 0x0004D9DA File Offset: 0x0004BBDA
	public void ForceMidPosition()
	{
		this.m_IsActive = false;
		this.Release();
		this.KillSequence();
		this.m_Content.DOKill(false);
		this.m_Content.localPosition = Vector3.zero;
	}

	// Token: 0x06000C40 RID: 3136 RVA: 0x0004DA0C File Offset: 0x0004BC0C
	public void UnlockBoat()
	{
		this.m_ExteriorCollider.SetActive(false);
		this.m_InteriorCollider.SetActive(false);
	}

	// Token: 0x06000C41 RID: 3137 RVA: 0x0004DA28 File Offset: 0x0004BC28
	public void FinalBoatPosition()
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = GameManager.Instance.Player.transform.position;
		gameObject.transform.eulerAngles = GameManager.Instance.Player.transform.eulerAngles;
		GameManager.Instance.Player.transform.SetParent(null);
		GameManager.Instance.Player.SetLockedMovement(false);
		GameManager.Instance.Player.UnlockRotation();
		GameManager.Instance.Player.GoToAndLookAt(gameObject.transform);
		Vector3 zero = Vector3.zero;
		zero.x = GameManager.Instance.Player.HeadContainer.eulerAngles.x;
		Vector3 zero2 = Vector3.zero;
		zero2.y = gameObject.transform.eulerAngles.y;
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(zero2), Quaternion.Euler(zero));
	}

	// Token: 0x06000C42 RID: 3138 RVA: 0x0004DB20 File Offset: 0x0004BD20
	public void Clog()
	{
		this.Release();
		GameManager.Instance.GameCamera.transform.DOShakePosition(1f, 0.25f, 15, 90f, false, false);
		this.m_IsClogged = true;
		this.m_BoatAudioControl.EngineOff();
		CH5BoatClogger ch5BoatClogger = this.m_InkCloggers[Random.Range(0, 3)];
		ch5BoatClogger.OnHit += this.HandleCloggerOnHit;
		ch5BoatClogger.Activate();
		this.m_ClogCount++;
		CH5BoatClogger ch5BoatClogger2 = this.m_InkCloggers[Random.Range(3, 6)];
		ch5BoatClogger2.OnHit += this.HandleCloggerOnHit;
		ch5BoatClogger2.Activate();
		this.m_ClogCount++;
		CH5BoatClogger ch5BoatClogger3 = this.m_InkCloggers[Random.Range(6, 9)];
		ch5BoatClogger3.OnHit += this.HandleCloggerOnHit;
		ch5BoatClogger3.Activate();
		this.m_ClogCount++;
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(false);
		if (!this.m_IsInitialClog)
		{
			this.m_IsInitialClog = true;
			GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH5_OBJECTIVE_UNCLOG_THE_PADDLEWHEEL", "OBJECTIVES/CH5_OBJECTIVE_UNCLOG_THE_PADDLEWHEEL_TIP", 4f, false, 0f));
		}
	}

	// Token: 0x06000C43 RID: 3139 RVA: 0x0004DC64 File Offset: 0x0004BE64
	public void ForceUnclog()
	{
		for (int i = 0; i < this.m_InkCloggers.Length; i++)
		{
			this.m_InkCloggers[i].Reset();
			this.m_InkCloggers[i].OnHit -= this.HandleCloggerOnHit;
		}
		this.m_ClogCount = 0;
		this.m_IsClogged = false;
		this.m_BoatAudioControl.EngineOn();
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(true);
	}

	// Token: 0x06000C44 RID: 3140 RVA: 0x0004DCE8 File Offset: 0x0004BEE8
	private void HandleCloggerOnHit(object sender, EventArgs e)
	{
		(sender as CH5BoatClogger).OnHit -= this.HandleCloggerOnHit;
		GameManager.Instance.AudioManager.Play(this.m_ThickInkPickup, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_ClogCount--;
		if (this.m_ClogCount <= 0)
		{
			this.m_IsClogged = false;
			this.m_BoatAudioControl.EngineOn();
			this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
			this.m_Lever.SetActive(true);
		}
	}

	// Token: 0x06000C45 RID: 3141 RVA: 0x0004DD74 File Offset: 0x0004BF74
	public void Disable()
	{
		this.m_IsActive = false;
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.AllowShimmer(false);
		this.m_Lever.ForceRemoveEffects();
		this.m_Lever.SetActive(false);
		this.m_LeverLight.SetActive(false);
		this.m_Lever.transform.DOKill(false);
		this.m_Lever.transform.DOLocalMove(this.m_LeverOffPosition, 0.5f, false).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.DisableOnComplete));
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x0004DE14 File Offset: 0x0004C014
	private void DisableOnComplete()
	{
		this.m_BoatAudioControl.EngineOff();
		this.m_EngineLight.SetActive(false);
		this.m_EngineButton.transform.DOLocalMove(this.m_EngineOffPosition, 0.25f, false).SetEase(Ease.OutQuad);
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x0004DE50 File Offset: 0x0004C050
	public void RemoveColliders()
	{
		this.m_ExteriorCollider.SetActive(false);
		this.m_InteriorCollider.SetActive(false);
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x0004DE6A File Offset: 0x0004C06A
	private void KillSequence()
	{
		if (this.m_BoatSequence != null)
		{
			this.m_BoatSequence.Kill(false);
			this.m_BoatSequence = null;
		}
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x0004DE87 File Offset: 0x0004C087
	private void ResetSequence()
	{
		this.KillSequence();
		this.m_BoatSequence = DOTween.Sequence();
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x0004DE9A File Offset: 0x0004C09A
	protected override void OnDisposed()
	{
		this.OnThrottled = null;
		this.OnReleased = null;
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x04000AE8 RID: 2792
	[SerializeField]
	private Transform m_Content;

	// Token: 0x04000AE9 RID: 2793
	[SerializeField]
	private Interactable m_Lever;

	// Token: 0x04000AEA RID: 2794
	[SerializeField]
	private Transform m_LeverOn;

	// Token: 0x04000AEB RID: 2795
	[SerializeField]
	private GameObject m_LeverLight;

	// Token: 0x04000AEC RID: 2796
	[SerializeField]
	private BuoyantObject m_Byoyancy;

	// Token: 0x04000AED RID: 2797
	[SerializeField]
	private GameObject m_ExteriorCollider;

	// Token: 0x04000AEE RID: 2798
	[SerializeField]
	private GameObject m_InteriorCollider;

	// Token: 0x04000AEF RID: 2799
	[SerializeField]
	private Transform m_ForwardLocation;

	// Token: 0x04000AF0 RID: 2800
	[SerializeField]
	private Transform m_BehindLocation;

	// Token: 0x04000AF1 RID: 2801
	[SerializeField]
	private Transform m_HandLocation;

	// Token: 0x04000AF2 RID: 2802
	[SerializeField]
	private Transform m_HandStartLocation;

	// Token: 0x04000AF3 RID: 2803
	[SerializeField]
	private CH5BoatClogger[] m_InkCloggers;

	// Token: 0x04000AF4 RID: 2804
	[Header("Power Button")]
	[SerializeField]
	private Interactable m_EngineButton;

	// Token: 0x04000AF5 RID: 2805
	[SerializeField]
	private Transform m_EnginePushLocation;

	// Token: 0x04000AF6 RID: 2806
	[SerializeField]
	private GameObject m_EngineLight;

	// Token: 0x04000AF7 RID: 2807
	private bool m_IsActive;

	// Token: 0x04000AF8 RID: 2808
	private Vector3 m_EngineOffPosition;

	// Token: 0x04000AF9 RID: 2809
	private Vector3 m_LeverOffPosition;

	// Token: 0x04000AFA RID: 2810
	private Vector3 m_LeverOnPosition;

	// Token: 0x04000AFB RID: 2811
	private Sequence m_BoatSequence;

	// Token: 0x04000AFC RID: 2812
	private BoatAudioControl m_BoatAudioControl;

	// Token: 0x04000AFD RID: 2813
	private AudioClip m_ThickInkPickup;

	// Token: 0x04000AFE RID: 2814
	private bool m_IsInitialClog;

	// Token: 0x04000AFF RID: 2815
	private bool m_IsClogged;

	// Token: 0x04000B00 RID: 2816
	private int m_ClogCount;
}
