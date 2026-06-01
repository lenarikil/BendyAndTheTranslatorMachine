using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200007A RID: 122
public class CH3BoneController : TMGMonoBehaviour
{
	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x06000548 RID: 1352 RVA: 0x0002189B File Offset: 0x0001FA9B
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x000218AC File Offset: 0x0001FAAC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Bone.SetActive(false);
		this.m_PickupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_genericpickup");
		this.m_TakeBoneClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_boristakesbone");
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x000218EC File Offset: 0x0001FAEC
	public void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasBorisBone)
		{
			this.m_Bone.gameObject.SetActive(true);
			this.m_Bone.transform.SetParent(this.m_Boris.Mouth);
			this.m_Bone.transform.localPosition = Vector3.zero;
			this.m_Bone.transform.localEulerAngles = Vector3.zero;
			base.Dispose();
			return;
		}
		this.m_Bone.SetActive(true);
		this.m_Bone.OnInteracted += this.HandleBoneOnInteracted;
	}

	// Token: 0x0600054B RID: 1355 RVA: 0x00021994 File Offset: 0x0001FB94
	private void HandleBoneOnInteracted(object sender, EventArgs e)
	{
		this.m_Bone.OnInteracted -= this.HandleBoneOnInteracted;
		this.m_Bone.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_PickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Bone.gameObject.SetActive(false);
		this.m_Bone.transform.SetParent(this.m_Boris.Mouth);
		this.m_Bone.transform.localPosition = Vector3.zero;
		this.m_Bone.transform.localEulerAngles = Vector3.zero;
		this.m_Boris.Interact.SetActive(true);
		this.m_Boris.Interact.OnInteracted += this.HandleBorisOnInteracted;
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00021A60 File Offset: 0x0001FC60
	private void HandleBorisOnInteracted(object sender, EventArgs e)
	{
		this.m_Boris.Interact.OnInteracted -= this.HandleBorisOnInteracted;
		this.m_Boris.Interact.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_TakeBoneClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Bone.gameObject.SetActive(true);
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.KNICK_KNACK_PADDYWHACK);
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasBorisBone = true;
		base.Dispose();
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00021AF8 File Offset: 0x0001FCF8
	protected override void OnDisposed()
	{
		this.m_PickupClip = null;
		this.m_TakeBoneClip = null;
		if (this.m_Boris)
		{
			this.m_Boris.Interact.OnInteracted -= this.HandleBorisOnInteracted;
		}
		if (this.m_Bone)
		{
			this.m_Bone.OnInteracted -= this.HandleBoneOnInteracted;
		}
		base.OnDisposed();
	}

	// Token: 0x040004CD RID: 1229
	[Header("Interactables")]
	[SerializeField]
	private Interactable m_Bone;

	// Token: 0x040004CE RID: 1230
	private AudioClip m_PickupClip;

	// Token: 0x040004CF RID: 1231
	private AudioClip m_TakeBoneClip;
}
