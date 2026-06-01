using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x020000EE RID: 238
public class CH5LostHarbourBattleController : BaseController
{
	// Token: 0x06000B3F RID: 2879 RVA: 0x00047300 File Offset: 0x00045500
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_SpawnNodes = base.GetComponentsInChildren<SpawnerNode>();
		this.m_OpenSpawnNodes.AddRange(this.m_SpawnNodes);
		SpecialSpawnerNode[] componentsInChildren = base.GetComponentsInChildren<SpecialSpawnerNode>();
		this.m_LostOnesNodes.AddRange(componentsInChildren);
		this.CreateWave(2f, new BaseAiController[] { this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher, this.m_Searcher });
		this.CreateWave(2f, new BaseAiController[] { this.m_Searcher, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_Searcher, this.m_LostOne, this.m_Searcher });
		this.CreateWave(3f, new BaseAiController[] { this.m_Searcher, this.m_Searcher, this.m_LostOneWeapon, this.m_Searcher, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_LostOne });
		this.CreateWave(4f, new BaseAiController[] { this.m_Searcher, this.m_LostOneWeapon, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_LostOne, this.m_Searcher, this.m_LostOneWeapon, this.m_Searcher, this.m_LostOne });
		this.CreateWave(4f, new BaseAiController[] { this.m_LostOne, this.m_LostOne, this.m_LostOne, this.m_LostOne, this.m_LostOne, this.m_LostOneWeapon, this.m_LostOneWeapon, this.m_LostOneWeapon, this.m_LostOneWeapon, this.m_LostOneWeapon });
		this.CreateWave(5f, new BaseAiController[] { this.m_Miner, this.m_Miner, this.m_Miner });
		this.m_AttackWaves = new List<CH5LostHarbourBattleController.Wave>(this.m_AttackWavesTemplate);
		this.m_StandTogetherClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_StandingTogether");
		this.m_StandTogetherFinisherClip = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_StandingTogether_Finisher");
		this.m_AllisonBattleClips = GameManager.Instance.GetAudioClips("Audio/DIA/CH5/AliceA/Battle");
	}

	// Token: 0x06000B40 RID: 2880 RVA: 0x000475E0 File Offset: 0x000457E0
	public override void Activate()
	{
		this.m_IsActive = true;
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned += this.HandlePlayerOnSpawned;
		GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandlePlayerOnDeath;
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x00047634 File Offset: 0x00045834
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		this.m_HasDied = true;
		this.m_Timer += 200f;
		this.m_IsDead = true;
	}

	// Token: 0x06000B42 RID: 2882 RVA: 0x00047658 File Offset: 0x00045858
	public void EnableMusic()
	{
		this.m_MusicObject = GameManager.Instance.AudioManager.Play(this.m_StandTogetherClip, AudioObjectType.MUSIC, -1, false);
		this.m_MusicObject.AudioSource.volume = 0f;
		this.m_MusicObject.AudioSource.DOFade(1f, 2f);
	}

	// Token: 0x06000B43 RID: 2883 RVA: 0x000476B4 File Offset: 0x000458B4
	private void Update()
	{
		if (GameManager.Instance.isPaused || !this.m_IsActive)
		{
			return;
		}
		if (this.m_SpawnEnemyDelayTimer <= 0f)
		{
			if (this.m_AiStackToSpawn.Count > 0)
			{
				this.SpawnEnemy();
				if (this.m_CurrentActiveEnemies.Count >= 2)
				{
					this.m_SpawnEnemyDelayTimer = 0.75f;
				}
			}
			else if (this.m_CurrentActiveEnemies.Count == 0)
			{
				if (this.m_IsBattleComplete)
				{
					this.m_IsActive = false;
					if (this.m_MusicObject)
					{
						this.m_MusicObject.Clear();
						this.m_MusicObject = null;
					}
					GameManager.Instance.AudioManager.Play(this.m_StandTogetherFinisherClip, AudioObjectType.MUSIC, 0, false);
					this.BeginBattleComplete().OnComplete(new TweenCallback(this.BattleOnComplete));
					return;
				}
				if (this.m_AttackWaves.Count <= 0)
				{
					this.m_AttackWaves = new List<CH5LostHarbourBattleController.Wave>(this.m_AttackWavesTemplate);
				}
				this.m_AiStackToSpawn.AddRange(this.m_AttackWaves[0].m_AiStack);
				this.m_AttackWaves.RemoveAt(0);
				AudioClip audioClip = null;
				if (this.m_AttackWaves.Count == 4)
				{
					audioClip = this.m_AllisonBattleClips[0];
				}
				else if (this.m_AttackWaves.Count == 3)
				{
					audioClip = this.m_AllisonBattleClips[1];
				}
				else if (this.m_AttackWaves.Count == 2)
				{
					audioClip = this.m_AllisonBattleClips[2];
				}
				else if (this.m_AttackWaves.Count == 1)
				{
					audioClip = this.m_AllisonBattleClips[3];
				}
				if (audioClip != null)
				{
					this.m_Allison.DoSpeak(audioClip.length);
					GameManager.Instance.AudioManager.PlayAtPosition(audioClip, this.m_Allison.transform.position, AudioObjectType.DIALOGUE, 0, false, this.m_Allison.transform);
				}
			}
		}
		else
		{
			this.m_SpawnEnemyDelayTimer -= Time.deltaTime;
		}
		this.m_Timer += Time.deltaTime;
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x000478A8 File Offset: 0x00045AA8
	private Sequence BeginBattleComplete()
	{
		Sequence sequence = DOTween.Sequence();
		foreach (object obj in this.m_PoolParent)
		{
			Transform transform = (Transform)obj;
			sequence.Insert(0.25f, transform.DOScale(0f, Random.Range(3f, 5f)).SetEase(Ease.InQuad));
		}
		return sequence;
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00047930 File Offset: 0x00045B30
	private void BattleOnComplete()
	{
		this.m_PoolParent.gameObject.SetActive(false);
		if (!this.m_IsDead)
		{
			this.EndBattle();
		}
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x00047954 File Offset: 0x00045B54
	private void EndBattle()
	{
		GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		GameManager.Instance.AchievementManager.SetAchievement(AchievementName.SHADOWS_AND_SUFFERING);
		if (!this.m_HasDied && this.m_Timer < this.m_TimerMax)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.AGGRESSION);
		}
		base.SendOnComplete();
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x000479DF File Offset: 0x00045BDF
	private void HandlePlayerOnSpawned(object sender, EventArgs e)
	{
		this.m_IsDead = false;
		if (this.m_IsBattleComplete)
		{
			DOTween.Sequence().InsertCallback(2f, new TweenCallback(this.EndBattle));
		}
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x00047A0C File Offset: 0x00045C0C
	private void CreateWave(float delay, params BaseAiController[] ai)
	{
		this.m_AttackWavesTemplate.Add(new CH5LostHarbourBattleController.Wave(delay, ai));
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x00047A20 File Offset: 0x00045C20
	private void SpawnEnemy()
	{
		Transform spawnNode = this.GetSpawnNode(this.m_AiStackToSpawn[0] is LostOneFightAi);
		if (!this.m_SpawnPuddles.Contains(spawnNode))
		{
			this.m_SpawnPuddles.Add(spawnNode);
			Transform transform = GameManager.Instance.AssetManager.CreateAsset<Transform>("GamePlay/Particles/Searcher_SpawnPool");
			transform.position = spawnNode.position;
			transform.eulerAngles = new Vector3(0f, Random.Range(0f, 360f), 0f);
			if (this.m_PoolParent)
			{
				transform.SetParent(this.m_PoolParent);
			}
		}
		BaseAiController baseAiController = Object.Instantiate<BaseAiController>(this.m_AiStackToSpawn[0], spawnNode.transform.position, spawnNode.transform.rotation);
		baseAiController.OnHide += this.HandleEnemyOnHide;
		baseAiController.OnDeath += this.EnemyOnDeath;
		this.m_CurrentActiveEnemies.Add(baseAiController);
		this.m_AiStackToSpawn.RemoveAt(0);
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x00047B28 File Offset: 0x00045D28
	private Transform GetSpawnNode(bool _isLostOneSpawner)
	{
		Transform transform;
		if (_isLostOneSpawner)
		{
			SpecialSpawnerNode specialSpawnerNode = this.m_LostOnesNodes[0];
			this.m_LostOnesNodes.Add(specialSpawnerNode);
			this.m_LostOnesNodes.RemoveAt(0);
			transform = specialSpawnerNode.transform;
		}
		else
		{
			SpawnerNode spawnerNode = this.m_OpenSpawnNodes[0];
			if (this.m_OpenSpawnNodes.Count == 1)
			{
				this.m_OpenSpawnNodes.AddRange(this.m_UsedSpawnNodes);
				this.m_UsedSpawnNodes.Clear();
				this.m_UsedSpawnNodes.Add(spawnerNode);
			}
			this.m_UsedSpawnNodes.Add(spawnerNode);
			this.m_OpenSpawnNodes.Remove(spawnerNode);
			transform = spawnerNode.transform;
		}
		return transform;
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x00047BCC File Offset: 0x00045DCC
	private void HandleEnemyOnHide(object sender, EventArgs e)
	{
		BaseAiController baseAiController = sender as BaseAiController;
		baseAiController.OnHide -= this.HandleEnemyOnHide;
		this.m_CurrentActiveEnemies.Remove(baseAiController);
		GameManager.Instance.AiGlobalNetwork.RemoveAllyTarget(base.transform);
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x00047C14 File Offset: 0x00045E14
	public void EnemyOnDeath(object sender, EventArgs e)
	{
		BaseAiController baseAiController = sender as BaseAiController;
		baseAiController.OnDeath -= this.EnemyOnDeath;
		if (baseAiController.Attacker != GameManager.Instance.Player.gameObject)
		{
			if (!this.m_HasAchievement)
			{
				this.m_AllyKillCount++;
				if (this.m_AllyKillCount >= this.m_AllyKillMax)
				{
					GameManager.Instance.AchievementManager.SetAchievement(AchievementName.GOLDBRICKING);
					base.DebugLog("ACHIEVEMENT UNLOCKED: GOLDBRICKING");
					this.m_HasAchievement = true;
				}
			}
		}
		else
		{
			this.m_PlayerKillCount++;
			if (this.m_PlayerKillCount >= this.m_PlayerKillMax)
			{
				this.m_IsBattleComplete = true;
			}
		}
		this.m_CurrentActiveEnemies.Remove(baseAiController);
		GameManager.Instance.AiGlobalNetwork.RemoveAllyTarget(base.transform);
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x00047CE4 File Offset: 0x00045EE4
	protected override void OnDisposed()
	{
		if (GameManager.Instance.CurrentChapter.DeathController != null)
		{
			GameManager.Instance.CurrentChapter.DeathController.OnSpawned -= this.HandlePlayerOnSpawned;
		}
		if (GameManager.Instance.CurrentChapter.DeathController != null)
		{
			GameManager.Instance.CurrentChapter.DeathController.OnDeath -= this.HandlePlayerOnDeath;
		}
		if (this.m_MusicObject)
		{
			this.m_MusicObject.Clear();
			this.m_MusicObject = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000A0B RID: 2571
	[SerializeField]
	private AllyAiController m_Allison;

	// Token: 0x04000A0C RID: 2572
	[SerializeField]
	private BaseAiController m_Searcher;

	// Token: 0x04000A0D RID: 2573
	[SerializeField]
	private BaseAiController m_LostOne;

	// Token: 0x04000A0E RID: 2574
	[SerializeField]
	private BaseAiController m_LostOneWeapon;

	// Token: 0x04000A0F RID: 2575
	[SerializeField]
	private BaseAiController m_Miner;

	// Token: 0x04000A10 RID: 2576
	[SerializeField]
	private Transform m_PoolParent;

	// Token: 0x04000A11 RID: 2577
	private SpawnerNode[] m_SpawnNodes;

	// Token: 0x04000A12 RID: 2578
	private List<CH5LostHarbourBattleController.Wave> m_AttackWaves = new List<CH5LostHarbourBattleController.Wave>();

	// Token: 0x04000A13 RID: 2579
	private List<CH5LostHarbourBattleController.Wave> m_AttackWavesTemplate = new List<CH5LostHarbourBattleController.Wave>();

	// Token: 0x04000A14 RID: 2580
	private List<SpawnerNode> m_OpenSpawnNodes = new List<SpawnerNode>();

	// Token: 0x04000A15 RID: 2581
	private List<SpawnerNode> m_UsedSpawnNodes = new List<SpawnerNode>();

	// Token: 0x04000A16 RID: 2582
	private List<SpecialSpawnerNode> m_LostOnesNodes = new List<SpecialSpawnerNode>();

	// Token: 0x04000A17 RID: 2583
	private List<BaseAiController> m_AiStackToSpawn = new List<BaseAiController>();

	// Token: 0x04000A18 RID: 2584
	private List<BaseAiController> m_CurrentActiveEnemies = new List<BaseAiController>();

	// Token: 0x04000A19 RID: 2585
	private List<Transform> m_SpawnPuddles = new List<Transform>();

	// Token: 0x04000A1A RID: 2586
	private AudioClip m_StandTogetherClip;

	// Token: 0x04000A1B RID: 2587
	private AudioClip m_StandTogetherFinisherClip;

	// Token: 0x04000A1C RID: 2588
	private AudioObject m_MusicObject;

	// Token: 0x04000A1D RID: 2589
	private AudioClip[] m_AllisonBattleClips;

	// Token: 0x04000A1E RID: 2590
	private float m_SpawnEnemyDelayTimer;

	// Token: 0x04000A1F RID: 2591
	private int m_AllyKillCount;

	// Token: 0x04000A20 RID: 2592
	private int m_AllyKillMax = 15;

	// Token: 0x04000A21 RID: 2593
	private bool m_HasAchievement;

	// Token: 0x04000A22 RID: 2594
	private int m_PlayerKillCount;

	// Token: 0x04000A23 RID: 2595
	private int m_PlayerKillMax = 25;

	// Token: 0x04000A24 RID: 2596
	private bool m_IsDead;

	// Token: 0x04000A25 RID: 2597
	private bool m_IsBattleComplete;

	// Token: 0x04000A26 RID: 2598
	private float m_Timer;

	// Token: 0x04000A27 RID: 2599
	private float m_TimerMax = 150f;

	// Token: 0x04000A28 RID: 2600
	private bool m_HasDied;

	// Token: 0x02000554 RID: 1364
	public class Wave
	{
		// Token: 0x06002A6B RID: 10859 RVA: 0x0010441E File Offset: 0x0010261E
		public Wave(float _Delay, BaseAiController[] _AiStack)
		{
			this.m_WaveStartDelay = _Delay;
			this.m_AiStack = _AiStack;
		}

		// Token: 0x0400218C RID: 8588
		public float m_WaveStartDelay;

		// Token: 0x0400218D RID: 8589
		public BaseAiController[] m_AiStack;
	}
}
