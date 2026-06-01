using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace Ai
{
	// Token: 0x0200022D RID: 557
	public class BendyAi : BaseAiController
	{
		// Token: 0x140000BB RID: 187
		// (add) Token: 0x0600177E RID: 6014 RVA: 0x0007D158 File Offset: 0x0007B358
		// (remove) Token: 0x0600177F RID: 6015 RVA: 0x0007D190 File Offset: 0x0007B390
		public event EventHandler OnTrackingLost;

		// Token: 0x06001780 RID: 6016 RVA: 0x0007D1C8 File Offset: 0x0007B3C8
		protected override void Update()
		{
			base.Update();
			if (GameManager.Instance.InkEffectManager != null)
			{
				GameManager.Instance.InkEffectManager.SetPosition(base.transform.position);
			}
			if (GameManager.Instance.Player && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				return;
			}
			if (GameManager.Instance.Player && Vector3.Distance(this.m_KneeLocation.position, GameManager.Instance.Player.transform.position) < 5f)
			{
				for (int i = 0; i < 6; i++)
				{
					GameManager.Instance.ShowHurtBorder(false);
				}
				return;
			}
		}

		// Token: 0x06001781 RID: 6017 RVA: 0x0007D27C File Offset: 0x0007B47C
		public override void Activate()
		{
			base.Activate();
			GameManager.Instance.InkEffectManager = new GlobalInkEffectManager();
			GameManager.Instance.InkEffectManager.GetEffects();
			GameManager.Instance.InkEffectManager.SetActive(true, false);
			GameManager.Instance.CharacterManager.Bendy = this;
		}

		// Token: 0x06001782 RID: 6018 RVA: 0x0007D2CE File Offset: 0x0007B4CE
		protected override void T_EnterInactive()
		{
			base.T_EnterInactive();
			base.SetAnimatiorMovement(0);
			DOTween.Sequence().InsertCallback(2f, delegate
			{
				base.SetThought(AiThought.UseWaypoints);
			});
		}

		// Token: 0x06001783 RID: 6019 RVA: 0x0007D2F9 File Offset: 0x0007B4F9
		protected override void T_EnterUseWaypoints()
		{
			this.m_WalkMode = 1;
			base.T_EnterUseWaypoints();
		}

		// Token: 0x06001784 RID: 6020 RVA: 0x0007D308 File Offset: 0x0007B508
		protected override void T_UseWaypoints()
		{
			RaycastHit raycastHit;
			if (GameManager.Instance.Player && Vector3.Distance(base.transform.position, GameManager.Instance.Player.transform.position) < 30f && GameManager.Instance.Player.CurrentStatus != CombatStatus.Hiding && !this.m_PassiveAi && !Physics.Linecast(this.m_KneeLocation.position, GameManager.Instance.Player.transform.position, out raycastHit, this.m_ObstructionLayers))
			{
				this.m_WalkMode = 2;
				base.SetTarget(GameManager.Instance.Player.transform);
				base.DoWait(this.m_SpottedAnimationWaitTime, AiThought.Follow, null);
				base.CurrentTarget = GameManager.Instance.Player.transform;
				this.m_TrackObjectPosition = base.CurrentTarget.position;
				base.transform.rotation = base.FaceDirection(false, 1f);
				base.SetAnimationTrigger("EnemySpotted");
				base.SendOnSpotted();
				return;
			}
			base.T_UseWaypoints();
		}

		// Token: 0x06001785 RID: 6021 RVA: 0x0007D429 File Offset: 0x0007B629
		protected override void T_Follow()
		{
			if (GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
			{
				base.SetThought(AiThought.UseWaypoints);
				return;
			}
			base.T_Follow();
		}

		// Token: 0x06001786 RID: 6022 RVA: 0x0007D44B File Offset: 0x0007B64B
		protected override bool TrackingLostEvents(AiThought _repalcementThought)
		{
			if (base.TrackingLostEvents(_repalcementThought))
			{
				this.OnTrackingLost.Send(this);
				return true;
			}
			return false;
		}

		// Token: 0x06001787 RID: 6023 RVA: 0x0007D465 File Offset: 0x0007B665
		protected override void T_EnterRetreat()
		{
			base.T_EnterRetreat();
			base.SetThought(AiThought.UseWaypoints);
		}

		// Token: 0x06001788 RID: 6024 RVA: 0x0007D474 File Offset: 0x0007B674
		public void UpdateWaypointList(List<WaypointNode> waypointList, bool _isActive = false)
		{
			this.m_CurrentWaypointList.Clear();
			this.m_WaypointIndex = 0;
			this.m_CurrentWaypointList = new List<WaypointNode>(waypointList);
			this.m_StartingThought = AiThought.UseWaypoints;
			if (_isActive)
			{
				base.SetThought(AiThought.UseWaypoints);
				return;
			}
			base.SetThought(AiThought.Inactive);
		}

		// Token: 0x06001789 RID: 6025 RVA: 0x0007D4AD File Offset: 0x0007B6AD
		public void ForceSetAnimationTrigger(string animation)
		{
			base.SetAnimationTrigger(animation);
		}

		// Token: 0x0600178A RID: 6026 RVA: 0x0007D4B8 File Offset: 0x0007B6B8
		public void ForceKill()
		{
			this.m_InkEffect.transform.SetParent(null);
			this.m_InkExplosion.Emit(30);
			this.m_InkDrops.Emit(20);
			Object.Destroy(this.m_InkEffect, 5f);
			base.Dispose();
		}

		// Token: 0x0600178B RID: 6027 RVA: 0x0007D508 File Offset: 0x0007B708
		private void ClearAudioSources()
		{
			for (int i = 0; i < this.m_AudioSources.Count; i++)
			{
				AudioSource audioSource = this.m_AudioSources[i];
				audioSource.transform.SetParent(null);
				audioSource.DOFade(0f, 2f);
				Object.Destroy(audioSource.gameObject, 2.05f);
			}
		}

		// Token: 0x0600178C RID: 6028 RVA: 0x0007D563 File Offset: 0x0007B763
		protected override void OnDisposed()
		{
			GameManager.Instance.CharacterManager.Bendy = null;
			GameManager.Instance.InkEffectManager.SetActive(false, false);
			this.ClearAudioSources();
			base.OnDisposed();
		}

		// Token: 0x04001571 RID: 5489
		[Header("<== BENDY OPTIONS ==>")]
		[SerializeField]
		private GameObject m_InkEffect;

		// Token: 0x04001572 RID: 5490
		[SerializeField]
		private ParticleSystem m_InkExplosion;

		// Token: 0x04001573 RID: 5491
		[SerializeField]
		private ParticleSystem m_InkDrops;

		// Token: 0x04001574 RID: 5492
		[Header("AudioSources")]
		[SerializeField]
		private List<AudioSource> m_AudioSources;
	}
}
