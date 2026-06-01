using System;
using System.Collections;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using UnityEngine;

// Token: 0x02000079 RID: 121
public class CH3BendyController : BaseController
{
	// Token: 0x170000B0 RID: 176
	// (get) Token: 0x0600052A RID: 1322 RVA: 0x00020E02 File Offset: 0x0001F002
	private BorisAi m_Boris
	{
		get
		{
			return GameManager.Instance.CharacterManager.Boris;
		}
	}

	// Token: 0x170000B1 RID: 177
	// (get) Token: 0x0600052B RID: 1323 RVA: 0x00020E13 File Offset: 0x0001F013
	// (set) Token: 0x0600052C RID: 1324 RVA: 0x00020E1B File Offset: 0x0001F01B
	public BendyAi Bendy { get; private set; }

	// Token: 0x170000B2 RID: 178
	// (get) Token: 0x0600052D RID: 1325 RVA: 0x00020E24 File Offset: 0x0001F024
	// (set) Token: 0x0600052E RID: 1326 RVA: 0x00020E2C File Offset: 0x0001F02C
	public bool IsActive { get; private set; }

	// Token: 0x0600052F RID: 1327 RVA: 0x00020E35 File Offset: 0x0001F035
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_BendyMusicClip = GameManager.Instance.GetAudioClip("Audio/MUS/MUS_Little_Devil_Darling_Remastered");
		GameManager.Instance.CurrentChapter.DeathController.OnDeath += this.HandlePlayerOnDeath;
	}

	// Token: 0x06000530 RID: 1328 RVA: 0x00020E72 File Offset: 0x0001F072
	private void HandlePlayerOnDeath(object sender, EventArgs e)
	{
		this.KillBendy();
	}

	// Token: 0x06000531 RID: 1329 RVA: 0x00020E7C File Offset: 0x0001F07C
	private void Update()
	{
		if (GameManager.Instance.isPaused)
		{
			return;
		}
		if (this.m_PlayChaseMusic && GameManager.Instance.Player.CurrentStatus == CombatStatus.Hiding)
		{
			this.m_PlayChaseMusic = false;
		}
		if (!this.m_PlayChaseMusic && this.m_IsPlayingMusic && this.m_BendyMusic != null)
		{
			this.m_IsPlayingMusic = false;
			this.m_BendyMusic.AudioSource.DOKill(false);
			this.m_BendyMusic.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				if (!this.m_PlayChaseMusic)
				{
					this.m_BendyMusic.Clear();
					this.m_BendyMusic = null;
				}
			});
		}
		if (!this.IsActive || !this.m_CanSpawn)
		{
			return;
		}
		if (!this.Bendy)
		{
			this.m_Timer += Time.deltaTime;
			if (this.m_Timer > this.m_TimerLimit)
			{
				this.m_Timer = 0f;
				this.m_TimerLimit = Random.Range(this.m_TimerMin, this.m_TimerMax);
				this.m_CanSpawn = false;
				this.SpawnBendy();
				return;
			}
		}
		else
		{
			Vector3 vector = this.Bendy.transform.position - GameManager.Instance.Player.transform.position;
			if (vector.magnitude > 250f || vector.y > 250f)
			{
				this.Bendy.ForceKill();
			}
		}
	}

	// Token: 0x06000532 RID: 1330 RVA: 0x00020FDB File Offset: 0x0001F1DB
	public void SetSpawnTimer(float min, float max)
	{
		this.m_TimerMin = min;
		this.m_TimerMax = max;
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x00020FEB File Offset: 0x0001F1EB
	public void ResetSpawnTimer()
	{
		this.m_TimerMin = 180f;
		this.m_TimerMax = 240f;
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x00021004 File Offset: 0x0001F204
	public void SetActive(bool active)
	{
		this.IsActive = active;
		if (this.IsActive)
		{
			base.StopAllCoroutines();
			this.KillBendy();
			this.ClearAllSpawners();
			this.m_CanSpawn = true;
			base.DebugLog("[BENDY] - Bendy will spawn in " + this.m_TimerLimit.ToString() + " seconds.");
			return;
		}
		base.StopAllCoroutines();
		this.KillBendy();
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x00021068 File Offset: 0x0001F268
	public void ForceSpawn()
	{
		this.m_Timer = 0f;
		this.m_TimerLimit = Random.Range(this.m_TimerMin, this.m_TimerMax);
		this.m_CanSpawn = false;
		base.StopAllCoroutines();
		this.KillBendy();
		this.ClearAllSpawners();
		this.SpawnBendy();
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x000210B8 File Offset: 0x0001F2B8
	private void SpawnBendy()
	{
		if (this.m_BendySpawnerList == null || this.m_BendySpawnerList.Count <= 0)
		{
			return;
		}
		this.m_ActiveList = this.GetClosestSpawner();
		if (this.m_ActiveList == null)
		{
			base.DebugLog("No Spawner Found - Not Spawning Bendy...");
			return;
		}
		BendySpawner bendySpawner = null;
		BendySpawner bendySpawner2 = null;
		int num = Random.Range(0, this.m_ActiveList.BendySpawners.Count);
		for (int i = 0; i < this.m_ActiveList.BendySpawners.Count; i++)
		{
			if (i == num)
			{
				bendySpawner = this.m_ActiveList.BendySpawners[i];
			}
			else
			{
				bendySpawner2 = this.m_ActiveList.BendySpawners[i];
			}
		}
		this.m_Boris.SetCower(true);
		this.Bendy = Object.Instantiate<BendyAi>(this.m_BendyPrefab);
		base.DebugLog("[BENDY] - Spawned at (" + this.m_ActiveList.gameObject.name + ")");
		this.m_ActiveList.Use();
		this.Bendy.transform.position = bendySpawner.Watpoints[0].transform.position;
		this.Bendy.transform.eulerAngles = bendySpawner.Watpoints[0].transform.eulerAngles;
		this.Bendy.OnWaypointComplete += this.HandleBendyOnWaypointComplete;
		this.Bendy.OnSpotted += this.HandleBendyOnSpotted;
		this.Bendy.OnTrackingLost += this.HandleBendyOnTrackingLost;
		this.Bendy.UpdateWaypointList(bendySpawner2.Watpoints, false);
		this.Bendy.SetPassive(true);
		base.StartCoroutine(this.SetBendyNotPassive());
		this.m_BendyDespawner.OnEnter -= this.HandleBendyDespawnerOnEnter;
		this.m_BendyDespawner.OnEnter += this.HandleBendyDespawnerOnEnter;
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x00021299 File Offset: 0x0001F499
	private void HandleBendyOnTrackingLost(object sender, EventArgs e)
	{
		this.StopChaseMusic();
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x000212A1 File Offset: 0x0001F4A1
	private IEnumerator SetBendyNotPassive()
	{
		yield return new WaitForSeconds(5f);
		yield return new WaitForEndOfFrame();
		if (base.IsDisposed)
		{
			yield break;
		}
		if (this.Bendy)
		{
			this.Bendy.SetPassive(false);
		}
		yield break;
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x000212B0 File Offset: 0x0001F4B0
	private void HandleBendyDespawnerOnEnter(object sender, EventArgs e)
	{
		this.m_BendyDespawner.OnEnter -= this.HandleBendyDespawnerOnEnter;
		base.DebugLog("[BENDY] - Bendy has been despawned.");
		this.m_CanSpawn = true;
		this.m_ActiveList.Reset();
		if (this.Bendy)
		{
			this.m_Boris.SetCower(false);
			this.Bendy.ForceKill();
			this.Bendy = null;
		}
		if (this.m_BendyMusic != null)
		{
			this.m_IsPlayingMusic = false;
			this.m_BendyMusic.AudioSource.DOKill(false);
			this.m_BendyMusic.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				if (this.m_BendyMusic)
				{
					this.m_BendyMusic.Clear();
					this.m_BendyMusic = null;
				}
			});
		}
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x00021370 File Offset: 0x0001F570
	private void HandleBendyOnSpotted(object sender, EventArgs e)
	{
		this.m_PlayChaseMusic = true;
		if (this.m_BendyMusic != null)
		{
			this.m_BendyMusic.Clear();
			this.m_BendyMusic = null;
		}
		this.m_IsPlayingMusic = true;
		this.m_BendyMusic = GameManager.Instance.AudioManager.Play(this.m_BendyMusicClip, AudioObjectType.MUSIC, -1, false);
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x000213C9 File Offset: 0x0001F5C9
	public void StopChaseMusic()
	{
		this.m_PlayChaseMusic = false;
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x000213D4 File Offset: 0x0001F5D4
	private void HandleBendyOnWaypointComplete(object sender, EventArgs e)
	{
		this.m_CanSpawn = true;
		if (this.Bendy)
		{
			this.Bendy.OnWaypointComplete -= this.HandleBendyOnWaypointComplete;
			this.Bendy.OnSpotted -= this.HandleBendyOnSpotted;
		}
		if (this.m_BendyMusic != null)
		{
			this.m_IsPlayingMusic = false;
			this.m_BendyMusic.AudioSource.DOKill(false);
			this.m_BendyMusic.AudioSource.DOFade(0f, 2f).OnComplete(delegate
			{
				this.m_BendyMusic.Clear();
				this.m_BendyMusic = null;
			});
		}
		this.m_ActiveList.Reset();
		this.KillBendy();
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x00021488 File Offset: 0x0001F688
	public void GoToCutout()
	{
		if (this.Bendy)
		{
			List<WaypointNode> list = new List<WaypointNode>();
			list.Add(this.GetClosestCutout());
			if (list.Count > 0)
			{
				this.Bendy.OnWaypointComplete -= this.HandleBendyOnWaypointComplete;
				this.Bendy.OnWaypointComplete -= this.HandleBendyCutoutWaypointComplete;
				this.Bendy.OnWaypointComplete += this.HandleBendyCutoutWaypointComplete;
				this.Bendy.UpdateWaypointList(list, true);
				this.m_BendyDespawner.OnEnter -= this.HandleBendyDespawnerOnEnter;
				this.m_BendyDespawner.OnEnter += this.HandleBendyDespawnerOnEnter;
				return;
			}
		}
		else
		{
			this.SpawnBendy();
		}
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0002154C File Offset: 0x0001F74C
	private void HandleBendyCutoutWaypointComplete(object sender, EventArgs e)
	{
		this.Bendy.OnWaypointComplete -= this.HandleBendyCutoutWaypointComplete;
		this.m_ActiveList = this.GetClosestSpawner();
		BendySpawner bendySpawner = null;
		int num = Random.Range(0, this.m_ActiveList.BendySpawners.Count);
		for (int i = 0; i < this.m_ActiveList.BendySpawners.Count; i++)
		{
			if (i == num)
			{
				bendySpawner = this.m_ActiveList.BendySpawners[i];
			}
		}
		this.m_ActiveList.Use();
		this.Bendy.OnWaypointComplete += this.HandleBendyOnWaypointComplete;
		this.Bendy.UpdateWaypointList(bendySpawner.Watpoints, false);
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x000215FC File Offset: 0x0001F7FC
	private BendySpawnerList GetClosestSpawner()
	{
		BendySpawnerList bendySpawnerList = null;
		float num = float.PositiveInfinity;
		Vector3 position = GameManager.Instance.Player.transform.position;
		foreach (BendySpawnerList bendySpawnerList2 in this.m_BendySpawnerList)
		{
			foreach (BendySpawner bendySpawner in bendySpawnerList2.BendySpawners)
			{
				float sqrMagnitude = (bendySpawner.transform.position - position).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					bendySpawnerList = bendySpawner.BendySpawnerList;
				}
			}
		}
		return bendySpawnerList;
	}

	// Token: 0x06000540 RID: 1344 RVA: 0x000216D0 File Offset: 0x0001F8D0
	private WaypointNode GetClosestCutout()
	{
		WaypointNode waypointNode = null;
		float num = float.PositiveInfinity;
		Vector3 position = GameManager.Instance.Player.transform.position;
		foreach (WaypointNode waypointNode2 in this.m_CutoutWaypoints)
		{
			float sqrMagnitude = (waypointNode2.transform.position - position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				waypointNode = waypointNode2;
			}
		}
		return waypointNode;
	}

	// Token: 0x06000541 RID: 1345 RVA: 0x00021764 File Offset: 0x0001F964
	private void KillBendy()
	{
		this.m_Boris.SetCower(false);
		if (this.Bendy)
		{
			this.Bendy.Dispose();
			this.Bendy = null;
		}
		if (this.m_BendyMusic)
		{
			this.m_BendyMusic.AudioSource.DOKill(false);
			this.m_BendyMusic.Clear();
			this.m_BendyMusic = null;
		}
	}

	// Token: 0x06000542 RID: 1346 RVA: 0x000217D0 File Offset: 0x0001F9D0
	private void ClearAllSpawners()
	{
		for (int i = 0; i < this.m_BendySpawnerList.Count; i++)
		{
			this.m_BendySpawnerList[i].Reset();
		}
	}

	// Token: 0x06000543 RID: 1347 RVA: 0x00021804 File Offset: 0x0001FA04
	protected override void OnDisposed()
	{
		this.m_ActiveList = null;
		this.m_BendyMusic = null;
		this.m_BendyMusicClip = null;
		base.OnDisposed();
	}

	// Token: 0x040004BA RID: 1210
	private const float DEFAULT_TIMER_MIN = 180f;

	// Token: 0x040004BB RID: 1211
	private const float DEFAULT_TIMER_MAX = 240f;

	// Token: 0x040004BC RID: 1212
	private const float BENDY_GRACE_PERIOD = 5f;

	// Token: 0x040004BD RID: 1213
	[Header("Bendy")]
	[SerializeField]
	private BendyAi m_BendyPrefab;

	// Token: 0x040004BE RID: 1214
	[Header("Cutout Waypoints")]
	[SerializeField]
	private List<WaypointNode> m_CutoutWaypoints;

	// Token: 0x040004BF RID: 1215
	[Header("Spawners")]
	[SerializeField]
	private List<BendySpawnerList> m_BendySpawnerList;

	// Token: 0x040004C0 RID: 1216
	[Header("Events")]
	[SerializeField]
	private EventTrigger m_BendyDespawner;

	// Token: 0x040004C2 RID: 1218
	private BendySpawnerList m_ActiveList;

	// Token: 0x040004C3 RID: 1219
	private AudioObject m_BendyMusic;

	// Token: 0x040004C4 RID: 1220
	private AudioClip m_BendyMusicClip;

	// Token: 0x040004C5 RID: 1221
	private bool m_PlayChaseMusic;

	// Token: 0x040004C6 RID: 1222
	private bool m_CanSpawn;

	// Token: 0x040004C7 RID: 1223
	private float m_TimerMin = 120f;

	// Token: 0x040004C8 RID: 1224
	private float m_TimerMax = 240f;

	// Token: 0x040004C9 RID: 1225
	private float m_Timer;

	// Token: 0x040004CA RID: 1226
	private float m_TimerLimit = 300f;

	// Token: 0x040004CC RID: 1228
	private bool m_IsPlayingMusic;
}
