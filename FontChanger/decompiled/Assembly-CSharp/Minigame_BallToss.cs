using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B4 RID: 436
public class Minigame_BallToss : WinnableMiniGameBaseController
{
	// Token: 0x06001324 RID: 4900 RVA: 0x00069D4D File Offset: 0x00067F4D
	public override void Init()
	{
		base.Init();
		this.m_AchievementAmount = this.m_Bottles.Length;
		this.m_WinAmount = 5;
	}

	// Token: 0x06001325 RID: 4901 RVA: 0x00069D6C File Offset: 0x00067F6C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_InteractGameStart.gameObject.SetActive(false);
		this.m_BoothGate.localEulerAngles = new Vector3(90f, 0f, 0f);
		this.m_AudioSimple = this.m_BoothGate.GetComponentInChildren<S13ObjectSimple>();
		this.m_AudioSwitch = this.m_AudioPosition.GetComponentInChildren<S13Switch>();
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_letsplay_loop");
	}

	// Token: 0x06001326 RID: 4902 RVA: 0x00069DE8 File Offset: 0x00067FE8
	public void Activate()
	{
		this.m_AudioSimple.Play();
		this.m_BoothGate.DOLocalRotate(new Vector3(-90f, 0f, 0f), 3f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad);
		DOTween.Sequence().InsertCallback(0.65f, delegate
		{
			this.m_InteractGameStart.gameObject.SetActive(true);
		});
		for (int i = 0; i < this.m_Bottles.Length; i++)
		{
			this.m_Bottles[i].OnHit += this.HandleBottleOnHit;
		}
	}

	// Token: 0x06001327 RID: 4903 RVA: 0x00069E74 File Offset: 0x00068074
	public void ForceOpen()
	{
		this.m_BoothGate.localEulerAngles = new Vector3(0f, 0f, 0f);
		this.m_InteractGameStart.gameObject.SetActive(true);
		for (int i = 0; i < this.m_Bottles.Length; i++)
		{
			this.m_Bottles[i].OnHit += this.HandleBottleOnHit;
		}
	}

	// Token: 0x06001328 RID: 4904 RVA: 0x00069EDD File Offset: 0x000680DD
	private void HandleBottleOnHit(object sender, EventArgs e)
	{
		this.m_Score++;
	}

	// Token: 0x06001329 RID: 4905 RVA: 0x00069EF0 File Offset: 0x000680F0
	public override void HandleGameStartupSequence()
	{
		this.m_BallCount = 0;
		this.m_Score = 0;
		this.m_Reloading = false;
		base.HeldObject.gameObject.SetActive(true);
		for (int i = 0; i < this.m_Balls.Count; i++)
		{
			Object.Destroy(this.m_Balls[i].gameObject);
		}
		this.m_Balls.Clear();
		for (int j = 0; j < this.m_Bottles.Length; j++)
		{
			this.m_Bottles[j].Reset();
		}
		base.HandleGameStartupSequence();
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x0600132A RID: 4906 RVA: 0x00069F86 File Offset: 0x00068186
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_MusicClip, AudioObjectType.MUSIC, -1, false);
	}

	// Token: 0x0600132B RID: 4907 RVA: 0x00069FAC File Offset: 0x000681AC
	protected override void OnPickupObject()
	{
		this.m_AudioSwitch.Play("pickup");
	}

	// Token: 0x0600132C RID: 4908 RVA: 0x00069FBE File Offset: 0x000681BE
	protected override void OnPlaceObject()
	{
		this.m_AudioSwitch.Play("drop");
	}

	// Token: 0x0600132D RID: 4909 RVA: 0x00069FD0 File Offset: 0x000681D0
	public override void Update()
	{
		base.Update();
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE && !this.m_Reloading)
		{
			this.m_TimeSinceStart += Time.deltaTime;
			this.m_ThrowForce = 0.8f * (1f + Mathf.Sin(6.28f * this.m_TimeSinceStart));
			base.HeldObject.localPosition = new Vector3(0f, 0.25f * -this.m_ThrowForce, 0f);
			if (PlayerInput.Attack())
			{
				this.m_Reloading = true;
				this.m_AudioSwitch.Play("toss");
				Rigidbody rigidbody = Object.Instantiate<Rigidbody>(this.m_BallObject);
				rigidbody.transform.position = base.HeldObject.position;
				rigidbody.transform.eulerAngles = GameManager.Instance.GameCamera.transform.eulerAngles;
				rigidbody.gameObject.SetActive(true);
				rigidbody.velocity = 25f * this.m_ThrowForce * rigidbody.transform.forward + rigidbody.transform.up * 8f - rigidbody.transform.right;
				rigidbody.AddTorque(new Vector3(Random.Range(500f, 1000f), Random.Range(500f, 1000f), Random.Range(500f, 1000f)), ForceMode.Impulse);
				this.m_LastBallPosition = base.HeldObject.localPosition;
				base.HeldObject.gameObject.SetActive(false);
				base.HeldObject.localPosition += new Vector3(0f, -5f, 0f);
				this.m_Balls.Add(rigidbody);
				this.m_BallCount++;
				SimpleOnHit component = rigidbody.GetComponent<SimpleOnHit>();
				if (component != null)
				{
					component.OnHit += this.HandleBallOnHit;
					component.OnHitGeneric += this.HandleBallOnHitGeneric;
				}
				this.ThrowSequence();
			}
		}
	}

	// Token: 0x0600132E RID: 4910 RVA: 0x0006A1E9 File Offset: 0x000683E9
	private void HandleBallOnHit(object sender, EventArgs e)
	{
		(sender as SimpleOnHit).OnHit -= this.HandleBallOnHit;
		(sender as SimpleOnHit).OnHit -= this.HandleBallOnHitGeneric;
		this.m_AudioSwitch.Play("hit");
	}

	// Token: 0x0600132F RID: 4911 RVA: 0x0006A229 File Offset: 0x00068429
	private void HandleBallOnHitGeneric(object sender, EventArgs e)
	{
		(sender as SimpleOnHit).OnHit -= this.HandleBallOnHit;
		(sender as SimpleOnHit).OnHit -= this.HandleBallOnHitGeneric;
		this.m_AudioSwitch.Play("bounce");
	}

	// Token: 0x06001330 RID: 4912 RVA: 0x0006A26C File Offset: 0x0006846C
	public void ThrowSequence()
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.INACTIVE)
		{
			return;
		}
		if (this.m_BallCount >= this.m_BallLimit)
		{
			this.ExitGameSequence = DOTween.Sequence().InsertCallback(3.5f, delegate
			{
				if (this.m_Score >= this.m_WinAmount || this.m_Score >= this.m_AchievementAmount)
				{
					S13AudioManager.Instance.PlayAudio("sfx_fair_game_win");
					if (this.m_Score >= this.m_AchievementAmount)
					{
						base.DebugLog("[ACHIEVEMENT] - Ball Toss");
						GameManager.Instance.AchievementManager.SetAchievement(AchievementName.CALL_THE_MILK_MAN);
					}
					base.SendOnWin();
				}
				else
				{
					S13AudioManager.Instance.PlayAudio("sfx_fair_game_lose");
				}
				base.SetState(WinnableMiniGameBaseController.MiniGameState.INACTIVE);
				base.ExitGame();
			});
			return;
		}
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			Sequence sequence = DOTween.Sequence();
			float num = 1f;
			sequence.InsertCallback(num, delegate
			{
				base.HeldObject.gameObject.SetActive(true);
			});
			sequence.Insert(num, base.HeldObject.DOLocalMove(this.m_LastBallPosition, 0.5f, false).SetEase(Ease.OutQuad));
			num += 0.5f;
			sequence.InsertCallback(num, delegate
			{
				this.m_Reloading = false;
			});
		}
	}

	// Token: 0x06001331 RID: 4913 RVA: 0x0006A31A File Offset: 0x0006851A
	protected override void OnDisposed()
	{
		this.m_MusicClip = null;
		this.m_AudioSimple = null;
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x0400121D RID: 4637
	[Header("Startup Lights")]
	[SerializeField]
	private Transform m_BoothGate;

	// Token: 0x0400121E RID: 4638
	[Header("Ball Toss Props")]
	[SerializeField]
	private CH4FairGameBottle[] m_Bottles;

	// Token: 0x0400121F RID: 4639
	[SerializeField]
	private Rigidbody m_BallObject;

	// Token: 0x04001220 RID: 4640
	[Header("Audio")]
	[SerializeField]
	private Transform m_AudioPosition;

	// Token: 0x04001221 RID: 4641
	private int m_WinAmount;

	// Token: 0x04001222 RID: 4642
	private int m_AchievementAmount;

	// Token: 0x04001223 RID: 4643
	private int m_Score;

	// Token: 0x04001224 RID: 4644
	private float m_ThrowForce;

	// Token: 0x04001225 RID: 4645
	private float m_TimeSinceStart;

	// Token: 0x04001226 RID: 4646
	private int m_BallLimit = 3;

	// Token: 0x04001227 RID: 4647
	private int m_BallCount;

	// Token: 0x04001228 RID: 4648
	private bool m_Reloading;

	// Token: 0x04001229 RID: 4649
	private Vector3 m_LastBallPosition;

	// Token: 0x0400122A RID: 4650
	private List<Rigidbody> m_Balls = new List<Rigidbody>();

	// Token: 0x0400122B RID: 4651
	private AudioClip m_MusicClip;

	// Token: 0x0400122C RID: 4652
	private S13Switch m_AudioSwitch;

	// Token: 0x0400122D RID: 4653
	private S13ObjectSimple m_AudioSimple;
}
