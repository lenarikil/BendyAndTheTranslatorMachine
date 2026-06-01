using System;
using System.Collections;
using System.Collections.Generic;
using Ai;
using UnityEngine;

// Token: 0x0200008D RID: 141
public class CH3SearcherController : BaseController
{
	// Token: 0x170000BD RID: 189
	// (get) Token: 0x0600065C RID: 1628 RVA: 0x0002940C File Offset: 0x0002760C
	// (set) Token: 0x0600065D RID: 1629 RVA: 0x00029414 File Offset: 0x00027614
	public bool IsActive { get; private set; }

	// Token: 0x0600065E RID: 1630 RVA: 0x00029420 File Offset: 0x00027620
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		foreach (object obj in this.m_SearcherSpawnersParent)
		{
			Transform transform = (Transform)obj;
			CH3SearcherController.SpawnPoints spawnPoints = new CH3SearcherController.SpawnPoints();
			Vector3 position = transform.position;
			spawnPoints.Position = position;
			this.m_SearcherSpawnPoints.Add(spawnPoints);
			GameManager.Instance.AssetManager.CreateAsset<Transform>("GamePlay/Particles/Searcher_SpawnPool").position = spawnPoints.Position;
		}
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x000294B8 File Offset: 0x000276B8
	public void SetActive(bool active)
	{
		this.IsActive = active;
		if (this.IsActive)
		{
			base.StopAllCoroutines();
			this.KillAllSearchers();
			this.ClearAllSpawnPoints();
			this.m_SearcherSpawnPoints.Shuffle<CH3SearcherController.SpawnPoints>();
			int num = this.m_SearcherSpawnPoints.Count / 2;
			int num2 = ((num > 12) ? num : 12);
			this.CallSearcher(num2, null);
			return;
		}
		base.StopAllCoroutines();
		this.KillAllSearchers();
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x0002951F File Offset: 0x0002771F
	private void CallSearcher(int count = 1, CH3SearcherController.SpawnPoints ignorePoint = null)
	{
		base.StartCoroutine(this.SpawnSearchers(count, ignorePoint));
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x00029530 File Offset: 0x00027730
	private IEnumerator SpawnSearchers(int count = 1, CH3SearcherController.SpawnPoints ignorePoint = null)
	{
		int num;
		for (int i = 0; i < count; i = num + 1)
		{
			yield return new WaitForSeconds(1f);
			yield return new WaitForEndOfFrame();
			SearcherAi searcherAi = GameManager.Instance.AssetManager.CreateAsset<SearcherAi>("GamePlay/Characters/Ai_Searcher");
			this.m_SearcherSpawnPoints.Shuffle<CH3SearcherController.SpawnPoints>();
			foreach (CH3SearcherController.SpawnPoints spawnPoints in this.m_SearcherSpawnPoints)
			{
				if (!spawnPoints.isInUse && !spawnPoints.Equals(ignorePoint))
				{
					spawnPoints.isInUse = true;
					spawnPoints.Ai = searcherAi;
					searcherAi.transform.position = spawnPoints.Position;
					searcherAi.OnRespawn += this.HandleSearcherOnRespawn;
					break;
				}
			}
			this.m_Searchers.Add(searcherAi);
			num = i;
		}
		yield break;
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x00029550 File Offset: 0x00027750
	private void HandleSearcherOnRespawn(object sender, EventArgs e)
	{
		SearcherAi searcherAi = (SearcherAi)sender;
		searcherAi.OnRespawn -= this.HandleSearcherOnRespawn;
		if (this.m_Searchers.Contains(searcherAi))
		{
			this.m_Searchers.Remove(searcherAi);
		}
		this.m_SearcherSpawnPoints.Shuffle<CH3SearcherController.SpawnPoints>();
		foreach (CH3SearcherController.SpawnPoints spawnPoints in this.m_SearcherSpawnPoints)
		{
			if (spawnPoints.Ai != null && spawnPoints.Ai.Equals(searcherAi))
			{
				spawnPoints.Ai = null;
				spawnPoints.isInUse = false;
				this.CallSearcher(1, spawnPoints);
				break;
			}
		}
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x00029610 File Offset: 0x00027810
	private void KillAllSearchers()
	{
		for (int i = 0; i < this.m_Searchers.Count; i++)
		{
			this.m_Searchers[i].Dispose();
		}
		this.m_Searchers.Clear();
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x00029650 File Offset: 0x00027850
	private void ClearAllSpawnPoints()
	{
		for (int i = 0; i < this.m_SearcherSpawnPoints.Count; i++)
		{
			CH3SearcherController.SpawnPoints spawnPoints = this.m_SearcherSpawnPoints[i];
			spawnPoints.isInUse = false;
			spawnPoints.Ai = null;
		}
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x0002968C File Offset: 0x0002788C
	protected override void OnDisposed()
	{
		if (this.m_Searchers != null)
		{
			this.m_Searchers.Clear();
			this.m_Searchers = null;
		}
		if (this.m_SearcherSpawnPoints != null)
		{
			this.m_SearcherSpawnPoints.Clear();
			this.m_SearcherSpawnPoints = null;
		}
		base.OnDisposed();
	}

	// Token: 0x040005DD RID: 1501
	private const int MIN_SEARCHERS = 12;

	// Token: 0x040005DE RID: 1502
	[SerializeField]
	private Transform m_SearcherSpawnersParent;

	// Token: 0x040005DF RID: 1503
	private List<CH3SearcherController.SpawnPoints> m_SearcherSpawnPoints = new List<CH3SearcherController.SpawnPoints>();

	// Token: 0x040005E0 RID: 1504
	private List<SearcherAi> m_Searchers = new List<SearcherAi>();

	// Token: 0x0200052C RID: 1324
	private class SpawnPoints
	{
		// Token: 0x04002113 RID: 8467
		public Vector3 Position;

		// Token: 0x04002114 RID: 8468
		public SearcherAi Ai;

		// Token: 0x04002115 RID: 8469
		public bool isInUse;
	}
}
