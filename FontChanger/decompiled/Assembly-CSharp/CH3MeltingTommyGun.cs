using System;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000AD RID: 173
public class CH3MeltingTommyGun : Interactable
{
	// Token: 0x0600080F RID: 2063 RVA: 0x000335A2 File Offset: 0x000317A2
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_RenderObjects[0].sharedMaterial.SetFloat("_MeltPercentage", 0f);
		this.m_GunMeltClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_tommygunmelt");
	}

	// Token: 0x06000810 RID: 2064 RVA: 0x000335DC File Offset: 0x000317DC
	public override void OnInteract()
	{
		this.m_Drips.Play();
		this.m_RenderObjects[0].sharedMaterial.DOFloat(1f, "_MeltPercentage", 1.5f).SetEase(Ease.InOutQuad).OnComplete(new TweenCallback(this.MeltOnComplete));
	}

	// Token: 0x06000811 RID: 2065 RVA: 0x00033630 File Offset: 0x00031830
	private void MeltOnComplete()
	{
		this.m_Drips.Stop();
		Object.Destroy(this.m_Drips.gameObject, 5f);
		this.m_Explosion.transform.SetParent(null);
		this.m_Explosion.Emit(20);
		Object.Destroy(this.m_Explosion.gameObject, 5f);
		GameManager.Instance.AudioManager.PlayAtPosition(this.m_GunMeltClip, base.transform.position, AudioObjectType.SOUND_EFFECT, 0, false, null);
		for (int i = 0; i < this.m_RenderObjects.Length; i++)
		{
			this.m_RenderObjects[i].enabled = false;
		}
	}

	// Token: 0x0400071A RID: 1818
	[SerializeField]
	private ParticleSystem m_Explosion;

	// Token: 0x0400071B RID: 1819
	[SerializeField]
	private ParticleSystem m_Drips;

	// Token: 0x0400071C RID: 1820
	[SerializeField]
	private Renderer[] m_RenderObjects;

	// Token: 0x0400071D RID: 1821
	private AudioClip m_GunMeltClip;
}
