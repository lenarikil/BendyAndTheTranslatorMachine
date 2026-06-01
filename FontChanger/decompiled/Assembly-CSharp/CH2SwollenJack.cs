using System;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000073 RID: 115
public class CH2SwollenJack : TMGMonoBehaviour
{
	// Token: 0x170000AD RID: 173
	// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0001E46E File Offset: 0x0001C66E
	public Transform Hat
	{
		get
		{
			return this.m_Hat;
		}
	}

	// Token: 0x170000AE RID: 174
	// (get) Token: 0x060004C9 RID: 1225 RVA: 0x0001E476 File Offset: 0x0001C676
	public Interactable Valve
	{
		get
		{
			return this.m_Valve;
		}
	}

	// Token: 0x060004CA RID: 1226 RVA: 0x0001E480 File Offset: 0x0001C680
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
		this.m_Hit = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_HIT");
		this.m_IdleClip = GameManager.Instance.GetAudioClip("Audio/SFX/Characters/SwollenSearchers/CH3_SWOLLEN_SEARCHER_IDLE");
		base.transform.SetParent(null);
		this.m_SplatDecal.SetActive(false);
	}

	// Token: 0x060004CB RID: 1227 RVA: 0x0001E4E1 File Offset: 0x0001C6E1
	public void PlayAudio()
	{
		this.m_ActiveAudio = GameManager.Instance.AudioManager.PlayAtPosition(this.m_IdleClip, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, -1, false, base.transform);
	}

	// Token: 0x060004CC RID: 1228 RVA: 0x0001E514 File Offset: 0x0001C714
	public void Kill(bool isSilent = false)
	{
		this.m_InkExplosion.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_InkDrops.shape.skinnedMeshRenderer = this.m_Renderer as SkinnedMeshRenderer;
		this.m_Renderer.enabled = false;
		this.Explode(false);
		this.m_InkRain.Stop();
		this.m_InkPuddle.Stop();
		this.m_InkPuddle.transform.SetParent(null);
		Object.Destroy(this.m_InkPuddle.gameObject, 5f);
		this.m_InkExplosionEffects.transform.SetParent(null);
		Object.Destroy(this.m_InkExplosionEffects, 5f);
		this.m_SplatDecal.SetActive(true);
		this.m_SplatDecal.transform.SetParent(null);
		base.Dispose();
	}

	// Token: 0x060004CD RID: 1229 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
	private void Explode(bool isSilent = false)
	{
		if (!isSilent)
		{
			this.m_AudioSwitch.Play("death");
			GameManager.Instance.AudioManager.PlayAtPosition(this.m_Hit, this.m_EyeLocation.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
			this.m_InkExplosion.Emit(15);
			this.m_InkDrops.Emit(10);
		}
	}

	// Token: 0x060004CE RID: 1230 RVA: 0x0001E64F File Offset: 0x0001C84F
	public void Show()
	{
		this.m_AudioSwitch.Play("appear");
		this.m_Animator.SetBool("IsHiding", false);
	}

	// Token: 0x060004CF RID: 1231 RVA: 0x0001E672 File Offset: 0x0001C872
	public void Hide()
	{
		this.m_AudioSwitch.Play("hide");
		this.m_Animator.SetBool("IsHiding", true);
	}

	// Token: 0x060004D0 RID: 1232 RVA: 0x0001E695 File Offset: 0x0001C895
	private void ClearAudio()
	{
		if (this.m_ActiveAudio != null)
		{
			this.m_ActiveAudio.Clear();
			this.m_ActiveAudio = null;
		}
	}

	// Token: 0x060004D1 RID: 1233 RVA: 0x0001E6B7 File Offset: 0x0001C8B7
	protected override void OnDisposed()
	{
		this.ClearAudio();
		this.m_Hit = null;
		this.m_AudioSwitch = null;
		base.OnDisposed();
	}

	// Token: 0x04000451 RID: 1105
	[SerializeField]
	private Transform m_EyeLocation;

	// Token: 0x04000452 RID: 1106
	[SerializeField]
	private Transform m_Hat;

	// Token: 0x04000453 RID: 1107
	[SerializeField]
	private Interactable m_Valve;

	// Token: 0x04000454 RID: 1108
	[SerializeField]
	private Animator m_Animator;

	// Token: 0x04000455 RID: 1109
	[SerializeField]
	private Renderer m_Renderer;

	// Token: 0x04000456 RID: 1110
	[Header("Particles")]
	[SerializeField]
	private GameObject m_InkExplosionEffects;

	// Token: 0x04000457 RID: 1111
	[SerializeField]
	private ParticleSystem m_InkRain;

	// Token: 0x04000458 RID: 1112
	[SerializeField]
	private ParticleSystem m_InkPuddle;

	// Token: 0x04000459 RID: 1113
	[SerializeField]
	private ParticleSystem m_InkExplosion;

	// Token: 0x0400045A RID: 1114
	[SerializeField]
	private ParticleSystem m_InkDrops;

	// Token: 0x0400045B RID: 1115
	[Header("Decal")]
	[SerializeField]
	private GameObject m_SplatDecal;

	// Token: 0x0400045C RID: 1116
	private AudioObject m_ActiveAudio;

	// Token: 0x0400045D RID: 1117
	private AudioClip m_IdleClip;

	// Token: 0x0400045E RID: 1118
	private S13Switch m_AudioSwitch;

	// Token: 0x0400045F RID: 1119
	private AudioClip m_Hit;
}
