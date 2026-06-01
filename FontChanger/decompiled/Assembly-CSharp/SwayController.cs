using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class SwayController : TMGMonoBehaviour
{
	// Token: 0x06001105 RID: 4357 RVA: 0x00060D49 File Offset: 0x0005EF49
	public void EnableSway()
	{
		this.SwayProp.Sway();
	}

	// Token: 0x06001106 RID: 4358 RVA: 0x00060D56 File Offset: 0x0005EF56
	public void EnableHeavySway(float intensity)
	{
		this.SwayProp.HeavySway(intensity);
	}

	// Token: 0x06001107 RID: 4359 RVA: 0x00060D64 File Offset: 0x0005EF64
	public void ResetSway()
	{
		this.SwayProp.ResetSway();
	}

	// Token: 0x06001108 RID: 4360 RVA: 0x00060D71 File Offset: 0x0005EF71
	public void DisableSway()
	{
		this.SwayProp.Stop();
	}

	// Token: 0x06001109 RID: 4361 RVA: 0x00060D7E File Offset: 0x0005EF7E
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000E22 RID: 3618
	[SerializeField]
	private SwayProp SwayProp;
}
