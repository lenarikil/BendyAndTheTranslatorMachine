using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200013C RID: 316
public class SwollenSearcherAi : TMGMonoBehaviour, IHittable
{
	// Token: 0x1400006F RID: 111
	// (add) Token: 0x06000F74 RID: 3956 RVA: 0x0005AB4C File Offset: 0x00058D4C
	// (remove) Token: 0x06000F75 RID: 3957 RVA: 0x0005AB84 File Offset: 0x00058D84
	public event EventHandler OnDeath;

	// Token: 0x14000070 RID: 112
	// (add) Token: 0x06000F76 RID: 3958 RVA: 0x0005ABBC File Offset: 0x00058DBC
	// (remove) Token: 0x06000F77 RID: 3959 RVA: 0x0005ABF4 File Offset: 0x00058DF4
	public event EventHandler OnHide;

	// Token: 0x06000F78 RID: 3960 RVA: 0x0005AC2C File Offset: 0x00058E2C
	public override void Init()
	{
		base.Init();
		this.m_IdleClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_IDLE");
		AnimationEventUtil.AddEventController(ref this.m_AnimationController).SetReference(this);
		AnimationEventUtil.AddAnimationEvent(ref this.m_AnimationController, this.m_IsHidingClip.name, "SwollenSearcherHide", 0);
	}

	// Token: 0x06000F79 RID: 3961 RVA: 0x0005AC84 File Offset: 0x00058E84
	public void Update()
	{
		if (this.m_IsHiding || !this.m_IsActive)
		{
			return;
		}
		this.m_Timer += Time.deltaTime;
		if (this.m_Timer > this.m_TimerLimit)
		{
			this.m_Timer = 0f;
			this.m_IsHiding = true;
			this.Hide();
		}
		Vector3 position = GameManager.Instance.Player.transform.position;
		if (Vector3.Angle(this.m_EyeLocation.forward, position - this.m_EyeLocation.position) < this.m_TargetVisibilityAngle && Vector3.Distance(this.m_EyeLocation.position, position) < 15f && !Physics.Linecast(this.m_EyeLocation.position, GameManager.Instance.Player.transform.position, this.m_ObstructionLayers))
		{
			this.m_IsHiding = true;
			this.Hide();
		}
	}

	// Token: 0x06000F7A RID: 3962 RVA: 0x0005AD70 File Offset: 0x00058F70
	public void Rise(float activeTime = 8f)
	{
		this.m_TimerLimit = activeTime;
		this.m_IsHiding = false;
		this.m_Collider.enabled = false;
		this.ClearAudio();
		this.m_ActiveAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_IdleClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, -1, false, base.transform);
		this.SetTriggerAnimation("IsActive");
		Sequence sequence = DOTween.Sequence();
		sequence.InsertCallback(0.23333333f, new TweenCallback(this.Explode));
		sequence.OnComplete(delegate
		{
			this.m_IsActive = true;
			this.m_Collider.enabled = true;
		});
	}

	// Token: 0x06000F7B RID: 3963 RVA: 0x0005AE08 File Offset: 0x00059008
	public void Hide()
	{
		this.ClearAudio();
		this.SetBoolAnimation("IsHiding", true);
		this.KillSequence();
		this.m_ExplodeSequence = DOTween.Sequence();
		this.m_ExplodeSequence.InsertCallback(0.5f, delegate
		{
			this.Explode();
			this.m_Collider.enabled = false;
		});
	}

	// Token: 0x06000F7C RID: 3964 RVA: 0x0005AE58 File Offset: 0x00059058
	public void FinalHide()
	{
		this.ClearAudio();
		this.SetBoolAnimation("IsHiding", true);
		this.m_Collider.enabled = false;
		this.KillSequence();
		this.m_ExplodeSequence = DOTween.Sequence();
		this.m_ExplodeSequence.InsertCallback(0.5f, delegate
		{
			this.Explode();
			this.m_IsActive = false;
			base.Dispose();
		});
	}

	// Token: 0x06000F7D RID: 3965 RVA: 0x0005AEB1 File Offset: 0x000590B1
	public void HideOnComplete()
	{
		if (base.IsDisposed || !this.m_IsActive)
		{
			return;
		}
		this.SetBoolAnimation("IsHiding", false);
		this.m_IsActive = false;
		this.OnHide.Send(this);
	}

	// Token: 0x06000F7E RID: 3966 RVA: 0x0005AEE4 File Offset: 0x000590E4
	private void Explode()
	{
		if (base.IsDisposed)
		{
			return;
		}
		GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_DIE", this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_InkExplosion.Emit(15);
		this.m_InkDrops.Emit(10);
	}

	// Token: 0x06000F7F RID: 3967 RVA: 0x0005AF38 File Offset: 0x00059138
	public void Hit(RaycastHit hit, WeaponInfo weaponInfo)
	{
		if (weaponInfo == null)
		{
			return;
		}
		GameManager.Instance.AudioManager.Play("Audio/SFX/CH3/SFX_CH3_swollensearcherpop", AudioObjectType.SOUND_EFFECT, 0, false);
		GameManager.Instance.AudioManager.PlayAtPosition("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_HIT", this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_IsActive = false;
		this.ClearAudio();
		this.m_RainParticles.Stop();
		this.m_InkExplosion.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_InkDrops.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_Collider.enabled = false;
		this.m_Renderer.enabled = false;
		this.Explode();
		this.m_InkPuddle.Stop();
		this.m_InkPuddle.transform.SetParent(null);
		Object.Destroy(this.m_InkPuddle.gameObject, 5f);
		this.m_InkExplosionEffects.transform.SetParent(null);
		Object.Destroy(this.m_InkExplosionEffects, 5f);
		this.OnDeath.Send(this);
		base.Dispose();
	}

	// Token: 0x06000F80 RID: 3968 RVA: 0x0005B05B File Offset: 0x0005925B
	private void SetBoolAnimation(string name, bool value)
	{
		this.m_AnimationController.SetBool(name, value);
	}

	// Token: 0x06000F81 RID: 3969 RVA: 0x0005B06A File Offset: 0x0005926A
	private void SetTriggerAnimation(string name)
	{
		this.m_AnimationController.SetTrigger("IsActive");
	}

	// Token: 0x06000F82 RID: 3970 RVA: 0x0005B07C File Offset: 0x0005927C
	private void ClearAudio()
	{
		if (this.m_ActiveAudio != null)
		{
			this.m_ActiveAudio.Clear();
			this.m_ActiveAudio = null;
		}
	}

	// Token: 0x06000F83 RID: 3971 RVA: 0x0005B09E File Offset: 0x0005929E
	private void KillSequence()
	{
		if (this.m_ExplodeSequence != null)
		{
			this.m_ExplodeSequence.Kill(false);
			this.m_ExplodeSequence = null;
		}
	}

	// Token: 0x06000F84 RID: 3972 RVA: 0x0005B0BB File Offset: 0x000592BB
	protected override void OnDisposed()
	{
		this.ClearAudio();
		this.KillSequence();
		base.OnDisposed();
	}

	// Token: 0x04000D1E RID: 3358
	private const float ANIMATION_TIME = 1.833f;

	// Token: 0x04000D21 RID: 3361
	private const string IS_HIDING = "IsHiding";

	// Token: 0x04000D22 RID: 3362
	private const string IS_ACTIVE = "IsActive";

	// Token: 0x04000D23 RID: 3363
	[SerializeField]
	protected LayerMask m_ObstructionLayers;

	// Token: 0x04000D24 RID: 3364
	[SerializeField]
	private CapsuleCollider m_Collider;

	// Token: 0x04000D25 RID: 3365
	[SerializeField]
	private Animator m_AnimationController;

	// Token: 0x04000D26 RID: 3366
	[SerializeField]
	private AnimationClip m_IsHidingClip;

	// Token: 0x04000D27 RID: 3367
	[Header("Transforms")]
	[SerializeField]
	private Transform m_EyeLocation;

	// Token: 0x04000D28 RID: 3368
	[Header("Particles")]
	[SerializeField]
	private GameObject m_InkExplosionEffects;

	// Token: 0x04000D29 RID: 3369
	[SerializeField]
	private ParticleSystem m_InkPuddle;

	// Token: 0x04000D2A RID: 3370
	[SerializeField]
	private ParticleSystem m_RainParticles;

	// Token: 0x04000D2B RID: 3371
	[Header("Death Options")]
	[SerializeField]
	private ParticleSystem m_InkExplosion;

	// Token: 0x04000D2C RID: 3372
	[SerializeField]
	private ParticleSystem m_InkDrops;

	// Token: 0x04000D2D RID: 3373
	[SerializeField]
	private Renderer m_Renderer;

	// Token: 0x04000D2E RID: 3374
	private Sequence m_ExplodeSequence;

	// Token: 0x04000D2F RID: 3375
	private AudioObject m_ActiveAudio;

	// Token: 0x04000D30 RID: 3376
	private AudioClip m_IdleClip;

	// Token: 0x04000D31 RID: 3377
	private float m_TargetVisibilityAngle = 60f;

	// Token: 0x04000D32 RID: 3378
	private bool m_IsActive;

	// Token: 0x04000D33 RID: 3379
	private bool m_IsHiding = true;

	// Token: 0x04000D34 RID: 3380
	private float m_TimerLimit;

	// Token: 0x04000D35 RID: 3381
	private float m_Timer;
}
