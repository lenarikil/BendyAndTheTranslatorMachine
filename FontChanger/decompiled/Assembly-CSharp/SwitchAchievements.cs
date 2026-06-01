using System;
using UnityEngine;

// Token: 0x0200011F RID: 287
public class SwitchAchievements : IAchievements
{
	// Token: 0x06000D90 RID: 3472 RVA: 0x0005244E File Offset: 0x0005064E
	public void SetAchievementUser(int userID)
	{
	}

	// Token: 0x06000D91 RID: 3473 RVA: 0x00052450 File Offset: 0x00050650
	public void Initialize(AchievementIDMapping[] mapping = null)
	{
	}

	// Token: 0x06000D92 RID: 3474 RVA: 0x00052452 File Offset: 0x00050652
	public bool GetAchievement(AchievementName name)
	{
		Debug.Log("*** SwitchAchievements = in GetAchievement()");
		return false;
	}

	// Token: 0x06000D93 RID: 3475 RVA: 0x0005245F File Offset: 0x0005065F
	public void SetAchievement(AchievementName name)
	{
	}

	// Token: 0x06000D94 RID: 3476 RVA: 0x00052461 File Offset: 0x00050661
	public void ClearAchievement(AchievementName name)
	{
	}

	// Token: 0x06000D95 RID: 3477 RVA: 0x00052463 File Offset: 0x00050663
	public void SetStat(StatName name, int data)
	{
	}

	// Token: 0x06000D96 RID: 3478 RVA: 0x00052465 File Offset: 0x00050665
	public void SetStat(StatName name, float data)
	{
		this.SetStat(name, (int)data);
	}

	// Token: 0x06000D97 RID: 3479 RVA: 0x00052470 File Offset: 0x00050670
	public void GetStat(StatName name, out int? data)
	{
		data = new int?(0);
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0005247E File Offset: 0x0005067E
	public void GetStat(StatName name, out float? data)
	{
		data = new float?(0f);
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x00052490 File Offset: 0x00050690
	public void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
	}

	// Token: 0x06000D9A RID: 3482 RVA: 0x00052492 File Offset: 0x00050692
	public void StoreStats()
	{
	}

	// Token: 0x06000D9B RID: 3483 RVA: 0x00052494 File Offset: 0x00050694
	public void ResetStats()
	{
	}

	// Token: 0x06000D9C RID: 3484 RVA: 0x00052496 File Offset: 0x00050696
	public void ResetStatsAndAchievements()
	{
	}

	// Token: 0x06000D9D RID: 3485 RVA: 0x00052498 File Offset: 0x00050698
	public bool IsConnected()
	{
		return false;
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0005249B File Offset: 0x0005069B
	private void SendUpdateStats()
	{
	}
}
