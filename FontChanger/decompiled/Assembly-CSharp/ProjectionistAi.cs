using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000137 RID: 311
public class ProjectionistAi : BaseAiController
{
	// Token: 0x06000F43 RID: 3907 RVA: 0x0005A000 File Offset: 0x00058200
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_FootstepsInk = GameManager.Instance.GetAudioClips("Audio/SFX/Footsteps/ProjectionistWater/");
		this.m_FootstepsDefault = GameManager.Instance.GetAudioClips("Audio/SFX/Footsteps/ProjectionistDry/");
		this.m_ScreamClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_projectionist_scream");
		this.m_DeathClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_projectionist_death");
	}

	// Token: 0x06000F44 RID: 3908 RVA: 0x0005A068 File Offset: 0x00058268
	protected override void Update()
	{
		base.Update();
		if (base.IsInThought(AiThought.Die))
		{
			return;
		}
		if (this.m_CharacterController.velocity.magnitude < 0.1f)
		{
			this.m_FootstepTimer = 0f;
			return;
		}
		this.m_FootstepTimer += Time.deltaTime;
		float num = ((this.m_CurrentMoveSpeed == this.m_WalkSpeed) ? 0.8f : 0.3f);
		if (this.m_FootstepTimer > num)
		{
			this.m_FootstepTimer = 0f;
			Vector3 position = base.transform.position;
			position.y += this.m_CharacterController.bounds.extents.y - 0.1f;
			RaycastHit raycastHit;
			if (Physics.Raycast(position, Vector3.down, out raycastHit, this.m_CharacterController.height + 1f, ~(1 << LayerMask.NameToLayer("Ai"))))
			{
				if (raycastHit.collider.CompareTag("DeepInk"))
				{
					this.PlayAudio(ref this.m_FootstepsInk);
					return;
				}
				this.PlayAudio(ref this.m_FootstepsDefault);
			}
		}
	}

	// Token: 0x06000F45 RID: 3909 RVA: 0x0005A184 File Offset: 0x00058384
	protected override void T_EnterFollow()
	{
		if (this.m_ScreamAudio == null)
		{
			this.m_ScreamAudio = GameManager.Instance.AudioManager.Play(this.m_ScreamClip, AudioObjectType.SOUND_EFFECT, 0, false);
			this.m_ScreamAudio.OnComplete += delegate(object sender, EventArgs e)
			{
				this.m_ScreamAudio.Clear();
				this.m_ScreamAudio = null;
			};
		}
		base.SendOnSpotted();
		base.T_EnterFollow();
	}

	// Token: 0x06000F46 RID: 3910 RVA: 0x0005A1E0 File Offset: 0x000583E0
	protected override void T_Follow()
	{
		if (GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
		{
			base.SetUseRunForWaypoints(false);
			base.SetThought(AiThought.UseWaypoints);
			base.SendOnRetreat();
			return;
		}
		base.T_Follow();
	}

	// Token: 0x06000F47 RID: 3911 RVA: 0x0005A20F File Offset: 0x0005840F
	protected override void OnMoveToPointReached()
	{
		base.SetUseRunForWaypoints(false);
		base.OnMoveToPointReached();
	}

	// Token: 0x06000F48 RID: 3912 RVA: 0x0005A21E File Offset: 0x0005841E
	protected override void T_EnterUseWaypoints()
	{
		this.m_IsHit = false;
		base.SendOnRetreat();
		base.T_EnterUseWaypoints();
	}

	// Token: 0x06000F49 RID: 3913 RVA: 0x0005A234 File Offset: 0x00058434
	protected override void T_EnterDie()
	{
		base.SetTarget(null);
		base.tag = "Dead";
		base.SetMoveDirection(Vector3.zero);
		this.m_CharacterController.enabled = false;
		CapsuleCollider component = base.GetComponent<CapsuleCollider>();
		if (component)
		{
			component.enabled = false;
		}
		for (int i = 0; i < this.m_LightSource.Count; i++)
		{
			Light light = this.m_LightSource[i];
			light.DOIntensity(0f, 0.25f).SetLoops(5, LoopType.Restart).OnComplete(delegate
			{
				light.enabled = false;
			});
		}
		this.m_Audio.DOFade(0f, 1.25f).OnComplete(delegate
		{
			this.m_Audio.Stop();
		});
		GameManager.Instance.AudioManager.Play(this.m_DeathClip, AudioObjectType.SOUND_EFFECT, 0, false);
		base.SendOnDeath();
		base.SetAnimationTrigger("Dead");
	}

	// Token: 0x06000F4A RID: 3914 RVA: 0x0005A32D File Offset: 0x0005852D
	protected override void T_EnterRetreat()
	{
		base.T_EnterRetreat();
		base.SendOnWaypointComplete();
		base.SetUseRunForWaypoints(false);
		base.SetThought(AiThought.UseWaypoints);
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x0005A349 File Offset: 0x00058549
	public override void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null)
		{
			return;
		}
		base.Hit(hit, weaponInfo);
		if (!this.m_IsHit)
		{
			this.m_IsHit = true;
			base.SetTarget(GameManager.Instance.Player.transform);
			base.SetThought(AiThought.Follow);
		}
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x0005A382 File Offset: 0x00058582
	public void UpdateWaypointList(List<WaypointNode> waypointList, bool SetThoughtToWaypoint = true)
	{
		if (waypointList != null && waypointList.Count > 0)
		{
			this.m_CurrentWaypointList.Clear();
			this.m_WaypointIndex = 0;
			this.m_CurrentWaypointList = new List<WaypointNode>(waypointList);
		}
		this.m_StartingThought = AiThought.UseWaypoints;
		if (SetThoughtToWaypoint)
		{
			base.SetThought(AiThought.UseWaypoints);
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x0005A3C0 File Offset: 0x000585C0
	private AudioObject PlayAudio(ref AudioClip[] audioClips)
	{
		if (audioClips == null || audioClips.Length == 0)
		{
			return null;
		}
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x0005A414 File Offset: 0x00058614
	protected override void OnDisposed()
	{
		if (this.m_ScreamAudio != null)
		{
			this.m_ScreamAudio.Clear();
			this.m_ScreamAudio = null;
		}
		this.m_FootstepsInk = null;
		this.m_FootstepsDefault = null;
		this.m_ScreamClip = null;
		this.m_DeathClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000D00 RID: 3328
	[SerializeField]
	private List<Light> m_LightSource;

	// Token: 0x04000D01 RID: 3329
	[SerializeField]
	private AudioSource m_Audio;

	// Token: 0x04000D02 RID: 3330
	[Header("Additional Projectionist Options")]
	[SerializeField]
	private bool m_IsInWater;

	// Token: 0x04000D03 RID: 3331
	private bool m_IsHit;

	// Token: 0x04000D04 RID: 3332
	private AudioClip[] m_FootstepsInk;

	// Token: 0x04000D05 RID: 3333
	private AudioClip[] m_FootstepsDefault;

	// Token: 0x04000D06 RID: 3334
	private AudioClip m_ScreamClip;

	// Token: 0x04000D07 RID: 3335
	private AudioClip m_DeathClip;

	// Token: 0x04000D08 RID: 3336
	private AudioObject m_ScreamAudio;

	// Token: 0x04000D09 RID: 3337
	private float m_FootstepTimer;
}
