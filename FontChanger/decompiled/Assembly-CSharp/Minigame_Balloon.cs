using System;
using DG.Tweening;
using TMG.Controls;
using UnityEngine;

// Token: 0x020001B3 RID: 435
public class Minigame_Balloon : WinnableMiniGameBaseController
{
	// Token: 0x0600131E RID: 4894 RVA: 0x00069ABE File Offset: 0x00067CBE
	public override void Init()
	{
		base.Init();
		this.m_ParticleModule = this.m_InkParticles.emission;
	}

	// Token: 0x0600131F RID: 4895 RVA: 0x00069AD7 File Offset: 0x00067CD7
	public override void HandleGameStartupSequence()
	{
		base.HandleGameStartupSequence();
		base.HandleOnPrepHeldObject();
	}

	// Token: 0x06001320 RID: 4896 RVA: 0x00069AE5 File Offset: 0x00067CE5
	public override void BeginGameLoops()
	{
		base.BeginGameLoops();
		this.Sequence_DoTargetMove();
	}

	// Token: 0x06001321 RID: 4897 RVA: 0x00069AF4 File Offset: 0x00067CF4
	public override void Update()
	{
		base.Update();
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			if (PlayerInput.AttackHold())
			{
				if (Physics.Raycast(this.m_ShootTransform.position, this.m_ShootTransform.forward, out this.m_hit))
				{
					Debug.Log(this.m_hit.transform.name);
					this.m_ParticleModule.rateOverTime = 20f;
					if (this.m_hit.collider == this.m_TargetCollider)
					{
						this.m_CurrentBalloonScale += this.m_IncreaseValue * 1.5f * Time.deltaTime;
						Debug.Log("HIT " + this.m_CurrentBalloonScale.ToString());
						if (this.m_CurrentBalloonScale >= this.m_WinScale)
						{
						}
					}
				}
			}
			else
			{
				this.m_ParticleModule.rateOverTime = 0f;
			}
		}
		else
		{
			this.m_ParticleModule.rateOverTime = 0f;
			if (this.m_CurrentBalloonScale > 1f)
			{
				this.m_CurrentBalloonScale -= this.m_IncreaseValue * 2f * Time.deltaTime;
			}
		}
		this.m_CurrentBalloonScale -= this.m_IncreaseValue * Time.deltaTime;
		this.m_CurrentBalloonScale = Mathf.Clamp(this.m_CurrentBalloonScale, 1f, this.m_WinScale);
		this.m_BalloonPivotTransform.localScale = Vector3.one * this.m_CurrentBalloonScale;
	}

	// Token: 0x06001322 RID: 4898 RVA: 0x00069C7C File Offset: 0x00067E7C
	public void Sequence_DoTargetMove()
	{
		if (base.CurrentState == WinnableMiniGameBaseController.MiniGameState.ACTIVE)
		{
			Sequence sequence = DOTween.Sequence();
			Vector3 vector = new Vector3(this.m_TargetTransform.localPosition.x, Random.Range(-1f, 1f), Random.Range(-2f, 2f));
			sequence.Insert(0f, this.m_TargetTransform.DOLocalMove(vector, 1f, false).SetEase(Ease.InOutQuad));
			sequence.OnComplete(new TweenCallback(this.Sequence_DoTargetMove));
			return;
		}
		this.m_TargetTransform.DOLocalMove(new Vector3(this.m_TargetTransform.localPosition.x, 0f, 0f), 0.5f, false).SetEase(Ease.InOutQuad);
	}

	// Token: 0x04001212 RID: 4626
	[Header("Balloon Game Props")]
	[SerializeField]
	private Transform m_TargetTransform;

	// Token: 0x04001213 RID: 4627
	[SerializeField]
	private Transform m_ShootTransform;

	// Token: 0x04001214 RID: 4628
	[SerializeField]
	private Transform m_BalloonPivotTransform;

	// Token: 0x04001215 RID: 4629
	[SerializeField]
	private float m_IncreaseValue;

	// Token: 0x04001216 RID: 4630
	[SerializeField]
	private Collider m_TargetCollider;

	// Token: 0x04001217 RID: 4631
	[SerializeField]
	private ParticleSystem m_InkParticles;

	// Token: 0x04001218 RID: 4632
	[SerializeField]
	private float m_WinScale = 10f;

	// Token: 0x04001219 RID: 4633
	private float m_CurrentBalloonScale;

	// Token: 0x0400121A RID: 4634
	private RaycastHit m_hit;

	// Token: 0x0400121B RID: 4635
	private ParticleSystem.EmissionModule m_ParticleModule;

	// Token: 0x0400121C RID: 4636
	private bool m_GameWon;
}
