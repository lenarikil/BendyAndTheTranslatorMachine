using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000136 RID: 310
[Serializable]
public class PathfinderNode : TMGMonoBehaviour
{
	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000F31 RID: 3889 RVA: 0x00059C84 File Offset: 0x00057E84
	// (set) Token: 0x06000F32 RID: 3890 RVA: 0x00059C8C File Offset: 0x00057E8C
	public int ID { get; private set; }

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000F33 RID: 3891 RVA: 0x00059C95 File Offset: 0x00057E95
	// (set) Token: 0x06000F34 RID: 3892 RVA: 0x00059C9D File Offset: 0x00057E9D
	public Vector3 Position { get; private set; }

	// Token: 0x1700011E RID: 286
	// (get) Token: 0x06000F35 RID: 3893 RVA: 0x00059CA6 File Offset: 0x00057EA6
	// (set) Token: 0x06000F36 RID: 3894 RVA: 0x00059CAE File Offset: 0x00057EAE
	[SerializeField]
	public List<PathfinderNode> ConnectedNodes { get; private set; }

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00059CB7 File Offset: 0x00057EB7
	// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00059CBF File Offset: 0x00057EBF
	[SerializeField]
	public List<PathfinderNode> RejectNodes { get; private set; }

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00059CC8 File Offset: 0x00057EC8
	// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00059CD0 File Offset: 0x00057ED0
	public List<int> ConnectedNodeIDs { get; private set; }

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00059CD9 File Offset: 0x00057ED9
	private LayerMask m_LayerMask
	{
		get
		{
			return (1 << LayerMask.NameToLayer("Default")) | (1 << LayerMask.NameToLayer("InvisibleCollider"));
		}
	}

	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000F3C RID: 3900 RVA: 0x00059CFF File Offset: 0x00057EFF
	private Vector3 m_Offset
	{
		get
		{
			return Vector3.up * 2f;
		}
	}

	// Token: 0x06000F3D RID: 3901 RVA: 0x00059D10 File Offset: 0x00057F10
	public void Init(int id)
	{
		this.ID = id;
		this.Position = base.transform.position;
		GameObject gameObject = GameObject.Find("Pathnodes");
		if (this.Unparent && base.transform.parent.name != "Pathnodes" && gameObject)
		{
			base.transform.parent = gameObject.transform;
		}
		this.ConnectedNodes = new List<PathfinderNode>();
		this.RejectNodes = new List<PathfinderNode>();
		this.ConnectedNodeIDs = new List<int>();
	}

	// Token: 0x06000F3E RID: 3902 RVA: 0x00059DA0 File Offset: 0x00057FA0
	public void RegisterNearbyNodes(List<PathfinderNode> NodeList)
	{
		this.ResetConnectedNodes();
		for (int i = 0; i < NodeList.Count; i++)
		{
			PathfinderNode pathfinderNode = NodeList[i];
			if (this.ID != pathfinderNode.ID)
			{
				if (pathfinderNode.ConnectedNodes.Contains(this))
				{
					this.ConnectedNodes.Add(pathfinderNode);
					this.ConnectedNodeIDs.Add(pathfinderNode.ID);
				}
				else if (this.m_ManualNodes.Contains(pathfinderNode))
				{
					this.ConnectedNodes.Add(pathfinderNode);
					this.ConnectedNodeIDs.Add(pathfinderNode.ID);
					pathfinderNode.ConnectedNodes.Add(this);
					pathfinderNode.ConnectedNodeIDs.Add(this.ID);
				}
				else if (!this.RejectNodes.Contains(pathfinderNode) && Vector3.Distance(this.Position, pathfinderNode.Position) < GameManager.Instance.AiGlobalNetwork.NodeNearbyDistance)
				{
					if (!Physics.Linecast(this.Position + this.m_Offset, pathfinderNode.Position + this.m_Offset, this.m_LayerMask, QueryTriggerInteraction.Ignore) && !Physics.Linecast(pathfinderNode.Position + this.m_Offset, this.Position + this.m_Offset, this.m_LayerMask, QueryTriggerInteraction.Ignore))
					{
						this.ConnectedNodes.Add(pathfinderNode);
						this.ConnectedNodeIDs.Add(pathfinderNode.ID);
					}
					else
					{
						pathfinderNode.RemoveNearbyNode(this);
					}
				}
			}
		}
	}

	// Token: 0x06000F3F RID: 3903 RVA: 0x00059F26 File Offset: 0x00058126
	public void RemoveNearbyNode(PathfinderNode node)
	{
		if (!this.RejectNodes.Contains(node))
		{
			this.RejectNodes.Add(node);
		}
	}

	// Token: 0x06000F40 RID: 3904 RVA: 0x00059F42 File Offset: 0x00058142
	private void ResetConnectedNodes()
	{
		if (this.ConnectedNodes != null)
		{
			this.ConnectedNodes.Clear();
			this.ConnectedNodeIDs.Clear();
			return;
		}
		this.ConnectedNodes = new List<PathfinderNode>();
		this.ConnectedNodeIDs = new List<int>();
	}

	// Token: 0x06000F41 RID: 3905 RVA: 0x00059F7C File Offset: 0x0005817C
	protected override void OnDisposed()
	{
		if (GameManager.Instance.AiGlobalNetwork != null)
		{
			GameManager.Instance.AiGlobalNetwork.RemoveNode(this);
		}
		if (this.ConnectedNodes != null)
		{
			this.ConnectedNodes.Clear();
			this.ConnectedNodeIDs.Clear();
			this.ConnectedNodes = null;
		}
		if (this.m_ManualNodes != null)
		{
			this.m_ManualNodes.Clear();
			this.m_ManualNodes = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000CF8 RID: 3320
	[Header("Manual Node Connection List")]
	[SerializeField]
	private List<PathfinderNode> m_ManualNodes = new List<PathfinderNode>();

	// Token: 0x04000CF9 RID: 3321
	[SerializeField]
	private bool Unparent;

	// Token: 0x04000CFF RID: 3327
	public int NodeScore;
}
