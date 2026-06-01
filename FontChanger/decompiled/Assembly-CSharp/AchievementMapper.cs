using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000114 RID: 276
public class AchievementMapper : MonoBehaviour
{
	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06000D25 RID: 3365 RVA: 0x0005145A File Offset: 0x0004F65A
	public AchievementIDMapping[] AchievementIDs
	{
		get
		{
			return this.achievementIDs.ToArray();
		}
	}

	// Token: 0x04000B7E RID: 2942
	[SerializeField]
	private List<AchievementIDMapping> achievementIDs;
}
