using System;
using TMG.Core;
using UnityEngine;

// Token: 0x02000211 RID: 529
public class EditorScenePlay : TMGMonoBehaviour
{
	// Token: 0x06001632 RID: 5682 RVA: 0x00077FC9 File Offset: 0x000761C9
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x00077FD1 File Offset: 0x000761D1
	public override void InitOnComplete()
	{
		base.InitOnComplete();
	}

	// Token: 0x04001488 RID: 5256
	[SerializeField]
	private GameObject UIVisuals;

	// Token: 0x04001489 RID: 5257
	[SerializeField]
	private GameObject GameInitializer;

	// Token: 0x0400148A RID: 5258
	[SerializeField]
	private GameObject s13AudioManager;

	// Token: 0x0400148B RID: 5259
	private float m_Timer;
}
