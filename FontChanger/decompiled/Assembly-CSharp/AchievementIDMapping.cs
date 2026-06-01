using System;

// Token: 0x02000113 RID: 275
[Serializable]
public class AchievementIDMapping
{
	// Token: 0x06000D24 RID: 3364 RVA: 0x00051444 File Offset: 0x0004F644
	public AchievementIDMapping(int id, AchievementName name)
	{
		this.AchievementID = id;
		this.AchievementName = name;
	}

	// Token: 0x04000B7C RID: 2940
	public AchievementName AchievementName;

	// Token: 0x04000B7D RID: 2941
	public int AchievementID;
}
