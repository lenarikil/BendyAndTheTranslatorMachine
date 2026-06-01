using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000CC RID: 204
public class CH4BridgeMachine : TMGMonoBehaviour
{
	// Token: 0x1400002A RID: 42
	// (add) Token: 0x060009B6 RID: 2486 RVA: 0x0003EA9C File Offset: 0x0003CC9C
	// (remove) Token: 0x060009B7 RID: 2487 RVA: 0x0003EAD4 File Offset: 0x0003CCD4
	public event EventHandler OnReady;

	// Token: 0x1400002B RID: 43
	// (add) Token: 0x060009B8 RID: 2488 RVA: 0x0003EB0C File Offset: 0x0003CD0C
	// (remove) Token: 0x060009B9 RID: 2489 RVA: 0x0003EB44 File Offset: 0x0003CD44
	public event EventHandler OnEnter;

	// Token: 0x1400002C RID: 44
	// (add) Token: 0x060009BA RID: 2490 RVA: 0x0003EB7C File Offset: 0x0003CD7C
	// (remove) Token: 0x060009BB RID: 2491 RVA: 0x0003EBB4 File Offset: 0x0003CDB4
	public event EventHandler OnComplete;

	// Token: 0x060009BC RID: 2492 RVA: 0x0003EBEC File Offset: 0x0003CDEC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_HenryClip03 = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Henry/DIA_CH4_HENRY_03");
		this.m_MusicDanglingByAThread = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_DanglingByAThread");
		this.m_ReplaceGear.SetActive(false);
		this.m_CartAudioSwitch = this.m_Cart.transform.GetComponentInChildren<S13Switch>();
		this.m_StartAudioSwitch = this.m_StartAudio.GetComponentInChildren<S13Switch>();
		this.m_EndAudioSwitch = this.m_EndAudio.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x0003EC70 File Offset: 0x0003CE70
	public void ForceComplete()
	{
		this.m_MissingGear.GetComponent<Collider>().enabled = false;
		this.m_MissingGear.gameObject.SetActive(false);
		this.m_ReplaceGear.SetActive(true);
		this.m_Lever.transform.localEulerAngles += new Vector3(-80f, 0f, 0f);
		this.m_Cart.ForceComplete();
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x0003ECE8 File Offset: 0x0003CEE8
	public void Activate()
	{
		if (this.m_DevTestEnabled)
		{
			this.FinalActivate();
		}
		else
		{
			this.m_MissingGear.GetComponent<Collider>().enabled = false;
			this.m_MissingGear.gameObject.SetActive(false);
			this.m_Lever.OnInteracted += this.HandleInitialLeverOnInteracted;
			this.m_Lever.SetActive(true);
		}
		this.m_Cart.BeginSway();
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x0003ED55 File Offset: 0x0003CF55
	public void FinalActivate()
	{
		this.m_MissingGear.OnInteracted += this.HandleMissingGearOnInteracted;
		this.m_MissingGear.GetComponent<Collider>().enabled = true;
		this.m_MissingGear.SetActive(true);
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0003ED8C File Offset: 0x0003CF8C
	public void TurnOffInitialLever()
	{
		this.m_Lever.OnInteracted -= this.HandleInitialLeverOnInteracted;
		this.m_Lever.SetActive(false);
		this.m_Lever.SetSingleInteraction(false);
		this.m_MissingGear.gameObject.SetActive(true);
		this.m_MissingGear.GetComponent<Collider>().enabled = false;
		this.m_MissingGear.SetActive(true);
		GameManager.Instance.UpdateObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_REPAIR_THE_BRIDGE", string.Empty, 0f, false, 0f));
		this.OnReady.Send(this);
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x0003EE2C File Offset: 0x0003D02C
	private void HandleInitialLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Lever.OnInteracted -= this.HandleInitialLeverOnInteracted;
		this.m_Lever.SetActive(false);
		this.m_Lever.SetSingleInteraction(false);
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_HenryClip03, "DIACH4/DIA_CH4_HENRY_03", false)).OnComplete += this.HandleInitialLeverDialogueOnComplete;
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0003EE94 File Offset: 0x0003D094
	private void HandleInitialLeverDialogueOnComplete(object sender, EventArgs e)
	{
		(sender as AudioObject).OnComplete -= this.HandleInitialLeverDialogueOnComplete;
		this.m_MissingGear.gameObject.SetActive(true);
		this.m_MissingGear.SetActive(true);
		GameManager.Instance.ShowObjective(ObjectiveDataVO.Create("OBJECTIVES/NEW_OBJECTIVE_HEADER", "OBJECTIVES/CH4_OBJECTIVE_REPAIR_THE_BRIDGE", string.Empty, 4f, false, 0f));
		this.OnReady.Send(this);
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x0003EF0C File Offset: 0x0003D10C
	private void HandleMissingGearOnInteracted(object sender, EventArgs e)
	{
		this.m_MissingGear.OnInteracted += this.HandleMissingGearOnInteracted;
		this.m_MissingGear.Dispose();
		this.m_ReplaceGear.SetActive(true);
		this.m_StartAudioSwitch.Play("gear_fit");
		this.m_Lever.OnInteracted += this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(true);
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0003EF7C File Offset: 0x0003D17C
	private void HandleLeverOnInteracted(object sender, EventArgs e)
	{
		this.m_Lever.OnInteracted -= this.HandleLeverOnInteracted;
		this.m_Lever.SetActive(false);
		GameManager.Instance.AudioManager.Play("Audio/SFX/SFX_Mainr_Power_Lever_Turn_On_01", AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Lever.transform.DOLocalRotate(new Vector3(-80f, 0f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack).OnComplete(delegate
		{
			this.m_Cart.OnComplete += this.HandleCartOnComplete;
			this.m_Cart.OnStart += this.HandleCartOnStart;
			this.m_Cart.OnStop += this.HandleCartOnStop;
			this.m_Cart.OnInteracted += this.HandleCartOnInteracted;
			this.m_Cart.OnBreakdown += this.HandleCartOnBreakdown;
			this.m_Cart.OnSmash += this.HandleCartOnSmash;
			this.m_Cart.CallCart(0f);
		});
	}

	// Token: 0x060009C5 RID: 2501 RVA: 0x0003F008 File Offset: 0x0003D208
	private void HandleCartOnSmash(object sender, EventArgs e)
	{
		this.m_Cart.OnSmash -= this.HandleCartOnSmash;
		this.KillGearSequence();
		this.m_CartAudioSwitch.Play("end");
		this.m_EndAudioSwitch.Play("stop");
		this.m_CartAudioSwitch.Stop("rope");
		this.m_StartAudioSwitch.Stop("running");
		this.m_EndAudioSwitch.Stop("running");
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0003F084 File Offset: 0x0003D284
	private void HandleCartOnBreakdown(object sender, EventArgs e)
	{
		this.m_Cart.OnBreakdown -= this.HandleCartOnBreakdown;
		GameManager.Instance.AudioManager.Play(this.m_MusicDanglingByAThread, AudioObjectType.MUSIC, 0, false);
		this.m_CartAudioSwitch.Play("breakdown");
	}

	// Token: 0x060009C7 RID: 2503 RVA: 0x0003F0D1 File Offset: 0x0003D2D1
	private void HandleCartOnInteracted(object sender, EventArgs e)
	{
		this.m_Cart.OnInteracted -= this.HandleCartOnInteracted;
		this.OnEnter.Send(this);
		this.m_CartAudioSwitch.Play("enter");
	}

	// Token: 0x060009C8 RID: 2504 RVA: 0x0003F108 File Offset: 0x0003D308
	private void HandleCartOnStart(object sender, EventArgs e)
	{
		this.m_StartAudioSwitch.Play("start");
		this.m_StartAudioSwitch.Play("running");
		this.m_CartAudioSwitch.Play("rope");
		this.m_EndAudioSwitch.Play("start");
		this.m_EndAudioSwitch.Play("running");
		this.RotateGears();
	}

	// Token: 0x060009C9 RID: 2505 RVA: 0x0003F16C File Offset: 0x0003D36C
	private void RotateGears()
	{
		this.ResetGearSequence();
		for (int i = 0; i < this.m_GearsPositive.Count; i++)
		{
			Transform transform = this.m_GearsPositive[i];
			this.m_GearSequence.Insert(0f, transform.DORotate(new Vector3(0f, 0f, (float)(36 * this.m_GearDirection)), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		}
		for (int j = 0; j < this.m_GearsNegative.Count; j++)
		{
			Transform transform2 = this.m_GearsNegative[j];
			this.m_GearSequence.Insert(0f, transform2.DORotate(new Vector3(0f, 0f, (float)(36 * -(float)this.m_GearDirection)), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear));
		}
		this.m_GearSequence.OnComplete(new TweenCallback(this.RotateGears));
	}

	// Token: 0x060009CA RID: 2506 RVA: 0x0003F258 File Offset: 0x0003D458
	private void HandleCartOnStop(object sender, EventArgs e)
	{
		this.m_StartAudioSwitch.Play("stop");
		this.m_StartAudioSwitch.Stop("running");
		this.m_EndAudioSwitch.Play("stop");
		this.m_EndAudioSwitch.Stop("running");
		this.StuckGears();
		this.m_GearDirection *= -1;
	}

	// Token: 0x060009CB RID: 2507 RVA: 0x0003F2BC File Offset: 0x0003D4BC
	private void StuckGears()
	{
		this.ResetGearSequence();
		for (int i = 0; i < this.m_GearsPositive.Count; i++)
		{
			Transform transform = this.m_GearsPositive[i];
			this.m_GearSequence.Insert(0f, transform.DORotate(new Vector3(0f, 0f, 12f), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		}
		for (int j = 0; j < this.m_GearsNegative.Count; j++)
		{
			Transform transform2 = this.m_GearsNegative[j];
			this.m_GearSequence.Insert(0f, transform2.DORotate(new Vector3(0f, 0f, -12f), 0.3f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		}
		this.m_GearSequence.SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x060009CC RID: 2508 RVA: 0x0003F391 File Offset: 0x0003D591
	private void KillGearSequence()
	{
		if (this.m_GearSequence != null)
		{
			this.m_GearSequence.Kill(false);
			this.m_GearSequence = null;
		}
	}

	// Token: 0x060009CD RID: 2509 RVA: 0x0003F3AE File Offset: 0x0003D5AE
	private void ResetGearSequence()
	{
		this.KillGearSequence();
		this.m_GearSequence = DOTween.Sequence();
	}

	// Token: 0x060009CE RID: 2510 RVA: 0x0003F3C1 File Offset: 0x0003D5C1
	private void HandleCartOnComplete(object sender, EventArgs e)
	{
		this.m_Cart.OnComplete -= this.HandleCartOnComplete;
		this.m_Railing.OnInteracted += this.HandleRailingOnInteracted;
		this.m_Railing.SetActive(true);
	}

	// Token: 0x060009CF RID: 2511 RVA: 0x0003F400 File Offset: 0x0003D600
	private void HandleRailingOnInteracted(object sender, EventArgs e)
	{
		this.m_Railing.OnInteracted -= this.HandleRailingOnInteracted;
		this.m_Railing.SetActive(false);
		this.m_CartAudioSwitch.Play("exit");
		Transform transform = GameManager.Instance.GameCamera.InitializeFreeRoamCam();
		GameManager.Instance.Player.transform.SetParent(null);
		GameManager.Instance.Player.transform.position = this.m_ExitTransform.position;
		Vector3 zero = Vector3.zero;
		zero.x = this.m_ExitTransform.eulerAngles.x;
		Vector3 zero2 = Vector3.zero;
		zero2.y = this.m_ExitTransform.localEulerAngles.y;
		GameManager.Instance.Player.LookRotation(Quaternion.Euler(zero2), Quaternion.Euler(zero));
		transform.DORotate(this.m_ExitTransform.eulerAngles, 2f, RotateMode.Fast).SetEase(Ease.InOutQuad);
		transform.DOMoveX(GameManager.Instance.Player.HeadContainer.position.x, 2f, false).SetEase(Ease.InOutQuad);
		transform.DOMoveY(GameManager.Instance.Player.HeadContainer.position.y, 2f, false).SetEase(Ease.InOutBack);
		transform.DOMoveZ(GameManager.Instance.Player.HeadContainer.position.z, 2.1f, false).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.ExitFreeRoamCam();
			this.OnComplete.Send(this);
		});
	}

	// Token: 0x060009D0 RID: 2512 RVA: 0x0003F58B File Offset: 0x0003D78B
	protected override void OnDisposed()
	{
		this.m_GearSequence.Kill(false);
		this.m_CartAudioSwitch = null;
		this.m_StartAudioSwitch = null;
		this.m_EndAudioSwitch = null;
		this.m_HenryClip03 = null;
		base.OnDisposed();
	}

	// Token: 0x040008B2 RID: 2226
	[Header("Bridge Machine")]
	[SerializeField]
	private CH4Cart m_Cart;

	// Token: 0x040008B3 RID: 2227
	[SerializeField]
	private Interactable m_Lever;

	// Token: 0x040008B4 RID: 2228
	[SerializeField]
	private Interactable m_Railing;

	// Token: 0x040008B5 RID: 2229
	[SerializeField]
	private Transform m_ExitTransform;

	// Token: 0x040008B6 RID: 2230
	[SerializeField]
	private Interactable m_MissingGear;

	// Token: 0x040008B7 RID: 2231
	[SerializeField]
	private GameObject m_ReplaceGear;

	// Token: 0x040008B8 RID: 2232
	[SerializeField]
	private List<Transform> m_GearsPositive;

	// Token: 0x040008B9 RID: 2233
	[SerializeField]
	private List<Transform> m_GearsNegative;

	// Token: 0x040008BA RID: 2234
	[Header("Audio")]
	[SerializeField]
	private Transform m_StartAudio;

	// Token: 0x040008BB RID: 2235
	[SerializeField]
	private Transform m_EndAudio;

	// Token: 0x040008BC RID: 2236
	[Header("Options")]
	[SerializeField]
	private bool m_DevTestEnabled;

	// Token: 0x040008BD RID: 2237
	private Sequence m_GearSequence;

	// Token: 0x040008BE RID: 2238
	private int m_GearDirection = 1;

	// Token: 0x040008BF RID: 2239
	private AudioClip m_HenryClip03;

	// Token: 0x040008C0 RID: 2240
	private AudioClip m_MusicDanglingByAThread;

	// Token: 0x040008C1 RID: 2241
	private S13Switch m_CartAudioSwitch;

	// Token: 0x040008C2 RID: 2242
	private S13Switch m_StartAudioSwitch;

	// Token: 0x040008C3 RID: 2243
	private S13Switch m_EndAudioSwitch;
}
