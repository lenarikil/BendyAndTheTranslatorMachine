using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using S13Audio;
using UnityEngine;

// Token: 0x02000067 RID: 103
public class CH2MusicDepartmentController : BaseController
{
	// Token: 0x06000422 RID: 1058 RVA: 0x00019780 File Offset: 0x00017980
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SearchersMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_The_Searchers");
		this.m_SearcherScareClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH2/MUS_SearcherStartCue01");
	}

	// Token: 0x06000423 RID: 1059 RVA: 0x000197B4 File Offset: 0x000179B4
	public override void Activate()
	{
		if (GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicDepartmentObjective.IsComplete)
		{
			this.ForceComplete();
			return;
		}
		this.m_SearcherSpawnTrigger.OnEnter += this.HandleSearcherEventTriggerOnEnter;
		this.m_SearcherSpawnTrigger.SetActive(true);
	}

	// Token: 0x06000424 RID: 1060 RVA: 0x0001980C File Offset: 0x00017A0C
	private void HandleSearcherEventTriggerOnEnter(object sender, EventArgs e)
	{
		this.m_SearcherSpawnTrigger.OnEnter -= this.HandleSearcherEventTriggerOnEnter;
		if (this.m_InitialSearcher)
		{
			this.m_InitialSearcher.OnActivate += this.HandleInitialSearcherOnActivate;
			this.m_InitialSearcher.OnRespawn += this.HandleInitialSearcherOnDeath;
			Sequence sequence = DOTween.Sequence();
			S13AudioManager.Instance.InvokeEvent("evt_ch2_dept_ink_blob_fall", 0f);
			sequence.Insert(0f, this.m_SearcherInkBlob.DOLocalMoveY(-15f, 1f, false).SetEase(Ease.InQuad).OnComplete(delegate
			{
				if (this.m_InitialSearcher)
				{
					this.m_InkExplosion.ExplodeOnly();
					this.m_InitialSearcher.gameObject.SetActive(true);
					S13AudioManager.Instance.InvokeEvent("evt_ch2_dept_ink_blob_land", 0f);
				}
			}));
		}
	}

	// Token: 0x06000425 RID: 1061 RVA: 0x000198BC File Offset: 0x00017ABC
	private void HandleInitialSearcherOnActivate(object sender, EventArgs e)
	{
		this.m_InitialSearcher.OnActivate -= this.HandleInitialSearcherOnActivate;
		this.m_InkExplosion.ExplodeOnly();
		GameManager.Instance.AudioManager.Play(this.m_SearcherScareClip, AudioObjectType.MUSIC, 0, false);
		this.m_SearchersMusicObject = GameManager.Instance.AudioManager.Play(this.m_SearchersMusicClip, AudioObjectType.MUSIC, -1, false);
	}

	// Token: 0x06000426 RID: 1062 RVA: 0x00019924 File Offset: 0x00017B24
	private void HandleInitialSearcherOnDeath(object sender, EventArgs e)
	{
		this.m_InitialSearcher.OnDeath -= this.HandleInitialSearcherOnDeath;
		this.m_RandomSearchers.SetActive(true);
		for (int i = 0; i < this.m_MusicDeptSearchers.Count; i++)
		{
			SearcherAi searcherAi = this.m_MusicDeptSearchers[i];
			searcherAi.OnRespawn += this.HandleSearcherOnDeath;
			searcherAi.gameObject.SetActive(true);
		}
	}

	// Token: 0x06000427 RID: 1063 RVA: 0x00019994 File Offset: 0x00017B94
	private void HandleSearcherOnDeath(object sender, EventArgs e)
	{
		SearcherAi searcherAi = (SearcherAi)sender;
		searcherAi.OnDeath -= this.HandleSearcherOnDeath;
		if (this.m_MusicDeptSearchers.Contains(searcherAi))
		{
			this.m_MusicDeptSearchers.Remove(searcherAi);
		}
		if (this.m_MusicDeptSearchers.Count <= 0)
		{
			this.OpenDepartment();
		}
	}

	// Token: 0x06000428 RID: 1064 RVA: 0x000199EC File Offset: 0x00017BEC
	private void OpenDepartment()
	{
		if (this.m_SearchersMusicObject != null)
		{
			this.m_SearchersMusicObject.AudioSource.DOFade(0f, 1.5f).OnComplete(new TweenCallback(this.ClearSearcherMusic));
		}
		this.m_RecordingStudioDoor.Unlock();
		this.m_PoolRoomDoor.Unlock();
		this.m_GateDoor.Open();
		this.m_MusicController.Activate();
		GameManager.Instance.GameData.CurrentSaveFile.CH2Data.MusicDepartmentObjective.IsComplete = true;
		GameManager.Instance.GameDataManager.Save(false, true);
		base.SendOnComplete();
	}

	// Token: 0x06000429 RID: 1065 RVA: 0x00019A95 File Offset: 0x00017C95
	private void ClearSearcherMusic()
	{
		if (this.m_SearchersMusicObject != null)
		{
			this.m_SearchersMusicObject.Clear();
			this.m_SearchersMusicObject = null;
		}
	}

	// Token: 0x0600042A RID: 1066 RVA: 0x00019AB8 File Offset: 0x00017CB8
	private void ForceComplete()
	{
		this.m_GateDoor.ForceOpen();
		this.m_RandomSearchers.SetActive(true);
		this.m_RecordingStudioDoor.Unlock();
		this.m_PoolRoomDoor.Unlock();
		if (this.m_InitialSearcher)
		{
			this.m_InitialSearcher.Dispose();
		}
		base.SendOnComplete();
	}

	// Token: 0x0600042B RID: 1067 RVA: 0x00019B10 File Offset: 0x00017D10
	protected override void OnDisposed()
	{
		this.ClearSearcherMusic();
		this.m_SearchersMusicObject = null;
		this.m_SearchersMusicClip = null;
		this.m_SearcherScareClip = null;
		base.OnDisposed();
	}

	// Token: 0x0400038C RID: 908
	[Header("<Controllers>")]
	[SerializeField]
	private CH2MusicController m_MusicController;

	// Token: 0x0400038D RID: 909
	[Header("Searcher Spawn Trigger")]
	[SerializeField]
	private EventTrigger m_SearcherSpawnTrigger;

	// Token: 0x0400038E RID: 910
	[SerializeField]
	private InkExplosionEffect m_InkExplosion;

	// Token: 0x0400038F RID: 911
	[Header("Searcher Spawners")]
	[SerializeField]
	private Transform m_SearcherInkBlob;

	// Token: 0x04000390 RID: 912
	[SerializeField]
	private SearcherAi m_InitialSearcher;

	// Token: 0x04000391 RID: 913
	[SerializeField]
	private List<SearcherAi> m_MusicDeptSearchers;

	// Token: 0x04000392 RID: 914
	[Header("Randoms")]
	[SerializeField]
	private GameObject m_RandomSearchers;

	// Token: 0x04000393 RID: 915
	[Header("Doors")]
	[SerializeField]
	private GenericDoorController m_GateDoor;

	// Token: 0x04000394 RID: 916
	[SerializeField]
	private BaseDoorController m_RecordingStudioDoor;

	// Token: 0x04000395 RID: 917
	[SerializeField]
	private BaseDoorController m_PoolRoomDoor;

	// Token: 0x04000396 RID: 918
	[Header("DEV CHEATS")]
	[SerializeField]
	private Transform m_CheatPoint;

	// Token: 0x04000397 RID: 919
	private AudioObject m_SearchersMusicObject;

	// Token: 0x04000398 RID: 920
	private AudioClip m_SearchersMusicClip;

	// Token: 0x04000399 RID: 921
	private AudioClip m_SearcherScareClip;
}
