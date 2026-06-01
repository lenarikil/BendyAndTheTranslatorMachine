using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B8 RID: 440
public class Minigame_ShootingGallery : WinnableMiniGameBaseController
{
	// Token: 0x0600135E RID: 4958 RVA: 0x0006ADE8 File Offset: 0x00068FE8
	public override void Init()
	{
		base.Init();
		List<int[]> gameOrder = this.m_GameOrder;
		int[] array = new int[10];
		array[1] = 1;
		array[6] = 2;
		gameOrder.Add(array);
		this.m_GameOrder.Add(new int[] { 0, 0, 0, 2, 0, 0, 0, 0, 0, 1 });
		List<int[]> gameOrder2 = this.m_GameOrder;
		int[] array2 = new int[10];
		array2[3] = 1;
		array2[6] = 1;
		gameOrder2.Add(array2);
		this.m_GameOrder.Add(new int[] { 1, 0, 1, 0, 0, 1, 2, 0, 0, 0 });
		List<int[]> gameOrder3 = this.m_GameOrder;
		int[] array3 = new int[10];
		array3[4] = 2;
		array3[7] = 2;
		gameOrder3.Add(array3);
		this.m_GameOrder.Add(new int[] { 0, 1, 0, 0, 0, 1, 0, 0, 1, 0 });
		this.m_GameOrder.Add(new int[] { 1, 0, 0, 1, 0, 0, 0, 0, 0, 2 });
		this.m_GameOrder.Add(new int[] { 0, 0, 1, 0, 0, 0, 1, 0, 1, 0 });
		this.m_GameOrder.Add(new int[] { 0, 0, 0, 0, 1, 0, 0, 1, 0, 1 });
		this.m_GameOrder.Add(new int[] { 0, 0, 1, 0, 0, 1, 0, 0, 2, 0 });
	}

	// Token: 0x0600135F RID: 4959 RVA: 0x0006AF14 File Offset: 0x00069114
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_Targets.Length; i++)
		{
			CH4FairGameTarget ch4FairGameTarget = this.m_Targets[i];
			this.m_AllTargets.Add(ch4FairGameTarget.HitCollider, ch4FairGameTarget);
		}
		this.m_InteractGameStart.gameObject.SetActive(false);
		this.m_BoothGate.localEulerAngles = new Vector3(90f, 0f, 0f);
		this.m_MusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH4/MUS_letsplay_loop");
		this.m_AudioSwitch = this.m_AudioPosition.GetComponentInChildren<S13Switch>();
		this.m_AudioSimple = this.m_BoothGate.GetComponentInChildren<S13ObjectSimple>();
	}

	// Token: 0x06001360 RID: 4960 RVA: 0x0006AFBC File Offset: 0x000691BC
	public void Activate()
	{
		this.m_AudioSimple.Play();
		this.m_BoothGate.DOLocalRotate(new Vector3(-90f, 0f, 0f), 3f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad);
		DOTween.Sequence().InsertCallback(0.65f, delegate
		{
			this.m_InteractGameStart.gameObject.SetActive(true);
		});
	}

	// Token: 0x06001361 RID: 4961 RVA: 0x0006B01C File Offset: 0x0006921C
	public void ForceOpen()
	{
		this.m_BoothGate.localEulerAngles = new Vector3(0f, 0f, 0f);
		this.m_InteractGameStart.gameObject.SetActive(true);
	}

	// Token: 0x06001362 RID: 4962 RVA: 0x0006B04E File Offset: 0x0006924E
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		this.m_CurrentScore = 0;
		this.m_CurrentShotCount = this.m_TotalShotCount;
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001363 RID: 4963 RVA: 0x0006B070 File Offset: 0x00069270
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_MusicClip, AudioObjectType.MUSIC, -1, false);
		if (this.m_Meter.localPosition != this.m_MeterStart.localPosition)
		{
			this.m_Meter.DOLocalMove(this.m_MeterStart.localPosition, 1f, false).SetEase(Ease.Linear);
			Sequence sequence = DOTween.Sequence();
			int num = 1;
			float num2 = 0f;
			for (int i = 0; i < 8; i++)
			{
				sequence.Insert(num2, this.m_Meter.DOLocalRotate(new Vector3(0f, 0f, 8f * (float)num), 0.125f, RotateMode.Fast).SetEase(Ease.Linear));
				num2 += 0.125f;
				num *= -1;
			}
		}
		this.ResetGameSequence();
		if (base.CurrentState != WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			return;
		}
		for (int j = 0; j < this.m_Targets.Length; j++)
		{
			this.m_GameSequence.Insert(0f, this.m_Targets[j].Setup());
		}
		this.m_GameSequence.InsertCallback(1.5f, delegate
		{
		});
		this.m_GameSequence.OnComplete(delegate
		{
			this.DOGameSequence(0);
		});
	}

	// Token: 0x06001364 RID: 4964 RVA: 0x0006B1CB File Offset: 0x000693CB
	protected override void OnPickupObject()
	{
		this.m_AudioSwitch.Play("pickup");
	}

	// Token: 0x06001365 RID: 4965 RVA: 0x0006B1E0 File Offset: 0x000693E0
	public override void Update()
	{
		base.Update();
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE && !this.m_IsReloading && PlayerInput.Attack() && this.m_CurrentShotCount > 0)
		{
			this.m_IsReloading = true;
			this.m_AudioSwitch.Play("fire");
			if (Physics.Raycast(GameManager.Instance.GameCamera.transform.position, GameManager.Instance.GameCamera.transform.forward, out this.hit, 100f))
			{
				Collider collider = this.hit.collider;
				if (this.m_AllTargets.ContainsKey(collider))
				{
					CH4FairGameTarget ch4FairGameTarget = this.m_AllTargets[collider];
					ch4FairGameTarget.Hit();
					if (ch4FairGameTarget.IsBad)
					{
						this.m_CurrentScore--;
						if (this.m_CurrentScore <= 0)
						{
							this.m_CurrentScore = 0;
						}
						this.m_AudioSwitch.Play("bad");
					}
					else
					{
						this.m_CurrentScore++;
						this.m_AudioSwitch.Play("good");
					}
					Vector3 vector = Vector3.Lerp(this.m_MeterStart.localPosition, this.m_MeterEnd.localPosition, (float)this.m_CurrentScore / (float)this.m_HighScore);
					this.m_Meter.DOKill(false);
					this.m_Meter.DOLocalMove(vector, 0.35f, false).SetEase(Ease.InOutQuad);
					Sequence sequence = DOTween.Sequence();
					int num = 1;
					float num2 = 0f;
					for (int i = 0; i < 4; i++)
					{
						sequence.Insert(num2, this.m_Meter.DOLocalRotate(new Vector3(0f, 0f, 8f * (float)num), 0.125f, RotateMode.Fast).SetEase(Ease.Linear));
						num2 += 0.125f;
						num *= -1;
					}
				}
			}
			this.m_CurrentShotCount--;
			this.DOReload();
		}
	}

	// Token: 0x06001366 RID: 4966 RVA: 0x0006B3C4 File Offset: 0x000695C4
	private void DOReload()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0.01f;
		sequence.Insert(num, base.HeldObject.DOLocalMoveY(-0.25f, 0.06f, false).SetEase(Ease.InOutQuad));
		num += 0.1f;
		sequence.Insert(num, base.HeldObject.DOLocalMoveY(0f, 0.06f, false).SetEase(Ease.InOutQuad));
		num += 0.1f;
		sequence.InsertCallback(num, delegate
		{
			this.m_IsReloading = false;
		});
	}

	// Token: 0x06001367 RID: 4967 RVA: 0x0006B448 File Offset: 0x00069648
	public void DOGameSequence(int index = 0)
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.INACTIVE)
		{
			return;
		}
		if (index >= this.m_GameOrder.Count)
		{
			this.GameComplete();
			return;
		}
		this.m_AudioSwitch.Play("reset");
		this.ResetGameSequence();
		float num = 0f;
		for (int i = 0; i < this.m_GameOrder[index].Length; i++)
		{
			int num2 = this.m_GameOrder[index][i];
			if (num2 == 1 || num2 == 2)
			{
				CH4FairGameTarget ch4FairGameTarget = this.m_Targets[i];
				this.m_GameSequence.InsertCallback(num, new TweenCallback(ch4FairGameTarget.EnableCollider));
				this.m_GameSequence.Insert(num, (num2 == 1) ? ch4FairGameTarget.DOShowGood() : ch4FairGameTarget.DOShowBad());
				this.m_GameSequence.Insert(num + 1.6f, ch4FairGameTarget.DOHide());
				this.m_GameSequence.InsertCallback(num + 1.7f, new TweenCallback(ch4FairGameTarget.DisableCollider));
			}
		}
		this.m_GameSequence.OnComplete(delegate
		{
			this.DOGameSequence(index + 1);
		});
	}

	// Token: 0x06001368 RID: 4968 RVA: 0x0006B580 File Offset: 0x00069780
	private void GameComplete()
	{
		if (this.m_CurrentScore >= this.m_HighScore || this.m_CurrentScore >= this.m_WinScore)
		{
			S13AudioManager.Instance.PlayAudio("sfx_fair_game_win");
			if (this.m_CurrentScore >= this.m_HighScore)
			{
				base.DebugLog("[ACHIEVEMENT] - Shooting Gallery");
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.BULLS_EYE);
			}
			base.SendOnWin();
		}
		else
		{
			S13AudioManager.Instance.PlayAudio("sfx_fair_game_lose");
		}
		base.SetState(WinnableMiniGameBaseController.MiniGameState.INACTIVE);
		base.ExitGame();
	}

	// Token: 0x06001369 RID: 4969 RVA: 0x0006B606 File Offset: 0x00069806
	protected override void OnPlaceObject()
	{
		this.m_AudioSwitch.Play("drop");
	}

	// Token: 0x0600136A RID: 4970 RVA: 0x0006B618 File Offset: 0x00069818
	private void KillGameSequence()
	{
		if (this.m_GameSequence != null)
		{
			this.m_GameSequence.Kill(false);
			this.m_GameSequence = null;
		}
	}

	// Token: 0x0600136B RID: 4971 RVA: 0x0006B635 File Offset: 0x00069835
	private void ResetGameSequence()
	{
		this.KillGameSequence();
		this.m_GameSequence = DOTween.Sequence();
	}

	// Token: 0x0600136C RID: 4972 RVA: 0x0006B648 File Offset: 0x00069848
	protected override void OnDisposed()
	{
		this.KillGameSequence();
		this.m_MusicClip = null;
		this.m_AudioSwitch = null;
		this.m_AudioSimple = null;
		base.OnDisposed();
	}

	// Token: 0x0400124E RID: 4686
	[Header("Startup Lights")]
	[SerializeField]
	private Transform m_BoothGate;

	// Token: 0x0400124F RID: 4687
	[Header("Startup Lights")]
	[SerializeField]
	private LightFixtureController[] m_Lights;

	// Token: 0x04001250 RID: 4688
	[Header("Target Objects")]
	[SerializeField]
	private CH4FairGameTarget[] m_Targets;

	// Token: 0x04001251 RID: 4689
	[Header("Meter")]
	[SerializeField]
	private Transform m_Meter;

	// Token: 0x04001252 RID: 4690
	[SerializeField]
	private Transform m_MeterStart;

	// Token: 0x04001253 RID: 4691
	[SerializeField]
	private Transform m_MeterEnd;

	// Token: 0x04001254 RID: 4692
	[Header("Game Rules")]
	[SerializeField]
	private Transform m_AudioPosition;

	// Token: 0x04001255 RID: 4693
	[SerializeField]
	private int m_HighScore;

	// Token: 0x04001256 RID: 4694
	[SerializeField]
	private int m_WinScore;

	// Token: 0x04001257 RID: 4695
	[SerializeField]
	private int m_TotalShotCount;

	// Token: 0x04001258 RID: 4696
	private RaycastHit hit;

	// Token: 0x04001259 RID: 4697
	private Dictionary<Collider, CH4FairGameTarget> m_AllTargets = new Dictionary<Collider, CH4FairGameTarget>();

	// Token: 0x0400125A RID: 4698
	private Sequence m_GameSequence;

	// Token: 0x0400125B RID: 4699
	private List<int[]> m_GameOrder = new List<int[]>();

	// Token: 0x0400125C RID: 4700
	private bool m_IsReloading;

	// Token: 0x0400125D RID: 4701
	private int m_CurrentScore;

	// Token: 0x0400125E RID: 4702
	private int m_CurrentShotCount;

	// Token: 0x0400125F RID: 4703
	private AudioClip m_MusicClip;

	// Token: 0x04001260 RID: 4704
	private S13Switch m_AudioSwitch;

	// Token: 0x04001261 RID: 4705
	private S13ObjectSimple m_AudioSimple;
}
