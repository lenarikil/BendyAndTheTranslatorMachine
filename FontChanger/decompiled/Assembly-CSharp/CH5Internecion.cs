using System;
using Ai;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000EB RID: 235
public class CH5Internecion : TMGMonoBehaviour
{
	// Token: 0x06000B0C RID: 2828 RVA: 0x000456A0 File Offset: 0x000438A0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (!GameManager.Instance.GameData.CurrentSaveFile.HasDied && GameManager.Instance.GameData.CurrentSaveFile.Internecions[0] == 0 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[1] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[2] == 1 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[3] == 4 && GameManager.Instance.GameData.CurrentSaveFile.Internecions[4] == 0)
		{
			this.m_InternecionWeapon.SetActive(true);
			this.m_Searchers.SetActive(false);
			this.m_Weapon.gameObject.SetActive(true);
			this.m_Weapon.Interaction.SetActive(true);
			this.m_Weapon.OnInteract += this.HandleWeaponOnInteract;
			for (int i = 0; i < this.m_ButcherGang.Length; i++)
			{
				this.m_ButcherGang[i].OnDeath += this.HandleButcherGangOnDeath;
			}
			GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandlePlayerOnDeath;
			this.m_RumbleClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Rumble_Loop_01");
			return;
		}
		this.m_InternecionWeapon.SetActive(false);
		this.m_Searchers.SetActive(false);
		this.m_Weapon.Interaction.SetActive(false);
		this.m_Weapon.gameObject.SetActive(false);
		this.m_SammySearcher.gameObject.SetActive(false);
		base.Dispose();
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0004585A File Offset: 0x00043A5A
	private void HandleWeaponOnInteract(object sender, EventArgs e)
	{
		this.m_Weapon.OnInteract -= this.HandleWeaponOnInteract;
		this.m_Searchers.SetActive(true);
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x00045880 File Offset: 0x00043A80
	private void HandleButcherGangOnDeath(object sender, EventArgs e)
	{
		(sender as ButcherGangAi).OnDeath -= this.HandleButcherGangOnDeath;
		this.m_ButcherGangCount++;
		if (this.m_ButcherGangCount >= this.m_ButcherGang.Length)
		{
			this.m_SammySearcher.gameObject.SetActive(true);
			this.m_SammySearcher.OnDeath += this.HandleSammySearcherOnDeath;
		}
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x000458EC File Offset: 0x00043AEC
	private void HandleSammySearcherOnDeath(object sender, EventArgs e)
	{
		this.m_SammySearcher.OnDeath -= this.HandleSammySearcherOnDeath;
		Object.Instantiate<BrokenWeapon>(this.m_WeaponBroken).Break(this.m_Weapon.transform, this.m_Weapon.transform.position - this.m_Weapon.transform.forward * 2f);
		GameManager.Instance.Player.UnEquipWeapon();
		this.m_Weapon.Dispose();
		GameManager.Instance.GameData.CurrentSaveFile.CH5Data.InternecionValue = 414;
		GameManager.Instance.GameDataManager.Save(true, false);
		GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
		});
		this.m_RumbleAudio = GameManager.Instance.AudioManager.Play(this.m_RumbleClip, AudioObjectType.SOUND_EFFECT, -1, false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(5f, 0.1f, 15, 90f, false, false).OnComplete(new TweenCallback(this.ScreenRumbleOnComplete));
		for (int i = 0; i < this.m_BrokenClips.Length; i++)
		{
			GameManager.Instance.AudioManager.Play(this.m_BrokenClips[i], AudioObjectType.SOUND_EFFECT, 0, false);
		}
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x00045A6C File Offset: 0x00043C6C
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		this.m_InternecionWeapon.SetActive(false);
		if (this.m_Weapon != null)
		{
			this.m_Weapon.Dispose();
		}
		if (GameManager.Instance.Player.WeaponGameObject != null)
		{
			Object.Destroy(GameManager.Instance.Player.WeaponGameObject);
		}
		base.Dispose();
	}

	// Token: 0x06000B11 RID: 2833 RVA: 0x00045AF0 File Offset: 0x00043CF0
	private void ScreenRumbleOnComplete()
	{
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOLocalMove(Vector3.zero, 0.5f, false);
		this.m_RumbleAudio.AudioSource.DOFade(0f, 1f).OnComplete(delegate
		{
			if (this.m_RumbleAudio != null)
			{
				this.m_RumbleAudio.Clear();
				this.m_RumbleAudio = null;
			}
			base.Dispose();
		});
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x00045B60 File Offset: 0x00043D60
	protected override void OnDisposed()
	{
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		if (this.m_Weapon != null)
		{
			this.m_Weapon.OnInteract -= this.HandleWeaponOnInteract;
		}
		if (this.m_SammySearcher != null)
		{
			this.m_SammySearcher.OnDeath -= this.HandleSammySearcherOnDeath;
		}
		for (int i = 0; i < this.m_ButcherGang.Length; i++)
		{
			if (this.m_ButcherGang[i] != null)
			{
				this.m_ButcherGang[i].OnDeath -= this.HandleButcherGangOnDeath;
			}
		}
		if (this.m_RumbleAudio != null)
		{
			this.m_RumbleAudio.Clear();
			this.m_RumbleAudio = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040009CD RID: 2509
	[SerializeField]
	private GameObject m_InternecionWeapon;

	// Token: 0x040009CE RID: 2510
	[SerializeField]
	private MeleeWeapon m_Weapon;

	// Token: 0x040009CF RID: 2511
	[SerializeField]
	private BrokenWeapon m_WeaponBroken;

	// Token: 0x040009D0 RID: 2512
	[SerializeField]
	private GameObject m_Searchers;

	// Token: 0x040009D1 RID: 2513
	[SerializeField]
	private SearcherAi m_SammySearcher;

	// Token: 0x040009D2 RID: 2514
	[SerializeField]
	private ButcherGangAi[] m_ButcherGang;

	// Token: 0x040009D3 RID: 2515
	[SerializeField]
	private AudioClip[] m_BrokenClips;

	// Token: 0x040009D4 RID: 2516
	private int m_ButcherGangCount;

	// Token: 0x040009D5 RID: 2517
	private AudioClip m_RumbleClip;

	// Token: 0x040009D6 RID: 2518
	private AudioObject m_RumbleAudio;
}
