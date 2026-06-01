using System;
using System.Collections.Generic;
using TMG.Core;
using UnityEngine;

// Token: 0x02000210 RID: 528
public class PositionRandomizer : TMGMonoBehaviour
{
	// Token: 0x0600162F RID: 5679 RVA: 0x00077F2C File Offset: 0x0007612C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.movableObject == null || this.positions.Count <= 0)
		{
			return;
		}
		this.positions.Shuffle<Transform>();
		int num = Random.Range(0, this.positions.Count);
		Transform transform = this.positions[num];
		this.movableObject.position = transform.position;
		this.movableObject.rotation = transform.rotation;
		base.Dispose();
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x00077FAE File Offset: 0x000761AE
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001486 RID: 5254
	[SerializeField]
	private Transform movableObject;

	// Token: 0x04001487 RID: 5255
	[SerializeField]
	private List<Transform> positions = new List<Transform>();
}
