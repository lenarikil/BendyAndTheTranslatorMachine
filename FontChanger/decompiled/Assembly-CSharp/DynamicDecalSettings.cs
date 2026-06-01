using System;
using UnityEngine;

// Token: 0x02000008 RID: 8
public class DynamicDecalSettings : ScriptableObject
{
	// Token: 0x0600004A RID: 74 RVA: 0x000044EC File Offset: 0x000026EC
	public DynamicDecalSettings()
	{
		this.pools = new PoolInstance[]
		{
			new PoolInstance("Default", null)
		};
		this.layerNames = new string[] { "Layer 1", "Layer 2", "Layer 3", "Layer 4" };
		this.highPrecision = false;
		this.forceForward = false;
	}

	// Token: 0x04000047 RID: 71
	public PoolInstance[] pools;

	// Token: 0x04000048 RID: 72
	public string[] layerNames;

	// Token: 0x04000049 RID: 73
	public bool highPrecision;

	// Token: 0x0400004A RID: 74
	public bool forceForward;
}
