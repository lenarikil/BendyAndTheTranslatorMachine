using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000070 RID: 112
public class CH2SearcherBattleController : BaseController
{
	// Token: 0x060004A3 RID: 1187 RVA: 0x0001D4EC File Offset: 0x0001B6EC
	public override void InitOnComplete()
	{
		this.m_SammyBalcony.SetActive(false);
		this.m_FinaleTrigger.SetActive(false);
		this.m_ExitTrigger.SetActive(false);
		for (int i = 0; i < this.m_Searchers.Count; i++)
		{
			this.m_Searchers[i].gameObject.SetActive(false);
		}
		this.m_SearcherMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_The_Searchers");
		this.m_SearcherMusicStartClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_SearcherStartCue01");
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x0001D574 File Offset: 0x0001B774
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InfirmaryObjective.IsStarted)
		{
			this.ForceComplete();
			return;
		}
		this.m_Door.Close(0f, Ease.Linear);
		this.m_Door.Lock();
		this.m_SammyBalcony.SetActive(true);
		this.m_FinaleTrigger.OnEnter += this.HandleFinaleTriggerOnEnter;
		this.m_FinaleTrigger.SetActive(true);
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x0001D5F4 File Offset: 0x0001B7F4
	private void HandleFinaleTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_FinaleTrigger.OnEnter -= this.HandleFinaleTriggerOnEnter;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnSpawned;
		for (int i = 0; i < this.m_Searchers.Count; i++)
		{
			SearcherAi searcherAi = this.m_Searchers[i];
			searcherAi.OnRespawn += this.HandleSearcherOnRespawn;
			searcherAi.gameObject.SetActive(true);
		}
		GameManager.Instance.AudioManager.Play(this.m_SearcherMusicStartClip, AudioObjectType.MUSIC, 0, false).OnComplete += delegate(object _sender, EventArgs _e)
		{
			this.m_SearcherMusic = GameManager.Instance.AudioManager.Play(this.m_SearcherMusicClip, AudioObjectType.MUSIC, -1, false);
		};
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x0001D6A0 File Offset: 0x0001B8A0
	private void HandlePlayerOnSpawned(object sender, EventArgs e)
	{
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		this.ClearSearcherMusic();
		this.m_Door.ForceOpen(145f);
		this.m_Door.Lock();
		this.m_SammyBalcony.SetActive(false);
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SanctuaryObjective.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InfirmaryObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x0001D750 File Offset: 0x0001B950
	private void HandleSearcherOnRespawn(object sender, EventArgs e)
	{
		SearcherAi searcherAi = (SearcherAi)sender;
		if (this.m_Searchers.Contains(searcherAi))
		{
			this.m_Searchers.Remove(searcherAi);
		}
		if (this.m_Searchers.Count <= 0)
		{
			this.m_PostFightSearchers.SetActive(true);
			this.OpenDoor();
		}
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x0001D79F File Offset: 0x0001B99F
	public void OpenDoor()
	{
		this.ClearSearcherMusic();
		this.m_Door.Unlock();
		this.m_ExitTrigger.OnEnter += this.HandleExitTriggerOnEnter;
		this.m_ExitTrigger.SetActive(true);
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x0001D7D8 File Offset: 0x0001B9D8
	private void HandleExitTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_ExitTrigger.OnEnter -= this.HandleExitTriggerOnEnter;
		this.m_SammyBalcony.SetActive(false);
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.SanctuaryObjective.IsComplete = true;
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.InfirmaryObjective.IsStarted = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x0001D87D File Offset: 0x0001BA7D
	private void ClearSearcherMusic()
	{
		if (this.m_SearcherMusic != null)
		{
			this.m_SearcherMusic.AudioSource.DOFade(0f, 5f).OnComplete(delegate
			{
				if (this.m_SearcherMusic != null)
				{
					this.m_SearcherMusic.Clear();
					this.m_SearcherMusic = null;
				}
			});
		}
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x0001D8BC File Offset: 0x0001BABC
	private void ForceComplete()
	{
		S13AudioManager.Instance.InvokeEvent("evt_CH2_save_point_08", 0f);
		this.m_SammyBalcony.SetActive(false);
		this.m_Door.ForceOpen(-145f);
		this.m_Door.Lock();
		base.SendOnComplete();
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x0001D90C File Offset: 0x0001BB0C
	protected override void OnDisposed()
	{
		if (GameManager.Instance.Player)
		{
			GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		}
		this.ClearSearcherMusic();
		this.m_SearcherMusicClip = null;
		this.m_SearcherMusicStartClip = null;
		base.OnDisposed();
	}

	// Token: 0x04000420 RID: 1056
	[Header("Objective: Defeat The Searchers")]
	[SerializeField]
	private GameObject m_SammyBalcony;

	// Token: 0x04000421 RID: 1057
	[SerializeField]
	private GameObject m_PostFightSearchers;

	// Token: 0x04000422 RID: 1058
	[SerializeField]
	private List<SearcherAi> m_Searchers;

	// Token: 0x04000423 RID: 1059
	[SerializeField]
	private EventTrigger m_FinaleTrigger;

	// Token: 0x04000424 RID: 1060
	[SerializeField]
	private EventTrigger m_ExitTrigger;

	// Token: 0x04000425 RID: 1061
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x04000426 RID: 1062
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000427 RID: 1063
	private AudioObject m_SearcherMusic;

	// Token: 0x04000428 RID: 1064
	private AudioClip m_SearcherMusicClip;

	// Token: 0x04000429 RID: 1065
	private AudioClip m_SearcherMusicStartClip;
}
