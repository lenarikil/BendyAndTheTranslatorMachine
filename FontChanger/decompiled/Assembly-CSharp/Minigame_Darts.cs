using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B6 RID: 438
public class Minigame_Darts : WinnableMiniGameBaseController
{
	// Token: 0x06001340 RID: 4928 RVA: 0x0006A5E8 File Offset: 0x000687E8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x0006A604 File Offset: 0x00068804
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		for (int i = this.ActiveDarts.Count - 1; i >= 0; i--)
		{
			this.ActiveDarts[i].Dispose();
		}
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x0006A646 File Offset: 0x00068846
	public override void BeginGameLoops()
	{
		this.m_DartCount = 0;
		this.m_Reloading = false;
		base.HeldObject.gameObject.SetActive(true);
		base.BeginGameLoops();
		GameManager.Instance.GameCamera.UnityDOF.manualDOF = false;
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x0006A682 File Offset: 0x00068882
	protected override void OnPickupObject()
	{
		this.m_AudioSwitch.Play("pickup");
		GameManager.Instance.GameCamera.UnityDOF.manualDOF = true;
		GameManager.Instance.GameCamera.UnityDOF.focalDistance = 10f;
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x0006A6C4 File Offset: 0x000688C4
	public override void Update()
	{
		base.Update();
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE && !this.m_Reloading)
		{
			this.m_TimeSinceStart += Time.deltaTime;
			this.m_ThrowForce = 0.75f * (1f + Mathf.Sin(6.28f * this.m_TimeSinceStart));
			base.HeldObject.localPosition = new Vector3(0f, 0f, 0.5f * -this.m_ThrowForce);
			if (PlayerInput.Attack())
			{
				this.m_DartCount++;
				this.m_Reloading = true;
				ThrowableObject throwableObject = Object.Instantiate<ThrowableObject>(this.m_ThrowableDart);
				throwableObject.transform.position = base.HeldObject.position;
				throwableObject.transform.eulerAngles = GameManager.Instance.GameCamera.FreeRoamCam.eulerAngles;
				throwableObject.gameObject.SetActive(true);
				throwableObject.Initialize(throwableObject.WeaponInfo, throwableObject.transform.forward * throwableObject.Force, false);
				throwableObject.OnHit += this.HandleDartOnHit;
				throwableObject.Throw();
				this.ActiveDarts.Add(throwableObject);
				base.HeldObject.gameObject.SetActive(false);
				base.HeldObject.localPosition += new Vector3(0f, -5f, 0f);
				this.Reload();
				this.m_AudioSwitch.Play("fire");
			}
		}
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x0006A84E File Offset: 0x00068A4E
	private void HandleDartOnHit(object sender, EventArgs e)
	{
		ThrowableObject throwableObject = sender as ThrowableObject;
		throwableObject.OnHit -= this.HandleDartOnHit;
		throwableObject.HitPlaySoundSimple();
		this.m_AudioSwitch.Stop("fire");
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x0006A87D File Offset: 0x00068A7D
	public override void AddScore(int Ammount)
	{
		base.AddScore(Ammount);
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x0006A886 File Offset: 0x00068A86
	protected override void ForceExitGame()
	{
		this.ExitGameSequence.Kill(false);
		base.ForceExitGame();
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x0006A89A File Offset: 0x00068A9A
	protected override void OnPlaceObject()
	{
		this.m_AudioSwitch.Play("drop");
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x0006A8AC File Offset: 0x00068AAC
	private void Reload()
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			if (this.m_DartCount >= this.m_DartMax)
			{
				this.m_DartCount = 0;
				this.ExitGameSequence = DOTween.Sequence();
				this.ExitGameSequence.InsertCallback(2f, delegate
				{
					base.SetState(WinnableMiniGameBaseController.MiniGameState.INACTIVE);
					base.ExitGame();
				});
				return;
			}
			Sequence sequence = DOTween.Sequence();
			float num = 1f;
			sequence.InsertCallback(num, delegate
			{
				base.HeldObject.gameObject.SetActive(true);
			});
			sequence.Insert(num, base.HeldObject.DOLocalMove(Vector3.zero, 0.5f, false).SetEase(Ease.OutQuad));
			num += 0.5f;
			sequence.InsertCallback(num, delegate
			{
				this.m_Reloading = false;
			});
		}
	}

	// Token: 0x04001236 RID: 4662
	[Header("Object References")]
	[SerializeField]
	private ThrowableObject m_ThrowableDart;

	// Token: 0x04001237 RID: 4663
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x04001238 RID: 4664
	private int m_DartCount;

	// Token: 0x04001239 RID: 4665
	private int m_DartMax = 3;

	// Token: 0x0400123A RID: 4666
	private float m_ThrowForce;

	// Token: 0x0400123B RID: 4667
	private float m_TimeSinceStart;

	// Token: 0x0400123C RID: 4668
	public IHittable[] RingColliders;

	// Token: 0x0400123D RID: 4669
	private bool m_Reloading;

	// Token: 0x0400123E RID: 4670
	private S13Switch m_AudioSwitch;

	// Token: 0x0400123F RID: 4671
	private List<ThrowableObject> ActiveDarts = new List<ThrowableObject>();
}
