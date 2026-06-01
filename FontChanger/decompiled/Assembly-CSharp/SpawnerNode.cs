using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200013A RID: 314
public class SpawnerNode : TMGMonoBehaviour
{
	// Token: 0x06000F6F RID: 3951 RVA: 0x0005AB20 File Offset: 0x00058D20
	public void IsSearcherNode(bool isSearcherNode)
	{
		this.m_IsSearcherSpawner = isSearcherNode;
	}

	// Token: 0x06000F70 RID: 3952 RVA: 0x0005AB29 File Offset: 0x00058D29
	public void IsPlayerNode(bool isPlayerNode)
	{
		this.m_IsPlayerSpawner = true;
	}

	// Token: 0x06000F71 RID: 3953 RVA: 0x0005AB32 File Offset: 0x00058D32
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000D1C RID: 3356
	[SerializeField]
	private bool m_IsSearcherSpawner;

	// Token: 0x04000D1D RID: 3357
	[SerializeField]
	private bool m_IsPlayerSpawner;
}
