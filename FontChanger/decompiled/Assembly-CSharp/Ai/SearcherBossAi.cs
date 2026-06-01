using System;
using UnityEngine;

namespace Ai
{
	// Token: 0x02000231 RID: 561
	public class SearcherBossAi : BaseAiController
	{
		// Token: 0x060017C8 RID: 6088 RVA: 0x0007DCCC File Offset: 0x0007BECC
		public override void Init()
		{
			base.Init();
			this.m_DripEffect.SetActive(false);
		}

		// Token: 0x060017C9 RID: 6089 RVA: 0x0007DCE0 File Offset: 0x0007BEE0
		public override void InitOnComplete()
		{
			this.m_AppearClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Appear/");
			this.m_IdleClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Idle/");
			this.m_AttackClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Attack/");
			this.m_DeathClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Death/");
			this.m_HitClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Hit/");
			base.InitOnComplete();
		}

		// Token: 0x060017CA RID: 6090 RVA: 0x0007DD78 File Offset: 0x0007BF78
		public override void Activate()
		{
			base.Activate();
			base.SendOnActive();
			this.PlayAudio(ref this.m_AppearClips, true);
			this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
			base.transform.rotation = base.FaceDirection(false, 1f);
			this.m_ModelRenderer.enabled = true;
			this.m_HasIdleAudio = true;
			this.m_IdleAudio = this.PlayAudio(ref this.m_IdleClips, false);
			this.m_IdleAudioTimerLimit = this.m_IdleAudio.AudioClip.length + 0.5f;
			this.m_InkPuddle.Play();
			this.m_DripEffect.SetActive(true);
			this.InkSplash(true);
			base.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
		}

		// Token: 0x060017CB RID: 6091 RVA: 0x0007DE5C File Offset: 0x0007C05C
		private void InkSplash(bool isInitial)
		{
			if (this.m_InkDeathEffect != null && this.m_InkDeathEffect.Count > 0)
			{
				this.m_InkDeathEffect[0].InkExplosion.OnExplode += this.HandleDeathOnComplete;
				for (int i = 0; i < this.m_InkDeathEffect.Count; i++)
				{
					BaseAiController.InkDeathEffect inkDeathEffect = this.m_InkDeathEffect[i];
					if (isInitial)
					{
						inkDeathEffect.InkExplosion.Birth(inkDeathEffect.Renderer);
					}
					else
					{
						inkDeathEffect.InkExplosion.Activate(inkDeathEffect.Renderer, 0f, 0.6f);
					}
				}
			}
		}

		// Token: 0x060017CC RID: 6092 RVA: 0x0007DEFC File Offset: 0x0007C0FC
		protected override void Update()
		{
			base.Update();
			this.m_IdleAudioTimer += Time.deltaTime;
			if (this.m_HasIdleAudio && this.m_IdleAudioTimer > this.m_IdleAudioTimerLimit && (this.m_IdleAudio == null || !this.m_IdleAudio.AudioSource.isPlaying))
			{
				this.m_IdleAudioTimer = 0f;
				this.m_IdleAudio = this.PlayAudio(ref this.m_IdleClips, false);
				this.m_IdleAudioTimerLimit = this.m_IdleAudio.AudioClip.length + Random.Range(0.5f, 1f);
			}
			Vector3 vector = this.m_DraggerFoot.position;
			vector.y = this.m_InkPuddle.transform.position.y;
			vector += base.transform.forward;
			this.m_InkPuddle.transform.position = vector;
		}

		// Token: 0x060017CD RID: 6093 RVA: 0x0007DFE6 File Offset: 0x0007C1E6
		protected override void T_EnterIdle()
		{
			base.T_EnterIdle();
			if (!this.m_CharacterController.enabled)
			{
				this.m_CharacterController.enabled = true;
			}
		}

		// Token: 0x060017CE RID: 6094 RVA: 0x0007E007 File Offset: 0x0007C207
		protected override void T_EnterRetreat()
		{
			base.T_EnterRetreat();
			base.SetThought(AiThought.Idle);
		}

		// Token: 0x060017CF RID: 6095 RVA: 0x0007E016 File Offset: 0x0007C216
		public override void AttackTarget()
		{
			base.AttackTarget();
			this.PlayAudio(ref this.m_AttackClips, false);
		}

		// Token: 0x060017D0 RID: 6096 RVA: 0x0007E02C File Offset: 0x0007C22C
		public override void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
		{
			if (weaponInfo == null)
			{
				return;
			}
			this.PlayAudio(ref this.m_HitClips, true);
			base.Hit(hit, weaponInfo);
		}

		// Token: 0x060017D1 RID: 6097 RVA: 0x0007E048 File Offset: 0x0007C248
		protected override void T_EnterDie()
		{
			this.m_HasIdleAudio = false;
			if (this.m_IdleAudio != null)
			{
				this.m_IdleAudio.Clear();
				this.m_IdleAudio = null;
			}
			this.PlayAudio(ref this.m_DeathClips, true);
			base.SetTarget(null);
			base.tag = "Dead";
			base.SetMoveDirection(Vector3.zero);
			this.m_CharacterController.enabled = false;
			base.SetAnimationTrigger("Dead");
			this.InkSplash(false);
			this.m_InkPuddle.Stop();
			this.m_InkPuddle.transform.SetParent(null);
			Object.Destroy(this.m_InkPuddle.gameObject, 5f);
			this.m_DripEffect.SetActive(false);
			base.SendOnDeath();
			base.SendOnRespawn();
		}

		// Token: 0x060017D2 RID: 6098 RVA: 0x0007E110 File Offset: 0x0007C310
		private AudioObject PlayAudio(ref AudioClip[] audioClips, bool is2D = false)
		{
			if (audioClips == null || audioClips.Length == 0)
			{
				return null;
			}
			int num = Random.Range(0, audioClips.Length);
			AudioClip audioClip = audioClips[num];
			AudioObject audioObject;
			if (is2D)
			{
				audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
			}
			else
			{
				audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			}
			audioClips[num] = audioClips[0];
			audioClips[0] = audioClip;
			return audioObject;
		}

		// Token: 0x060017D3 RID: 6099 RVA: 0x0007E181 File Offset: 0x0007C381
		protected override void OnDisposed()
		{
			base.OnDisposed();
		}

		// Token: 0x04001586 RID: 5510
		[Header("<== Searcher OPTIONS ==>")]
		[SerializeField]
		private GameObject m_DripEffect;

		// Token: 0x04001587 RID: 5511
		[SerializeField]
		private ParticleSystem m_InkPuddle;

		// Token: 0x04001588 RID: 5512
		[SerializeField]
		private Transform m_DraggerFoot;

		// Token: 0x04001589 RID: 5513
		[SerializeField]
		private Renderer m_ModelRenderer;

		// Token: 0x0400158A RID: 5514
		private AudioClip[] m_AppearClips;

		// Token: 0x0400158B RID: 5515
		private AudioClip[] m_IdleClips;

		// Token: 0x0400158C RID: 5516
		private AudioClip[] m_HitClips;

		// Token: 0x0400158D RID: 5517
		private AudioClip[] m_AttackClips;

		// Token: 0x0400158E RID: 5518
		private AudioClip[] m_DeathClips;

		// Token: 0x0400158F RID: 5519
		private AudioObject m_IdleAudio;

		// Token: 0x04001590 RID: 5520
		private bool m_HasIdleAudio;

		// Token: 0x04001591 RID: 5521
		private float m_IdleAudioTimer;

		// Token: 0x04001592 RID: 5522
		private float m_IdleAudioTimerLimit = 10f;
	}
}
