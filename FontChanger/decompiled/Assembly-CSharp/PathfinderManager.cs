using System;
using System.Collections.Generic;
using System.Linq;
using TMG.Core;
using UnityEngine;

// Token: 0x02000135 RID: 309
[Serializable]
public class PathfinderManager : TMGAbstractDisposable
{
	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00059B93 File Offset: 0x00057D93
	// (set) Token: 0x06000F2C RID: 3884 RVA: 0x00059B9B File Offset: 0x00057D9B
	public List<PathfinderNode> GlobalPathNodeList { get; private set; }

	// Token: 0x06000F2D RID: 3885 RVA: 0x00059BA4 File Offset: 0x00057DA4
	public PathfinderManager(float nodeNearbyDistance = 12f)
	{
		this.NodeNearbyDistance = 10f;
	}

	// Token: 0x06000F2E RID: 3886 RVA: 0x00059BC4 File Offset: 0x00057DC4
	public void BuildPaths()
	{
		this.ResetNodeList();
		this.GlobalPathNodeList = Object.FindObjectsOfType<PathfinderNode>().ToList<PathfinderNode>();
		bool flag = false;
		for (int i = 0; i < this.GlobalPathNodeList.Count; i++)
		{
			if (!flag)
			{
				this.GlobalPathNodeList[i].Init(i);
				if (i >= this.GlobalPathNodeList.Count - 1)
				{
					i = -1;
					flag = true;
				}
			}
			else
			{
				this.GlobalPathNodeList[i].RegisterNearbyNodes(this.GlobalPathNodeList);
			}
		}
	}

	// Token: 0x06000F2F RID: 3887 RVA: 0x00059C41 File Offset: 0x00057E41
	private void ResetNodeList()
	{
		if (this.GlobalPathNodeList != null)
		{
			this.GlobalPathNodeList.Clear();
			return;
		}
		this.GlobalPathNodeList = new List<PathfinderNode>();
	}

	// Token: 0x06000F30 RID: 3888 RVA: 0x00059C62 File Offset: 0x00057E62
	protected override void OnDisposed()
	{
		if (this.GlobalPathNodeList != null)
		{
			this.GlobalPathNodeList.Clear();
			this.GlobalPathNodeList = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000CF6 RID: 3318
	public float NodeNearbyDistance = 10f;
}
