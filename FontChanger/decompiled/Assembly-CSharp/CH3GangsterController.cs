using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class CH3GangsterController : BaseController
{
	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060005AF RID: 1455 RVA: 0x00024F66 File Offset: 0x00023166
	// (set) Token: 0x060005B0 RID: 1456 RVA: 0x00024F6E File Offset: 0x0002316E
	public bool IsActive { get; private set; }

	// Token: 0x060005B1 RID: 1457 RVA: 0x00024F77 File Offset: 0x00023177
	public void SetActive(bool active)
	{
		this.IsActive = active;
		if (this.IsActive)
		{
			this.KillAllGangsters();
			this.ReSpawn();
			return;
		}
		this.KillAllGangsters();
	}

	// Token: 0x060005B2 RID: 1458 RVA: 0x00024F9C File Offset: 0x0002319C
	public void ReSpawn()
	{
		this.SpawnButcherGangAi(ref this.m_Piper, "GamePlay/Characters/Ai_Piper", this.m_PiperSpawner, this.m_PiperWaypointList);
		this.SpawnButcherGangAi(ref this.m_Striker, "GamePlay/Characters/Ai_Striker", this.m_StrikerSpawner, this.m_StrikerWaypointList);
		this.SpawnButcherGangAi(ref this.m_Fisher, "GamePlay/Characters/Ai_Fisher", this.m_FisherSpawner, this.m_FisherWaypointList);
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x00025000 File Offset: 0x00023200
	private void SpawnButcherGangAi(ref ButcherGangAi butcherGangAi, string prefab, SpecialSpawnerNode spawnPoint, WaypointList waypointList)
	{
		if (!this.m_Gangsters.Contains(butcherGangAi))
		{
			butcherGangAi = GameManager.Instance.AssetManager.CreateAsset<ButcherGangAi>(prefab);
			butcherGangAi.transform.position = spawnPoint.transform.position;
			butcherGangAi.UpdateWaypointList(waypointList.Waypoints, false);
			butcherGangAi.OnDeath += this.HandleGangsterOnDeath;
			this.m_Gangsters.Add(butcherGangAi);
		}
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x00025074 File Offset: 0x00023274
	private void HandleGangsterOnDeath(object sender, EventArgs e)
	{
		ButcherGangAi butcherGangAi = (ButcherGangAi)sender;
		butcherGangAi.OnDeath -= this.HandleGangsterOnDeath;
		if (this.m_Gangsters.Contains(butcherGangAi))
		{
			this.m_Gangsters.Remove(butcherGangAi);
			if (!butcherGangAi.Equals(this.m_Piper))
			{
				this.SpawnButcherGangAi(ref this.m_Piper, "GamePlay/Characters/Ai_Piper", this.m_PiperSpawner, this.m_PiperWaypointList);
			}
			if (!butcherGangAi.Equals(this.m_Striker))
			{
				this.SpawnButcherGangAi(ref this.m_Striker, "GamePlay/Characters/Ai_Striker", this.m_StrikerSpawner, this.m_StrikerWaypointList);
			}
			if (!butcherGangAi.Equals(this.m_Fisher))
			{
				this.SpawnButcherGangAi(ref this.m_Fisher, "GamePlay/Characters/Ai_Fisher", this.m_FisherSpawner, this.m_FisherWaypointList);
			}
		}
	}

	// Token: 0x060005B5 RID: 1461 RVA: 0x0002513C File Offset: 0x0002333C
	private void KillAllGangsters()
	{
		if (this.m_Piper != null)
		{
			this.m_Piper.Dispose();
		}
		if (this.m_Striker != null)
		{
			this.m_Striker.Dispose();
		}
		if (this.m_Fisher != null)
		{
			this.m_Fisher.Dispose();
		}
	}

	// Token: 0x060005B6 RID: 1462 RVA: 0x00025194 File Offset: 0x00023394
	protected override void OnDisposed()
	{
		if (this.m_Gangsters != null)
		{
			this.m_Gangsters.Clear();
			this.m_Gangsters = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000548 RID: 1352
	[Header("Piper")]
	[SerializeField]
	private SpecialSpawnerNode m_PiperSpawner;

	// Token: 0x04000549 RID: 1353
	[SerializeField]
	private WaypointList m_PiperWaypointList;

	// Token: 0x0400054A RID: 1354
	[Header("Striker")]
	[SerializeField]
	private SpecialSpawnerNode m_StrikerSpawner;

	// Token: 0x0400054B RID: 1355
	[SerializeField]
	private WaypointList m_StrikerWaypointList;

	// Token: 0x0400054C RID: 1356
	[Header("Fisher")]
	[SerializeField]
	private SpecialSpawnerNode m_FisherSpawner;

	// Token: 0x0400054D RID: 1357
	[SerializeField]
	private WaypointList m_FisherWaypointList;

	// Token: 0x0400054E RID: 1358
	private ButcherGangAi m_Piper;

	// Token: 0x0400054F RID: 1359
	private ButcherGangAi m_Striker;

	// Token: 0x04000550 RID: 1360
	private ButcherGangAi m_Fisher;

	// Token: 0x04000551 RID: 1361
	private List<ButcherGangAi> m_Gangsters = new List<ButcherGangAi>();
}
