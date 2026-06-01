using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000161 RID: 353
[Serializable]
public class RespawnController
{
	// Token: 0x14000082 RID: 130
	// (add) Token: 0x060010F1 RID: 4337 RVA: 0x000608C4 File Offset: 0x0005EAC4
	// (remove) Token: 0x060010F2 RID: 4338 RVA: 0x000608FC File Offset: 0x0005EAFC
	public event EventHandler OnSpawned;

	// Token: 0x060010F3 RID: 4339 RVA: 0x00060934 File Offset: 0x0005EB34
	public void Activate()
	{
		foreach (object obj in this.m_SpawnerParent)
		{
			PlayerSpawnNode component = ((Transform)obj).GetComponent<PlayerSpawnNode>();
			if (component != null && !this.m_IgnoreSpawners.Contains(component))
			{
				this.m_SpawnPoints.Add(component);
			}
		}
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x000609B0 File Offset: 0x0005EBB0
	public void Respawn()
	{
		PlayerSpawnNode closestSpawnPoint = this.GetClosestSpawnPoint();
		GameManager.Instance.Player.GoToAndLookAt(closestSpawnPoint.transform);
		this.OnSpawned.Send(this);
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x000609E8 File Offset: 0x0005EBE8
	private PlayerSpawnNode GetClosestSpawnPoint()
	{
		PlayerSpawnNode playerSpawnNode = null;
		float num = float.PositiveInfinity;
		Vector3 position = GameManager.Instance.Player.transform.position;
		foreach (PlayerSpawnNode playerSpawnNode2 in this.m_SpawnPoints)
		{
			Vector3 position2 = playerSpawnNode2.transform.position;
			float num2 = Vector3.Distance(position, position2) + Mathf.Abs(position.y - position2.y);
			if (num2 < num)
			{
				num = num2;
				playerSpawnNode = playerSpawnNode2;
			}
		}
		return playerSpawnNode;
	}

	// Token: 0x060010F6 RID: 4342 RVA: 0x00060A8C File Offset: 0x0005EC8C
	public void AddSpawner(PlayerSpawnNode spawner)
	{
		if (!this.m_SpawnPoints.Contains(spawner))
		{
			this.m_SpawnPoints.Add(spawner);
		}
	}

	// Token: 0x060010F7 RID: 4343 RVA: 0x00060AA8 File Offset: 0x0005ECA8
	public void RemoveSpawner(PlayerSpawnNode spawner)
	{
		if (this.m_SpawnPoints.Contains(spawner))
		{
			this.m_SpawnPoints.Remove(spawner);
		}
	}

	// Token: 0x04000E1C RID: 3612
	[SerializeField]
	private Transform m_SpawnerParent;

	// Token: 0x04000E1D RID: 3613
	[SerializeField]
	private List<PlayerSpawnNode> m_IgnoreSpawners;

	// Token: 0x04000E1E RID: 3614
	private List<PlayerSpawnNode> m_SpawnPoints = new List<PlayerSpawnNode>();
}
