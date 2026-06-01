using System;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B7 RID: 439
public class Minigame_Hammer : WinnableMiniGameBaseController
{
	// Token: 0x0600134E RID: 4942 RVA: 0x0006A9A6 File Offset: 0x00068BA6
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AliceHavingFunClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH4/Alice/DIA_CH4_ALICE_HAVING_FUN");
		this.m_AudioSwitch = this.m_AudioProxy.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x0006A9D4 File Offset: 0x00068BD4
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x0006A9E2 File Offset: 0x00068BE2
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x0006A9EA File Offset: 0x00068BEA
	protected override void OnPickupObject()
	{
		base.OnPickupObject();
		this.m_AudioSwitch.Play("pickup");
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x0006AA04 File Offset: 0x00068C04
	public override void Update()
	{
		base.Update();
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE && this.m_GameReset)
		{
			this.m_TimeSinceStart += Time.deltaTime;
			this.m_HammerStrength = 0.5f * (1f + Mathf.Sin(6.28f * this.m_TimeSinceStart));
			base.HeldObject.localRotation = Quaternion.Euler(-35f * this.m_HammerStrength, 0f, 0f);
			if (PlayerInput.Attack())
			{
				this.m_CurrentTry++;
				this.m_ClickValue = this.m_HammerStrength;
				this.m_GameReset = false;
				this.DOHammerHit();
			}
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x0006AAB8 File Offset: 0x00068CB8
	public void DOHammerHit()
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			float num = 0.5f * this.m_ClickValue + 0.1f;
			Vector3 vector = Vector3.Lerp(this.m_BellBottom.localPosition, this.m_BellTop.localPosition, this.m_ClickValue);
			Sequence sequence = DOTween.Sequence();
			float num2 = 0f;
			sequence.Insert(num2, base.HeldObject.DOLocalRotate(new Vector3(90f, 0f, 0f), 0.2f, RotateMode.Fast).SetEase(Ease.InQuad));
			sequence.InsertCallback(num2, delegate
			{
				this.m_AudioSwitch.Play("swing");
			});
			num2 += 0.2f;
			sequence.Insert(num2, base.HeldObject.DOLocalRotate(new Vector3(-35f * this.m_ClickValue, 0f, 0f), 0.3f, RotateMode.Fast).SetEase(Ease.InOutQuad));
			sequence.InsertCallback(num2, delegate
			{
				this.m_AudioSwitch.Play("hit");
			});
			sequence.Insert(num2, this.m_Bell.DOLocalMove(vector, num, false).SetEase(Ease.OutQuad));
			sequence.InsertCallback(num2, delegate
			{
				this.m_AudioSwitch.Play("slide");
			});
			sequence.Insert(num2, this.m_Button.DOLocalMoveY(-this.m_ClickValue, 0.15f, false).SetEase(Ease.Linear));
			sequence.Insert(num2 + 0.15f, this.m_Button.DOLocalMoveY(0f, 0.5f, false).SetEase(Ease.InOutQuad));
			num2 += num;
			sequence.InsertCallback(num2, new TweenCallback(this.CheckBellHit));
			sequence.Insert(num2, this.m_Bell.DOLocalMove(this.m_BellBottom.localPosition, num, false).SetEase(Ease.InQuad));
			num2 += num;
			sequence.InsertCallback(num2 - 0.1f, delegate
			{
				this.m_AudioSwitch.Play("reset");
			});
			sequence.OnComplete(new TweenCallback(this.CheckBellWinAndReset));
		}
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x0006AC9C File Offset: 0x00068E9C
	private void CheckBellHit()
	{
		if (this.m_ClickValue > 0.9f)
		{
			this.m_AudioSwitch.Play("bell");
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.WASTING_TIME);
		}
	}

	// Token: 0x06001355 RID: 4949 RVA: 0x0006ACCC File Offset: 0x00068ECC
	private void CheckBellWinAndReset()
	{
		this.m_GameReset = true;
		if (this.m_ClickValue > 0.9f)
		{
			if (!this.m_HasHadFun)
			{
				this.m_HasHadFun = true;
				GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_AliceHavingFunClip, "DIACH4/DIA_CH4_ALICE_HAVING_FUN", false));
			}
			this.FinishGame();
			return;
		}
		if (this.m_CurrentTry >= this.m_TryMax)
		{
			this.FinishGame();
		}
	}

	// Token: 0x06001356 RID: 4950 RVA: 0x0006AD33 File Offset: 0x00068F33
	protected override void OnPlaceObject()
	{
		base.OnPlaceObject();
		this.m_AudioSwitch.Play("drop");
	}

	// Token: 0x06001357 RID: 4951 RVA: 0x0006AD4B File Offset: 0x00068F4B
	private void FinishGame()
	{
		this.m_GameReset = true;
		this.m_ClickValue = 0f;
		this.m_CurrentTry = 0;
		base.SetState(WinnableMiniGameBaseController.MiniGameState.INACTIVE);
		base.ExitGame();
	}

	// Token: 0x06001358 RID: 4952 RVA: 0x0006AD73 File Offset: 0x00068F73
	protected override void OnDisposed()
	{
		this.m_AudioSwitch = null;
		this.m_AliceHavingFunClip = null;
		base.OnDisposed();
	}

	// Token: 0x04001240 RID: 4672
	[Header("Bell")]
	[SerializeField]
	private Transform m_Bell;

	// Token: 0x04001241 RID: 4673
	[SerializeField]
	private Transform m_BellBottom;

	// Token: 0x04001242 RID: 4674
	[SerializeField]
	private Transform m_BellTop;

	// Token: 0x04001243 RID: 4675
	[Header("Button")]
	[SerializeField]
	private Transform m_Button;

	// Token: 0x04001244 RID: 4676
	[Header("Audio")]
	[SerializeField]
	private Transform m_AudioProxy;

	// Token: 0x04001245 RID: 4677
	private S13Switch m_AudioSwitch;

	// Token: 0x04001246 RID: 4678
	private int m_CurrentTry;

	// Token: 0x04001247 RID: 4679
	private int m_TryMax = 3;

	// Token: 0x04001248 RID: 4680
	private float m_HammerStrength;

	// Token: 0x04001249 RID: 4681
	private float m_ClickValue;

	// Token: 0x0400124A RID: 4682
	private float m_TimeSinceStart;

	// Token: 0x0400124B RID: 4683
	private bool m_GameReset = true;

	// Token: 0x0400124C RID: 4684
	private bool m_HasHadFun;

	// Token: 0x0400124D RID: 4685
	private AudioClip m_AliceHavingFunClip;
}
