using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200005A RID: 90
public class CH1EntranceDoor : TMGMonoBehaviour
{
	// Token: 0x06000375 RID: 885 RVA: 0x00014A5B File Offset: 0x00012C5B
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ActiveDoor.SetActive(true);
		this.m_EndingDoor.SetActive(false);
		this.m_Portal = base.gameObject.GetComponent<OcclusionPortal>();
	}

	// Token: 0x06000376 RID: 886 RVA: 0x00014A8C File Offset: 0x00012C8C
	public void Activate()
	{
		if (this.m_Portal)
		{
			this.m_Portal.open = true;
		}
		this.m_ActiveDoor.SetActive(false);
		this.m_EndingDoor.SetActive(true);
	}

	// Token: 0x06000377 RID: 887 RVA: 0x00014ABF File Offset: 0x00012CBF
	protected override void OnDisposed()
	{
		this.m_Portal = null;
		base.OnDisposed();
	}

	// Token: 0x040002DC RID: 732
	[SerializeField]
	private GameObject m_ActiveDoor;

	// Token: 0x040002DD RID: 733
	[SerializeField]
	private GameObject m_EndingDoor;

	// Token: 0x040002DE RID: 734
	private OcclusionPortal m_Portal;
}
