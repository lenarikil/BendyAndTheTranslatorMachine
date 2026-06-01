using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000150 RID: 336
public class DoorSideController : TMGMonoBehaviour
{
	// Token: 0x0600105C RID: 4188 RVA: 0x0005DE14 File Offset: 0x0005C014
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Door.Lock();
		this.m_CanOpen = false;
		this.m_ActiveSpace.OnEnter += this.HandleActiveSpaceOnEnter;
		this.m_ActiveSpace.OnExit += this.HandleActiveSpaceOnExit;
	}

	// Token: 0x0600105D RID: 4189 RVA: 0x0005DE67 File Offset: 0x0005C067
	private void HandleActiveSpaceOnEnter(object sender, EventArgs e)
	{
		if (!this.m_CanOpen)
		{
			this.m_CanOpen = true;
			this.m_Door.Unlock();
		}
	}

	// Token: 0x0600105E RID: 4190 RVA: 0x0005DE83 File Offset: 0x0005C083
	private void HandleActiveSpaceOnExit(object sender, EventArgs e)
	{
		if (this.m_CanOpen)
		{
			this.m_CanOpen = false;
			this.m_Door.Lock();
		}
		this.m_ActiveSpace.ResetTrigger();
	}

	// Token: 0x0600105F RID: 4191 RVA: 0x0005DEAA File Offset: 0x0005C0AA
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DB6 RID: 3510
	[SerializeField]
	private BaseDoorController m_Door;

	// Token: 0x04000DB7 RID: 3511
	[SerializeField]
	private EventTrigger m_ActiveSpace;

	// Token: 0x04000DB8 RID: 3512
	private bool m_CanOpen;
}
