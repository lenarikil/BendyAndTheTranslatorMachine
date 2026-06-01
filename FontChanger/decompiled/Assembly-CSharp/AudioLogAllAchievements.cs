using System;

// Token: 0x02000149 RID: 329
public static class AudioLogAllAchievements
{
	// Token: 0x0600102B RID: 4139 RVA: 0x0005D1F0 File Offset: 0x0005B3F0
	public static void Check()
	{
		if (GameManager.Instance.AchievementManager.GetAchievement(AchievementName.THE_PAST_SPEAKS) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.OLD_PROBLEMS) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.HEARING_VOICES) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.STILL_LISTENING) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.NOW_HEAR_THIS))
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.THE_VOICE_COLLECTOR);
		}
	}
}
