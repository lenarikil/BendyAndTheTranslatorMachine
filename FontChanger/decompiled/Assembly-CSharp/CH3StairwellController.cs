using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000091 RID: 145
public class CH3StairwellController : TMGMonoBehaviour
{
	// Token: 0x06000683 RID: 1667 RVA: 0x0002A2F8 File Offset: 0x000284F8
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_DoorControllers.Count; i++)
		{
			this.m_DoorControllers[i].Lock();
		}
	}

	// Token: 0x06000684 RID: 1668 RVA: 0x0002A334 File Offset: 0x00028534
	public void CloseAllFloors()
	{
		for (int i = 0; i < this.m_DoorControllers.Count; i++)
		{
			this.m_DoorControllers[i].Unlock();
			this.m_DoorControllers[i].Close();
			this.m_DoorControllers[i].Lock();
		}
	}

	// Token: 0x06000685 RID: 1669 RVA: 0x0002A38C File Offset: 0x0002858C
	public void OpenAllFloors()
	{
		for (int i = 0; i < this.m_DoorControllers.Count; i++)
		{
			this.m_DoorControllers[i].Unlock();
			this.m_DoorControllers[i].Open(0f, Ease.Linear, 145f);
		}
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0002A3DC File Offset: 0x000285DC
	public void UnlockAllFloors()
	{
		for (int i = 0; i < this.m_DoorControllers.Count; i++)
		{
			this.m_DoorControllers[i].Unlock();
		}
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0002A410 File Offset: 0x00028610
	public void LockAllFloors()
	{
		for (int i = 0; i < this.m_DoorControllers.Count; i++)
		{
			this.m_DoorControllers[i].Close();
			this.m_DoorControllers[i].Lock();
		}
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0002A455 File Offset: 0x00028655
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040005F7 RID: 1527
	[SerializeField]
	private List<BaseDoorController> m_DoorControllers;
}
