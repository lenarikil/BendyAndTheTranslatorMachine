using System;

// Token: 0x02000118 RID: 280
public interface IAchievements
{
	// Token: 0x06000D4D RID: 3405
	void Initialize(AchievementIDMapping[] mapping = null);

	// Token: 0x06000D4E RID: 3406
	void SetAchievementUser(int userID);

	// Token: 0x06000D4F RID: 3407
	bool GetAchievement(AchievementName name);

	// Token: 0x06000D50 RID: 3408
	void SetAchievement(AchievementName name);

	// Token: 0x06000D51 RID: 3409
	void ClearAchievement(AchievementName name);

	// Token: 0x06000D52 RID: 3410
	void SetStat(StatName name, int data);

	// Token: 0x06000D53 RID: 3411
	void SetStat(StatName name, float data);

	// Token: 0x06000D54 RID: 3412
	void GetStat(StatName name, out int? data);

	// Token: 0x06000D55 RID: 3413
	void GetStat(StatName name, out float? data);

	// Token: 0x06000D56 RID: 3414
	void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress);

	// Token: 0x06000D57 RID: 3415
	void StoreStats();

	// Token: 0x06000D58 RID: 3416
	void ResetStats();

	// Token: 0x06000D59 RID: 3417
	void ResetStatsAndAchievements();

	// Token: 0x06000D5A RID: 3418
	bool IsConnected();
}
