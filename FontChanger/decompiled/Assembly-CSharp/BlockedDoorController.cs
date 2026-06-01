using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x0200014D RID: 333
public class BlockedDoorController : TMGMonoBehaviour
{
	// Token: 0x14000075 RID: 117
	// (add) Token: 0x06001042 RID: 4162 RVA: 0x0005D79C File Offset: 0x0005B99C
	// (remove) Token: 0x06001043 RID: 4163 RVA: 0x0005D7D4 File Offset: 0x0005B9D4
	public event EventHandler OnUnlocked;

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x06001044 RID: 4164 RVA: 0x0005D809 File Offset: 0x0005BA09
	public BaseDoorController Door
	{
		get
		{
			return this.m_Door;
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x0005D814 File Offset: 0x0005BA14
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_Planks.Count; i++)
		{
			this.m_Planks[i].OnBroken += this.HandlePlankOnBroken;
		}
	}

	// Token: 0x06001046 RID: 4166 RVA: 0x0005D85C File Offset: 0x0005BA5C
	public void ForceOpen()
	{
		for (int i = 0; i < this.m_Planks.Count; i++)
		{
			this.m_Planks[i].Dispose();
			this.m_Door.Unlock();
		}
	}

	// Token: 0x06001047 RID: 4167 RVA: 0x0005D89C File Offset: 0x0005BA9C
	private void HandlePlankOnBroken(object sender, EventArgs e)
	{
		Breakable breakable = (Breakable)sender;
		breakable.OnBroken -= this.HandlePlankOnBroken;
		if (this.m_Planks.Contains(breakable))
		{
			this.m_Planks.Remove(breakable);
		}
		if (this.m_Planks.Count <= 0)
		{
			this.m_Door.Unlock();
			this.OnUnlocked.Send(this);
		}
	}

	// Token: 0x06001048 RID: 4168 RVA: 0x0005D902 File Offset: 0x0005BB02
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DA7 RID: 3495
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x04000DA8 RID: 3496
	[SerializeField]
	private List<Breakable> m_Planks;
}
