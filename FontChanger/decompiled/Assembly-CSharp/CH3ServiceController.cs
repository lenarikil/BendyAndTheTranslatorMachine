using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x0200008E RID: 142
public class CH3ServiceController : BaseController
{
	// Token: 0x06000667 RID: 1639 RVA: 0x000296E6 File Offset: 0x000278E6
	public override void Init()
	{
		base.Init();
		this.m_BreakablePlanks.SetActive(false);
		this.m_FakePlanks.SetActive(true);
	}

	// Token: 0x06000668 RID: 1640 RVA: 0x00029708 File Offset: 0x00027908
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SearcherMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_The_Searchers");
		this.m_FriendsMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_oldfriendsnewfaces");
		this.m_LaughingMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH3/MUS_CH3_whoslaughingnow_Loop");
		this.m_RumbleClip = GameManager.Instance.GetAudioClip("Audio/SFX/SFX_Rumble_Loop_01");
	}

	// Token: 0x06000669 RID: 1641 RVA: 0x00029770 File Offset: 0x00027970
	public override void Activate()
	{
		if (this.m_IsActive)
		{
			return;
		}
		this.m_IsActive = true;
		this.m_BreakablePlanks.SetActive(true);
		this.m_FakePlanks.SetActive(false);
		if (this.CheckInternecion() && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue != 414)
		{
			GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandlePlayerOnDeath;
			this.Initialize();
		}
	}

	// Token: 0x0600066A RID: 1642 RVA: 0x000297F4 File Offset: 0x000279F4
	private bool CheckInternecion()
	{
		return !GameManager.Instance.GameData.CurrentSaveFile.CH3Data.ChoseDevilsPath && !GameManager.Instance.GameData.CurrentSaveFile.CH3Data.HasDied && GameManager.Instance.GameData.CurrentSaveFile.CH3Data.Toy == 1;
	}

	// Token: 0x0600066B RID: 1643 RVA: 0x00029855 File Offset: 0x00027A55
	private void Initialize()
	{
		this.m_Lever01.OnComplete += this.HandleLever01OnComplete;
		this.m_Lever01.Activate(false);
	}

	// Token: 0x0600066C RID: 1644 RVA: 0x0002987C File Offset: 0x00027A7C
	private void HandleLever01OnComplete(object sender, EventArgs e)
	{
		this.m_Lever01.OnComplete -= this.HandleLever01OnComplete;
		this.m_Door.Close();
		this.m_Door.Lock();
		this.m_Music = GameManager.Instance.AudioManager.Play(this.m_FriendsMusicClip, AudioObjectType.MUSIC, -1, false);
		for (int i = 0; i < this.m_SearcherSpawners.Count; i++)
		{
			SearcherBossAi searcherBossAi = GameManager.Instance.AssetManager.CreateAsset<SearcherBossAi>("GamePlay/Characters/Ai_Searcher_MiniBoss");
			searcherBossAi.transform.position = this.m_SearcherSpawners[i].position;
			searcherBossAi.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			searcherBossAi.OnDeath += this.HandleSearcherOnDeath;
			this.m_Searchers.Add(searcherBossAi);
		}
	}

	// Token: 0x0600066D RID: 1645 RVA: 0x00029968 File Offset: 0x00027B68
	private void HandleSearcherOnDeath(object sender, EventArgs e)
	{
		SearcherBossAi searcherBossAi = (SearcherBossAi)sender;
		searcherBossAi.OnDeath -= this.HandleSearcherOnDeath;
		if (this.m_Searchers.Contains(searcherBossAi))
		{
			this.m_Searchers.Remove(searcherBossAi);
		}
		if (this.m_Searchers.Count <= 0)
		{
			this.ClearMusic();
			this.m_Door.Unlock();
			this.m_Door.Open(1f, Ease.OutQuad, 145f);
			this.m_Lever02.OnComplete += this.HandleLever02OnComplete;
			this.m_Lever02.Activate(false);
		}
	}

	// Token: 0x0600066E RID: 1646 RVA: 0x00029A04 File Offset: 0x00027C04
	private void HandleLever02OnComplete(object sender, EventArgs e)
	{
		this.m_Lever02.OnComplete -= this.HandleLever02OnComplete;
		this.m_Door.Close();
		this.m_Door.Lock();
		this.m_Music = GameManager.Instance.AudioManager.Play(this.m_LaughingMusicClip, AudioObjectType.MUSIC, -1, false);
		string[] array = new string[] { "GamePlay/Characters/Ai_Striker", "GamePlay/Characters/Ai_Striker", "GamePlay/Characters/Ai_Striker", "GamePlay/Characters/Ai_Piper", "GamePlay/Characters/Ai_Piper", "GamePlay/Characters/Ai_Piper", "GamePlay/Characters/Ai_Fisher", "GamePlay/Characters/Ai_Fisher", "GamePlay/Characters/Ai_Fisher" };
		this.m_ButcherGangSpawners.Shuffle<Transform>();
		for (int i = 0; i < this.m_ButcherGangSpawners.Count; i++)
		{
			ButcherGangAi butcherGangAi = GameManager.Instance.AssetManager.CreateAsset<ButcherGangAi>(array[i]);
			butcherGangAi.transform.position = this.m_ButcherGangSpawners[i].position;
			butcherGangAi.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			butcherGangAi.OnDeath += this.HandleButcherGangOnDeath;
			this.m_ButcherGang.Add(butcherGangAi);
		}
	}

	// Token: 0x0600066F RID: 1647 RVA: 0x00029B48 File Offset: 0x00027D48
	private void HandleButcherGangOnDeath(object sender, EventArgs e)
	{
		ButcherGangAi butcherGangAi = (ButcherGangAi)sender;
		butcherGangAi.OnDeath -= this.HandleSearcherOnDeath;
		if (this.m_ButcherGang.Contains(butcherGangAi))
		{
			this.m_ButcherGang.Remove(butcherGangAi);
		}
		if (this.m_ButcherGang.Count <= 0)
		{
			this.ClearMusic();
			this.m_Door.Unlock();
			this.m_Door.Open(1f, Ease.OutQuad, 145f);
			this.m_Lever03.OnComplete += this.HandleLever03OnComplete;
			this.m_Lever03.Activate(false);
		}
	}

	// Token: 0x06000670 RID: 1648 RVA: 0x00029BE4 File Offset: 0x00027DE4
	private void HandleLever03OnComplete(object sender, EventArgs e)
	{
		this.m_Lever03.OnComplete -= this.HandleLever03OnComplete;
		this.m_Door.Close();
		this.m_Door.Lock();
		this.m_Music = GameManager.Instance.AudioManager.Play(this.m_SearcherMusicClip, AudioObjectType.MUSIC, -1, false);
		this.m_SearcherBoss = GameManager.Instance.AssetManager.CreateAsset<SearcherBossAi>("GamePlay/Characters/Ai_Searcher_Boss");
		this.m_SearcherBoss.transform.position = this.m_SearcherBossSpawner.position;
		this.m_SearcherBoss.transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
		this.m_SearcherBoss.OnDeath += this.HandleSearcherBossOnDeath;
	}

	// Token: 0x06000671 RID: 1649 RVA: 0x00029CB8 File Offset: 0x00027EB8
	private void HandleSearcherBossOnDeath(object sender, EventArgs e)
	{
		this.m_SearcherBoss.OnDeath -= this.HandleSearcherBossOnDeath;
		this.ClearMusic();
		this.m_Door.Unlock();
		this.m_Door.Open(1f, Ease.OutQuad, 145f);
		this.Complete();
	}

	// Token: 0x06000672 RID: 1650 RVA: 0x00029D0C File Offset: 0x00027F0C
	private void Complete()
	{
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		GameManager.Instance.GameData.CurrentSaveFile.Internecions[2] = 1;
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue = 414;
		GameManager.Instance.GameDataManager.Save(true, false);
		GameManager.Instance.GameCamera.VisionEffect.BeginEffect(false);
		DOTween.Sequence().InsertCallback(1f, delegate
		{
			GameManager.Instance.GameCamera.VisionEffect.EndEffect(false);
		});
		this.m_RumbleAudio = GameManager.Instance.AudioManager.Play(this.m_RumbleClip, AudioObjectType.SOUND_EFFECT, -1, false);
		GameManager.Instance.GameCamera.transform.DOShakePosition(5f, 0.1f, 15, 90f, false, false).OnComplete(new TweenCallback(this.ScreenRumbleOnComplete));
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x00029E1C File Offset: 0x0002801C
	private void ScreenRumbleOnComplete()
	{
		GameManager.Instance.GameCamera.transform.DOKill(false);
		GameManager.Instance.GameCamera.transform.DOLocalMove(Vector3.zero, 0.5f, false);
		this.m_RumbleAudio.AudioSource.DOFade(0f, 1f).SetEase(Ease.Linear).OnComplete(delegate
		{
			this.m_RumbleAudio.Clear();
			this.m_RumbleAudio = null;
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.InternecionValue = 414;
			GameManager.Instance.GameDataManager.Save(false, true);
			base.SendOnComplete();
		});
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x00029E94 File Offset: 0x00028094
	private void ClearMusic()
	{
		AudioObject audio = this.m_Music;
		this.m_Music = null;
		if (audio != null)
		{
			audio.AudioSource.DOFade(0f, 2f).SetEase(Ease.Linear).OnComplete(delegate
			{
				audio.Clear();
			});
		}
	}

	// Token: 0x06000675 RID: 1653 RVA: 0x00029EFC File Offset: 0x000280FC
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		this.m_Lever01.Reset();
		this.m_Lever01.OnComplete -= this.HandleLever01OnComplete;
		this.m_Lever01.OnComplete += this.HandleLever01OnComplete;
		this.m_Lever02.Disable();
		this.m_Lever02.OnComplete -= this.HandleLever02OnComplete;
		this.m_Lever03.Disable();
		this.m_Lever03.OnComplete -= this.HandleLever03OnComplete;
		this.ClearMusic();
		for (int i = 0; i < this.m_Searchers.Count; i++)
		{
			this.m_Searchers[i].Dispose();
		}
		this.m_Searchers.Clear();
		for (int j = 0; j < this.m_ButcherGang.Count; j++)
		{
			this.m_ButcherGang[j].Dispose();
		}
		this.m_ButcherGang.Clear();
		if (this.m_SearcherBoss != null)
		{
			this.m_SearcherBoss.Dispose();
		}
		this.m_SearcherBoss = null;
		this.m_Door.Unlock();
		this.m_Door.Open(1f, Ease.OutQuad, 145f);
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x0002A034 File Offset: 0x00028234
	protected override void OnDisposed()
	{
		if (this.m_RumbleAudio != null)
		{
			this.m_RumbleAudio.Clear();
			this.m_RumbleAudio = null;
		}
		if (this.m_Music != null)
		{
			this.m_Music.Clear();
			this.m_Music = null;
		}
		this.m_SearcherMusicClip = null;
		this.m_FriendsMusicClip = null;
		this.m_LaughingMusicClip = null;
		this.m_RumbleClip = null;
		base.OnDisposed();
	}

	// Token: 0x040005E2 RID: 1506
	[Header("Searcher Spawners")]
	[SerializeField]
	private List<Transform> m_SearcherSpawners;

	// Token: 0x040005E3 RID: 1507
	[Header("Butcher Gang Spawners")]
	[SerializeField]
	private List<Transform> m_ButcherGangSpawners;

	// Token: 0x040005E4 RID: 1508
	[Header("Searcher Boss Spawners")]
	[SerializeField]
	private Transform m_SearcherBossSpawner;

	// Token: 0x040005E5 RID: 1509
	[Header("Planks")]
	[SerializeField]
	private GameObject m_FakePlanks;

	// Token: 0x040005E6 RID: 1510
	[SerializeField]
	private GameObject m_BreakablePlanks;

	// Token: 0x040005E7 RID: 1511
	[Space]
	[SerializeField]
	private CH3LeverLight m_Lever01;

	// Token: 0x040005E8 RID: 1512
	[SerializeField]
	private CH3LeverLight m_Lever02;

	// Token: 0x040005E9 RID: 1513
	[SerializeField]
	private CH3LeverLight m_Lever03;

	// Token: 0x040005EA RID: 1514
	[Header("Door")]
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x040005EB RID: 1515
	private List<SearcherBossAi> m_Searchers = new List<SearcherBossAi>();

	// Token: 0x040005EC RID: 1516
	private List<ButcherGangAi> m_ButcherGang = new List<ButcherGangAi>();

	// Token: 0x040005ED RID: 1517
	private SearcherBossAi m_SearcherBoss;

	// Token: 0x040005EE RID: 1518
	private AudioObject m_Music;

	// Token: 0x040005EF RID: 1519
	private AudioObject m_RumbleAudio;

	// Token: 0x040005F0 RID: 1520
	private AudioClip m_SearcherMusicClip;

	// Token: 0x040005F1 RID: 1521
	private AudioClip m_FriendsMusicClip;

	// Token: 0x040005F2 RID: 1522
	private AudioClip m_LaughingMusicClip;

	// Token: 0x040005F3 RID: 1523
	private AudioClip m_RumbleClip;
}
