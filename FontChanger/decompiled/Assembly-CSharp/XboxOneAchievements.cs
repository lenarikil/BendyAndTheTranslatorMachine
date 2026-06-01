using System;
using UnityEngine;

// Token: 0x02000120 RID: 288
public class XboxOneAchievements : IAchievements
{
	// Token: 0x06000DA0 RID: 3488 RVA: 0x000524A5 File Offset: 0x000506A5
	public void SetAchievementUser(int userID)
	{
	}

	// Token: 0x06000DA1 RID: 3489 RVA: 0x000524A7 File Offset: 0x000506A7
	public void Initialize(AchievementIDMapping[] mapping = null)
	{
	}

	// Token: 0x06000DA2 RID: 3490 RVA: 0x000524A9 File Offset: 0x000506A9
	public bool GetAchievement(AchievementName name)
	{
		Debug.Log("*** XboxOneAchievements = in GetAchievement()");
		return false;
	}

	// Token: 0x06000DA3 RID: 3491 RVA: 0x000524B6 File Offset: 0x000506B6
	public void SetAchievement(AchievementName name)
	{
	}

	// Token: 0x06000DA4 RID: 3492 RVA: 0x000524B8 File Offset: 0x000506B8
	public void ClearAchievement(AchievementName name)
	{
	}

	// Token: 0x06000DA5 RID: 3493 RVA: 0x000524BA File Offset: 0x000506BA
	public void SetStat(StatName name, int data)
	{
	}

	// Token: 0x06000DA6 RID: 3494 RVA: 0x000524BC File Offset: 0x000506BC
	public void SetStat(StatName name, float data)
	{
		this.SetStat(name, (int)data);
	}

	// Token: 0x06000DA7 RID: 3495 RVA: 0x000524C7 File Offset: 0x000506C7
	public void GetStat(StatName name, out int? data)
	{
		data = new int?(0);
	}

	// Token: 0x06000DA8 RID: 3496 RVA: 0x000524D5 File Offset: 0x000506D5
	public void GetStat(StatName name, out float? data)
	{
		data = new float?(0f);
	}

	// Token: 0x06000DA9 RID: 3497 RVA: 0x000524E7 File Offset: 0x000506E7
	public void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
	}

	// Token: 0x06000DAA RID: 3498 RVA: 0x000524E9 File Offset: 0x000506E9
	public void StoreStats()
	{
	}

	// Token: 0x06000DAB RID: 3499 RVA: 0x000524EB File Offset: 0x000506EB
	public void ResetStats()
	{
	}

	// Token: 0x06000DAC RID: 3500 RVA: 0x000524ED File Offset: 0x000506ED
	public void ResetStatsAndAchievements()
	{
	}

	// Token: 0x06000DAD RID: 3501 RVA: 0x000524EF File Offset: 0x000506EF
	public bool IsConnected()
	{
		return false;
	}

	// Token: 0x06000DAE RID: 3502 RVA: 0x000524F2 File Offset: 0x000506F2
	private void SendUpdateStats()
	{
	}
}
