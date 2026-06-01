using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200012D RID: 301
public class BendySpawnerList : TMGMonoBehaviour
{
	// Token: 0x1700010D RID: 269
	// (get) Token: 0x06000E53 RID: 3667 RVA: 0x000551D8 File Offset: 0x000533D8
	public List<BendySpawner> BendySpawners
	{
		get
		{
			return this.m_BendySpawners;
		}
	}

	// Token: 0x1700010E RID: 270
	// (get) Token: 0x06000E54 RID: 3668 RVA: 0x000551E0 File Offset: 0x000533E0
	// (set) Token: 0x06000E55 RID: 3669 RVA: 0x000551E8 File Offset: 0x000533E8
	public bool InUse { get; private set; }

	// Token: 0x06000E56 RID: 3670 RVA: 0x000551F4 File Offset: 0x000533F4
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_BendySpawners.Count; i++)
		{
			this.m_BendySpawners[i].Initialize(this);
		}
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0005522F File Offset: 0x0005342F
	public void Use()
	{
		this.InUse = true;
	}

	// Token: 0x06000E58 RID: 3672 RVA: 0x00055238 File Offset: 0x00053438
	public void Reset()
	{
		this.InUse = false;
		for (int i = 0; i < this.m_BendySpawners.Count; i++)
		{
			this.m_BendySpawners[i].Disable();
		}
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x00055273 File Offset: 0x00053473
	protected override void OnDisposed()
	{
		if (this.m_BendySpawners != null)
		{
			this.m_BendySpawners.Clear();
			this.m_BendySpawners = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04000C4E RID: 3150
	[SerializeField]
	private List<BendySpawner> m_BendySpawners;
}
