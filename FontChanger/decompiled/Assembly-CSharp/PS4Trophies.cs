using System;
using UnityEngine;

// Token: 0x0200011B RID: 283
public class PS4Trophies : IAchievements
{
	// Token: 0x06000D62 RID: 3426 RVA: 0x0005213C File Offset: 0x0005033C
	public void SetAchievementUser(int userID)
	{
	}

	// Token: 0x06000D63 RID: 3427 RVA: 0x0005213E File Offset: 0x0005033E
	public bool GetAchievement(AchievementName achievementName)
	{
		return false;
	}

	// Token: 0x06000D64 RID: 3428 RVA: 0x00052141 File Offset: 0x00050341
	private int GetTrophyIDFromAchievement(AchievementName achievementName)
	{
		return 0;
	}

	// Token: 0x06000D65 RID: 3429 RVA: 0x00052144 File Offset: 0x00050344
	public void SetAchievement(AchievementName achievementName)
	{
	}

	// Token: 0x06000D66 RID: 3430 RVA: 0x00052146 File Offset: 0x00050346
	public void ClearAchievement(AchievementName name)
	{
	}

	// Token: 0x06000D67 RID: 3431 RVA: 0x00052148 File Offset: 0x00050348
	public void SetStat(StatName name, int data)
	{
	}

	// Token: 0x06000D68 RID: 3432 RVA: 0x0005214A File Offset: 0x0005034A
	public void SetStat(StatName name, float data)
	{
	}

	// Token: 0x06000D69 RID: 3433 RVA: 0x0005214C File Offset: 0x0005034C
	public void GetStat(StatName name, out int? data)
	{
		data = new int?(0);
	}

	// Token: 0x06000D6A RID: 3434 RVA: 0x0005215A File Offset: 0x0005035A
	public void GetStat(StatName name, out float? data)
	{
		data = new float?(0f);
	}

	// Token: 0x06000D6B RID: 3435 RVA: 0x0005216C File Offset: 0x0005036C
	public void Initialize(AchievementIDMapping[] mapping = null)
	{
	}

	// Token: 0x06000D6C RID: 3436 RVA: 0x0005216E File Offset: 0x0005036E
	public void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
	}

	// Token: 0x06000D6D RID: 3437 RVA: 0x00052170 File Offset: 0x00050370
	public void StoreStats()
	{
	}

	// Token: 0x06000D6E RID: 3438 RVA: 0x00052172 File Offset: 0x00050372
	public void ResetStats()
	{
	}

	// Token: 0x06000D6F RID: 3439 RVA: 0x00052174 File Offset: 0x00050374
	public void ResetStatsAndAchievements()
	{
	}

	// Token: 0x06000D70 RID: 3440 RVA: 0x00052176 File Offset: 0x00050376
	public bool IsConnected()
	{
		return false;
	}

	// Token: 0x06000D71 RID: 3441 RVA: 0x00052179 File Offset: 0x00050379
	private void DumpGameInfo()
	{
	}

	// Token: 0x06000D72 RID: 3442 RVA: 0x0005217B File Offset: 0x0005037B
	private void TrophiesDebugLog(string message)
	{
		Debug.Log("*PS4 TROPHIES* " + message);
	}
}
