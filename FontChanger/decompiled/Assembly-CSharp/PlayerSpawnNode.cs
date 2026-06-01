using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000146 RID: 326
public class PlayerSpawnNode : TMGMonoBehaviour
{
	// Token: 0x0600101C RID: 4124 RVA: 0x0005CE85 File Offset: 0x0005B085
	public override void Init()
	{
		base.Init();
		base.transform.position += new Vector3(0f, 2.955f, 0f);
	}
}
