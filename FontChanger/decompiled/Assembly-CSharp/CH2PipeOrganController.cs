using System;
using UnityEngine;

// Token: 0x02000069 RID: 105
public class CH2PipeOrganController : BaseController
{
	// Token: 0x0600043B RID: 1083 RVA: 0x0001A2C8 File Offset: 0x000184C8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_PipeOrganAudioClips = GameManager.Instance.AssetManager.GetAssets<AudioClip>("Audio/SFX/Instruments/PipeOrgan/");
		this.m_PipeOrganInteract.SetActive(true);
		this.m_PipeOrganInteract.OnInteracted += this.HandlePipeOrganOnInteracted;
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x0001A318 File Offset: 0x00018518
	private void HandlePipeOrganOnInteracted(object sender, EventArgs e)
	{
		this.m_PipeOrganInteract.SetActive(false);
		this.m_PipeOrganInteract.OnInteracted -= this.HandlePipeOrganOnInteracted;
		this.PlayPipeOrganAudio();
		if (!this.m_HasAchievement)
		{
			this.m_InteractCount++;
			if (this.m_InteractCount >= this.m_InteractMax)
			{
				this.m_HasAchievement = true;
				GameManager.Instance.AchievementManager.SetAchievement(AchievementName.JOHNNYS_BROKEN_HEART);
			}
		}
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x0001A38A File Offset: 0x0001858A
	private void HandlePipeOrganAudioOnComplete(object sender, EventArgs e)
	{
		this.m_PipeOrganAudioObject.OnComplete -= this.HandlePipeOrganAudioOnComplete;
		this.m_PipeOrganInteract.SetActive(true);
		this.m_PipeOrganInteract.OnInteracted += this.HandlePipeOrganOnInteracted;
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x0001A3C8 File Offset: 0x000185C8
	private void PlayPipeOrganAudio()
	{
		if (this.m_PipeOrganAudioClips == null || this.m_PipeOrganAudioClips.Length == 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_PipeOrganAudioClips.Length);
		AudioClip audioClip = this.m_PipeOrganAudioClips[num];
		this.m_PipeOrganAudioObject = null;
		this.m_PipeOrganAudioObject = GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_AudioPosition.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		this.m_PipeOrganAudioObject.OnComplete += this.HandlePipeOrganAudioOnComplete;
		this.m_PipeOrganAudioClips[num] = this.m_PipeOrganAudioClips[0];
		this.m_PipeOrganAudioClips[0] = audioClip;
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x0001A45C File Offset: 0x0001865C
	protected override void OnDisposed()
	{
		if (this.m_PipeOrganInteract != null)
		{
			this.m_PipeOrganInteract.OnInteracted -= this.HandlePipeOrganOnInteracted;
		}
		if (this.m_PipeOrganAudioObject != null)
		{
			this.m_PipeOrganAudioObject.OnComplete -= this.HandlePipeOrganAudioOnComplete;
			this.m_PipeOrganAudioObject.Clear();
			this.m_PipeOrganAudioObject = null;
		}
		this.m_PipeOrganAudioClips = null;
		base.OnDisposed();
	}

	// Token: 0x040003A5 RID: 933
	[Header("Transforms")]
	[SerializeField]
	private Transform m_AudioPosition;

	// Token: 0x040003A6 RID: 934
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_PipeOrganInteract;

	// Token: 0x040003A7 RID: 935
	private AudioObject m_PipeOrganAudioObject;

	// Token: 0x040003A8 RID: 936
	private AudioClip[] m_PipeOrganAudioClips;

	// Token: 0x040003A9 RID: 937
	private int m_InteractCount;

	// Token: 0x040003AA RID: 938
	private int m_InteractMax = 5;

	// Token: 0x040003AB RID: 939
	private bool m_HasAchievement;
}
