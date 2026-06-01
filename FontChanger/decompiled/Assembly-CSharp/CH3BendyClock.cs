using System;
using TMG.Core;
using UnityEngine;

// Token: 0x0200009E RID: 158
public class CH3BendyClock : TMGMonoBehaviour
{
	// Token: 0x0600075E RID: 1886 RVA: 0x0003072C File Offset: 0x0002E92C
	private void Update()
	{
		DateTime now = DateTime.Now;
		this.m_HourHand.localRotation = Quaternion.Euler((float)now.Hour * 30f, 0f, 0f);
		this.m_MinuteHand.localRotation = Quaternion.Euler((float)now.Minute * 6f, 0f, 0f);
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0003078F File Offset: 0x0002E98F
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006A4 RID: 1700
	private const float m_HoursToDegrees = 30f;

	// Token: 0x040006A5 RID: 1701
	private const float m_MinutesToDegrees = 6f;

	// Token: 0x040006A6 RID: 1702
	[SerializeField]
	private Transform m_HourHand;

	// Token: 0x040006A7 RID: 1703
	[SerializeField]
	private Transform m_MinuteHand;
}
