using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200013E RID: 318
public class WaypointList : TMGMonoBehaviour
{
	// Token: 0x06000F8D RID: 3981 RVA: 0x0005B1B4 File Offset: 0x000593B4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_Waypoints.Count <= 0)
		{
			foreach (object obj in base.transform)
			{
				WaypointNode component = ((Transform)obj).GetComponent<WaypointNode>();
				if (component != null)
				{
					this.m_Waypoints.Add(component);
				}
			}
		}
	}

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000F8E RID: 3982 RVA: 0x0005B234 File Offset: 0x00059434
	public List<WaypointNode> Waypoints
	{
		get
		{
			return this.m_Waypoints;
		}
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x0005B23C File Offset: 0x0005943C
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000D37 RID: 3383
	[SerializeField]
	private List<WaypointNode> m_Waypoints;
}
