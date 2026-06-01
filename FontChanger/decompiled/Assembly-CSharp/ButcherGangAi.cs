using System;
using System.Collections.Generic;
using Ai;
using UnityEngine;

// Token: 0x02000132 RID: 306
public class ButcherGangAi : BaseAiController
{
	// Token: 0x1700011A RID: 282
	// (get) Token: 0x06000F10 RID: 3856 RVA: 0x0005941B File Offset: 0x0005761B
	public ButcherGangAi.ButcherGang ButcherGangTyoe
	{
		get
		{
			return this.m_ButcherGangType;
		}
	}

	// Token: 0x06000F11 RID: 3857 RVA: 0x00059424 File Offset: 0x00057624
	public override void Init()
	{
		base.Init();
		this.m_IdleClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/ButcherGang/Idle/");
		this.m_AttackClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/ButcherGang/Attack/");
		this.m_DeathClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/ButcherGang/Death/");
		this.m_HitClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Characters/ButcherGang/Hit/");
		this.m_HitMeclip = GameManager.Instance.AssetManager.GetAsset<AudioClip>("Audio/SFX/Characters/ButcherGang/CH3_BUTCHER_GANG_HITME");
	}

	// Token: 0x06000F12 RID: 3858 RVA: 0x000594BC File Offset: 0x000576BC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_EnableIdleAudio && !this.m_EnableIdleAudioOnDistanceActive)
		{
			this.m_HasIdleAudio = true;
			this.m_IdleAudio = this.PlayAudio(ref this.m_IdleClips, false);
			this.m_IdleAudioTimerLimit = this.m_IdleAudio.AudioClip.length + 0.5f;
		}
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x00059518 File Offset: 0x00057718
	protected override void Update()
	{
		base.Update();
		if (this.CheckForBendy())
		{
			Vector3 vector = this.m_Bendy.transform.position - base.transform.position;
			Vector3 vector2 = base.transform.position + vector.normalized * 5f;
			base.ForceDeath(vector2);
			return;
		}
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
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00059620 File Offset: 0x00057820
	private bool CheckForBendy()
	{
		bool flag = false;
		if (!this.m_Bendy)
		{
			this.m_Bendy = GameManager.Instance.CharacterManager.Bendy;
		}
		if (this.m_Bendy)
		{
			flag = Vector3.Distance(base.transform.position, this.m_Bendy.transform.position) < 20f;
		}
		return flag;
	}

	// Token: 0x06000F15 RID: 3861 RVA: 0x00059688 File Offset: 0x00057888
	protected override void T_EnterActivate()
	{
		base.T_EnterActivate();
		base.SendOnActive();
		if (this.m_EnableIdleAudio)
		{
			this.m_HasIdleAudio = true;
			this.m_IdleAudio = this.PlayAudio(ref this.m_IdleClips, false);
			this.m_IdleAudioTimerLimit = this.m_IdleAudio.AudioClip.length + 0.5f;
		}
	}

	// Token: 0x06000F16 RID: 3862 RVA: 0x000596DF File Offset: 0x000578DF
	protected override void T_EnterDistanceActivation()
	{
		base.T_EnterDistanceActivation();
		base.SendOnDistanceActivate();
	}

	// Token: 0x06000F17 RID: 3863 RVA: 0x000596ED File Offset: 0x000578ED
	protected override void T_EnterFollow()
	{
		base.T_EnterFollow();
		if (Random.value < 0.02f)
		{
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_HitMeclip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		}
	}

	// Token: 0x06000F18 RID: 3864 RVA: 0x00059726 File Offset: 0x00057926
	protected override void T_EnterRetreat()
	{
		base.T_EnterRetreat();
		base.SetThought(AiThought.UseWaypoints);
	}

	// Token: 0x06000F19 RID: 3865 RVA: 0x00059735 File Offset: 0x00057935
	public override void Hit(RaycastHit hit, WeaponInfo weaponInfo = null)
	{
		if (weaponInfo == null)
		{
			return;
		}
		this.PlayAudio(ref this.m_HitClips, true);
		base.Hit(hit, weaponInfo);
	}

	// Token: 0x06000F1A RID: 3866 RVA: 0x00059751 File Offset: 0x00057951
	public override void AttackTarget()
	{
		base.AttackTarget();
		this.PlayAudio(ref this.m_AttackClips, false);
	}

	// Token: 0x06000F1B RID: 3867 RVA: 0x00059768 File Offset: 0x00057968
	protected override void T_EnterDie()
	{
		base.T_EnterDie();
		this.m_HasIdleAudio = false;
		if (this.m_IdleAudio != null)
		{
			this.m_IdleAudio.Clear();
			this.m_IdleAudio = null;
		}
		this.PlayAudio(ref this.m_DeathClips, false);
		base.SendOnDeath();
	}

	// Token: 0x06000F1C RID: 3868 RVA: 0x000597B6 File Offset: 0x000579B6
	public void UpdateWaypointList(List<WaypointNode> waypointList, bool isRunning = false)
	{
		this.m_CurrentWaypointList.Clear();
		this.m_UseRunForWaypoints = isRunning;
		this.m_WaypointIndex = 0;
		this.m_CurrentWaypointList = new List<WaypointNode>(waypointList);
		this.m_StartingThought = AiThought.UseWaypoints;
		base.SetThought(AiThought.UseWaypoints);
	}

	// Token: 0x06000F1D RID: 3869 RVA: 0x000597EC File Offset: 0x000579EC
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
			audioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, this.m_EyeLocation);
		}
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x06000F1E RID: 3870 RVA: 0x00059862 File Offset: 0x00057A62
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000CE5 RID: 3301
	[Header("Butcher Gang Options")]
	[SerializeField]
	private ButcherGangAi.ButcherGang m_ButcherGangType;

	// Token: 0x04000CE6 RID: 3302
	[SerializeField]
	private bool m_EnableIdleAudio = true;

	// Token: 0x04000CE7 RID: 3303
	[SerializeField]
	private bool m_EnableIdleAudioOnDistanceActive;

	// Token: 0x04000CE8 RID: 3304
	private AudioClip[] m_IdleClips;

	// Token: 0x04000CE9 RID: 3305
	private AudioClip[] m_HitClips;

	// Token: 0x04000CEA RID: 3306
	private AudioClip[] m_AttackClips;

	// Token: 0x04000CEB RID: 3307
	private AudioClip[] m_DeathClips;

	// Token: 0x04000CEC RID: 3308
	private AudioClip m_HitMeclip;

	// Token: 0x04000CED RID: 3309
	private AudioObject m_IdleAudio;

	// Token: 0x04000CEE RID: 3310
	private bool m_HasIdleAudio;

	// Token: 0x04000CEF RID: 3311
	private float m_IdleAudioTimer;

	// Token: 0x04000CF0 RID: 3312
	private float m_IdleAudioTimerLimit = 10f;

	// Token: 0x04000CF1 RID: 3313
	private BendyAi m_Bendy;

	// Token: 0x02000570 RID: 1392
	public enum ButcherGang
	{
		// Token: 0x040021D5 RID: 8661
		PIPER,
		// Token: 0x040021D6 RID: 8662
		FISHER,
		// Token: 0x040021D7 RID: 8663
		STRIKER
	}
}
