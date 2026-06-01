using System;
using DG.Tweening;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B5 RID: 437
public class Minigame_BallWheel : WinnableMiniGameBaseController
{
	// Token: 0x06001337 RID: 4919 RVA: 0x0006A406 File Offset: 0x00068606
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001338 RID: 4920 RVA: 0x0006A40E File Offset: 0x0006860E
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x0006A41C File Offset: 0x0006861C
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x0006A424 File Offset: 0x00068624
	public override void Update()
	{
		base.Update();
		this.Wheel1.Rotate(0f, 1f, 0f);
		this.Wheel2.Rotate(0f, -0.4f, 0f);
		this.Wheel3.Rotate(0f, 0.8f, 0f);
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE && !this.m_Reloading)
		{
			this.m_TimeSinceStart += Time.deltaTime;
			if (PlayerInput.Attack())
			{
				Object.Instantiate<GameObject>(this.m_BallObject, GameManager.Instance.GameCamera.transform.position, GameManager.Instance.GameCamera.transform.rotation).SetActive(true);
				this.m_Reloading = true;
				this.ThrowSequence();
			}
		}
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x0006A4F5 File Offset: 0x000686F5
	public override void AddScore(int Ammount)
	{
		base.AddScore(Ammount);
		this.m_CurrentScore += (float)Ammount;
		this.TestWinGame();
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x0006A513 File Offset: 0x00068713
	private void TestWinGame()
	{
		float currentScore = this.m_CurrentScore;
		float winScore = this.m_WinScore;
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x0006A524 File Offset: 0x00068724
	public void ThrowSequence()
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			Sequence sequence = DOTween.Sequence();
			float num = 0f;
			sequence.Insert(num, base.HeldObject.DOLocalMove(new Vector3(0f, -5f, 5f), 0.2f, false).SetEase(Ease.OutQuad));
			num += 0.2f;
			sequence.Insert(num, base.HeldObject.DOLocalMove(new Vector3(0f, 0f, 0f), 0.2f, false).SetEase(Ease.OutQuad));
			num += 0.2f;
			sequence.InsertCallback(num + 0.1f, delegate
			{
				this.m_Reloading = false;
			});
		}
	}

	// Token: 0x0400122E RID: 4654
	[Header("Ball Toss Props")]
	[SerializeField]
	private GameObject m_BallObject;

	// Token: 0x0400122F RID: 4655
	[SerializeField]
	private Transform Wheel1;

	// Token: 0x04001230 RID: 4656
	[SerializeField]
	private Transform Wheel2;

	// Token: 0x04001231 RID: 4657
	[SerializeField]
	private Transform Wheel3;

	// Token: 0x04001232 RID: 4658
	[SerializeField]
	private float m_CurrentScore;

	// Token: 0x04001233 RID: 4659
	[SerializeField]
	private float m_WinScore;

	// Token: 0x04001234 RID: 4660
	private float m_TimeSinceStart;

	// Token: 0x04001235 RID: 4661
	private bool m_Reloading;
}
