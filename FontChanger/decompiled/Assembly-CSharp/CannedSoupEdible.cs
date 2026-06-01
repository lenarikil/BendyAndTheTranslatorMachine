using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000194 RID: 404
public class CannedSoupEdible : Interactable
{
	// Token: 0x0600116C RID: 4460 RVA: 0x00063274 File Offset: 0x00061474
	public override void OnInteract()
	{
		this.PlayEatSound();
		base.Dispose();
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x00063284 File Offset: 0x00061484
	public void PlayEatSound()
	{
		GameManager.Instance.Heal();
		if (this.m_AudioClips == null || this.m_AudioClips.Count <= 0)
		{
			return;
		}
		int num = Random.Range(0, this.m_AudioClips.Count);
		GameManager.Instance.AudioManager.Play(this.m_AudioClips[num], AudioObjectType.SOUND_EFFECT, 0, false);
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x000632E4 File Offset: 0x000614E4
	public int SetID(int CurrentIDCount)
	{
		if (this.ID != -1)
		{
			return this.ID;
		}
		return this.ID = ++CurrentIDCount;
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x00063310 File Offset: 0x00061510
	public int GetID()
	{
		if (this.ID != -1)
		{
			return this.ID;
		}
		return -1;
	}

	// Token: 0x06001170 RID: 4464 RVA: 0x00063323 File Offset: 0x00061523
	public void ResetID()
	{
		this.ID = -1;
	}

	// Token: 0x04001125 RID: 4389
	[Header("ID")]
	[SerializeField]
	private int ID = -1;

	// Token: 0x04001126 RID: 4390
	[Header("Sounds")]
	[SerializeField]
	private List<AudioClip> m_AudioClips;

	// Token: 0x04001127 RID: 4391
	private static ItemIDManager m_idManager;
}
