using System;
using System.Collections;
using UnityEngine;

namespace Ai
{
	// Token: 0x02000230 RID: 560
	public class SearcherAi : BaseAiController
	{
		// Token: 0x060017B7 RID: 6071 RVA: 0x0007D6EF File Offset: 0x0007B8EF
		public override void Init()
		{
			base.Init();
			this.m_DripEffect.SetActive(false);
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x0007D704 File Offset: 0x0007B904
		public override void InitOnComplete()
		{
			base.InitOnComplete();
			this.m_AppearClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Appear/");
			this.m_IdleClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Idle/");
			this.m_AttackClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Attack/");
			this.m_DeathClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Death/");
			this.m_HitClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/Searchers/Hit/");
			this.m_ModelRenderer.enabled = false;
			this.m_CharacterController.enabled = false;
			if (this.m_HasInkPool)
			{
				Transform transform = GameManager.Instance.AssetManager.CreateAsset<Transform>("GamePlay/Particles/Searcher_SpawnPool");
				transform.position = base.transform.position;
				transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			}
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0007D801 File Offset: 0x0007BA01
		public override void Activate()
		{
			base.Activate();
		}

		// Token: 0x060017BA RID: 6074 RVA: 0x0007D80C File Offset: 0x0007BA0C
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
						if (!this.m_IgnoreSpawnInkExplosion)
						{
							inkDeathEffect.InkExplosion.Birth(inkDeathEffect.Renderer);
						}
						else
						{
							inkDeathEffect.InkExplosion.ExplodeOnly();
						}
					}
					else
					{
						inkDeathEffect.InkExplosion.Activate(inkDeathEffect.Renderer, 0f, 0.6f);
					}
				}
			}
		}

		// Token: 0x060017BB RID: 6075 RVA: 0x0007D8C4 File Offset: 0x0007BAC4
		protected override void Update()
		{
			base.Update();
			if (base.IsDisposed || GameManager.Instance.isPaused)
			{
				return;
			}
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

		// Token: 0x060017BC RID: 6076 RVA: 0x0007D9C3 File Offset: 0x0007BBC3
		protected override void T_EnterDistanceActivation()
		{
			base.T_EnterDistanceActivation();
			this.m_StartingThought = AiThought.Retreat;
			this.m_ModelRenderer.enabled = false;
			this.m_CharacterController.enabled = false;
		}

		// Token: 0x060017BD RID: 6077 RVA: 0x0007D9EC File Offset: 0x0007BBEC
		protected override void T_EnterActivate()
		{
			base.T_EnterActivate();
			base.SendOnActive();
			this.PlayAudio(ref this.m_AppearClips, false);
			this.m_TrackObjectPosition = GameManager.Instance.Player.transform.position;
			base.transform.rotation = base.FaceDirection(false, 1f);
			this.m_ModelRenderer.enabled = true;
			this.m_HasIdleAudio = true;
			this.m_IdleAudio = this.PlayAudio(ref this.m_IdleClips, false);
			this.m_IdleAudioTimerLimit = this.m_IdleAudio.AudioClip.length + 0.5f;
			this.m_InkPuddle.Play();
		}

		// Token: 0x060017BE RID: 6078 RVA: 0x0007DA91 File Offset: 0x0007BC91
		protected override void T_Activate()
		{
			base.T_Activate();
			this.m_DripEffect.SetActive(true);
			this.InkSplash(true);
		}

		// Token: 0x060017BF RID: 6079 RVA: 0x0007DAAC File Offset: 0x0007BCAC
		protected override void T_EnterIdle()
		{
			base.T_EnterIdle();
			if (!this.m_CharacterController.enabled)
			{
				this.m_CharacterController.enabled = true;
			}
		}

		// Token: 0x060017C0 RID: 6080 RVA: 0x0007DAD0 File Offset: 0x0007BCD0
		protected override void T_EnterRetreat()
		{
			base.T_EnterRetreat();
			this.PlayAudio(ref this.m_AppearClips, false);
			this.m_CharacterController.enabled = false;
			base.SetTarget(null);
			base.SetAnimatiorMovement(0);
			base.SetAnimatiorAttack(0);
			base.SetMoveDirection(Vector3.zero);
			base.SetAnimationTrigger("Hide");
			base.StartCoroutine(this.HideDelay());
		}

		// Token: 0x060017C1 RID: 6081 RVA: 0x0007DB35 File Offset: 0x0007BD35
		private IEnumerator HideDelay()
		{
			if (base.IsDisposed)
			{
				yield return null;
			}
			float halfTime = this.m_AwakeAnimationWaitTime / 2f;
			yield return new WaitForSeconds(halfTime);
			yield return new WaitForEndOfFrame();
			if (base.IsDisposed)
			{
				yield return null;
			}
			this.InkSplash(false);
			if (this.m_InkDeathEffect != null && this.m_InkDeathEffect.Count > 0)
			{
				for (int i = 0; i < this.m_InkDeathEffect.Count; i++)
				{
					BaseAiController.InkDeathEffect inkDeathEffect = this.m_InkDeathEffect[i];
					inkDeathEffect.InkExplosion.transform.SetParent(null);
					Object.Destroy(inkDeathEffect.InkExplosion.gameObject, 5f);
				}
			}
			yield return new WaitForSeconds(halfTime);
			yield return new WaitForEndOfFrame();
			if (base.IsDisposed)
			{
				yield return null;
			}
			this.m_InkPuddle.Stop();
			this.m_InkPuddle.transform.SetParent(null);
			Object.Destroy(this.m_InkPuddle.gameObject, 5f);
			base.SendOnHide();
			base.SendOnRespawn();
			base.Dispose();
			yield break;
		}

		// Token: 0x060017C2 RID: 6082 RVA: 0x0007DB44 File Offset: 0x0007BD44
		public override void AttackTarget()
		{
			base.AttackTarget();
			this.PlayAudio(ref this.m_AttackClips, false);
		}

		// Token: 0x060017C3 RID: 6083 RVA: 0x0007DB5A File Offset: 0x0007BD5A
		public override void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
		{
			if (weaponInfo == null)
			{
				return;
			}
			this.PlayAudio(ref this.m_HitClips, false);
			base.Hit(hit, weaponInfo);
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0007DB78 File Offset: 0x0007BD78
		protected override void T_EnterDie()
		{
			this.m_HasIdleAudio = false;
			if (this.m_IdleAudio != null)
			{
				this.m_IdleAudio.Clear();
				this.m_IdleAudio = null;
			}
			this.PlayAudio(ref this.m_DeathClips, false);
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

		// Token: 0x060017C5 RID: 6085 RVA: 0x0007DC40 File Offset: 0x0007BE40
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

		// Token: 0x060017C6 RID: 6086 RVA: 0x0007DCB1 File Offset: 0x0007BEB1
		protected override void OnDisposed()
		{
			base.OnDisposed();
		}

		// Token: 0x04001577 RID: 5495
		[Header("<== Searcher OPTIONS ==>")]
		[SerializeField]
		private bool m_HasInkPool;

		// Token: 0x04001578 RID: 5496
		[SerializeField]
		private bool m_IgnoreSpawnInkExplosion;

		// Token: 0x04001579 RID: 5497
		[SerializeField]
		private GameObject m_DripEffect;

		// Token: 0x0400157A RID: 5498
		[SerializeField]
		private ParticleSystem m_InkPuddle;

		// Token: 0x0400157B RID: 5499
		[SerializeField]
		private Transform m_DraggerFoot;

		// Token: 0x0400157C RID: 5500
		[SerializeField]
		private Renderer m_ModelRenderer;

		// Token: 0x0400157D RID: 5501
		private AudioClip[] m_AppearClips;

		// Token: 0x0400157E RID: 5502
		private AudioClip[] m_IdleClips;

		// Token: 0x0400157F RID: 5503
		private AudioClip[] m_HitClips;

		// Token: 0x04001580 RID: 5504
		private AudioClip[] m_AttackClips;

		// Token: 0x04001581 RID: 5505
		private AudioClip[] m_DeathClips;

		// Token: 0x04001582 RID: 5506
		private AudioObject m_IdleAudio;

		// Token: 0x04001583 RID: 5507
		private bool m_HasIdleAudio;

		// Token: 0x04001584 RID: 5508
		private float m_IdleAudioTimer;

		// Token: 0x04001585 RID: 5509
		private float m_IdleAudioTimerLimit = 10f;
	}
}
