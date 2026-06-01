using System;
using Ai;
using UnityEngine;

// Token: 0x02000133 RID: 307
public class Ch4_SoundBasedAI : ButcherGangAi
{
	// Token: 0x06000F20 RID: 3872 RVA: 0x00059884 File Offset: 0x00057A84
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		GameManager.Instance.AiGlobalNetwork.AddSoundAi(this);
	}

	// Token: 0x06000F21 RID: 3873 RVA: 0x0005989C File Offset: 0x00057A9C
	public void SetNoiseLocation(Vector3 location)
	{
		if (!base.CurrentTarget)
		{
			this.m_CurrentPath = null;
			if (base.SolvePathMovement(location) && this.m_CurrentPath != null && this.m_CurrentPath.Count > 0)
			{
				this.SetVectorPoint(this.m_CurrentPath[this.m_CurrentPath.Count - 1].Position);
				base.SetThought(AiThought.MoveToPoint);
				this.m_InvestigateTimer = 0f;
				this.m_IsInvestigating = false;
				return;
			}
			this.m_WaypointIndex = 0;
			base.SetThought(AiThought.UseWaypoints);
			this.m_IsInvestigating = false;
		}
	}

	// Token: 0x06000F22 RID: 3874 RVA: 0x0005992E File Offset: 0x00057B2E
	protected override void OnMoveToPointReached()
	{
		base.SetThought(AiThought.Idle);
		this.m_InvestigateTimer = 5f;
		this.m_IsInvestigating = true;
	}

	// Token: 0x06000F23 RID: 3875 RVA: 0x0005994C File Offset: 0x00057B4C
	protected override void Update()
	{
		base.Update();
		if (this.m_InvestigateTimer > 0f)
		{
			this.m_InvestigateTimer -= Time.deltaTime;
		}
		else if (this.m_IsInvestigating || (base.CurrentThought == AiThought.Idle && this.m_WaypointIndex == 0 && base.CurrentTarget == null))
		{
			this.m_WaypointIndex = 0;
			base.SetThought(AiThought.UseWaypoints);
			this.m_IsInvestigating = false;
		}
		if (!base.CurrentTarget)
		{
			this.TestTargetVisibility();
		}
	}

	// Token: 0x06000F24 RID: 3876 RVA: 0x000599D0 File Offset: 0x00057BD0
	protected override void OnDisposed()
	{
		GameManager.Instance.AiGlobalNetwork.RemoveSoundAi(this);
		base.OnDisposed();
	}

	// Token: 0x04000CF2 RID: 3314
	private float m_InvestigateTimer;

	// Token: 0x04000CF3 RID: 3315
	private bool m_IsInvestigating;
}
