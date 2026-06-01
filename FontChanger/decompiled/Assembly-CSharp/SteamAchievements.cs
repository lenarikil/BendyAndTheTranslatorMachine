using System;
using Steamworks;
using UnityEngine;

// Token: 0x0200011E RID: 286
public class SteamAchievements : IAchievements
{
	// Token: 0x06000D81 RID: 3457 RVA: 0x000522C9 File Offset: 0x000504C9
	public void SetAchievementUser(int userID)
	{
	}

	// Token: 0x06000D82 RID: 3458 RVA: 0x000522CB File Offset: 0x000504CB
	public void Initialize(AchievementIDMapping[] mapping = null)
	{
		this._IsInitialized = true;
	}

	// Token: 0x06000D83 RID: 3459 RVA: 0x000522D4 File Offset: 0x000504D4
	public void SetStat(StatName name, int data)
	{
	}

	// Token: 0x06000D84 RID: 3460 RVA: 0x000522D6 File Offset: 0x000504D6
	public void SetStat(StatName name, float data)
	{
	}

	// Token: 0x06000D85 RID: 3461 RVA: 0x000522D8 File Offset: 0x000504D8
	public bool GetAchievement(AchievementName name)
	{
		SteamUserStats.RequestCurrentStats();
		bool flag;
		SteamUserStats.GetAchievement(name.ToString(), out flag);
		Debug.Log(string.Concat(new string[]
		{
			"Game ID: ",
			622650.ToString(),
			"\nSteam Game ID: ",
			AppId_t.Invalid.m_AppId.ToString(),
			"\nAchievement: ",
			name.ToString(),
			"\nSteam Has Achievement: ",
			SteamUserStats.GetAchievement(name.ToString(), out flag).ToString(),
			"\nIs Achieved: ",
			flag.ToString()
		}));
		return flag;
	}

	// Token: 0x06000D86 RID: 3462 RVA: 0x00052396 File Offset: 0x00050596
	public void SetAchievement(AchievementName name)
	{
		if (!this.GetAchievement(name))
		{
			Debug.Log("Achievement Found: " + name.ToString());
			SteamUserStats.SetAchievement(name.ToString());
			SteamUserStats.StoreStats();
		}
	}

	// Token: 0x06000D87 RID: 3463 RVA: 0x000523D6 File Offset: 0x000505D6
	public void ClearAchievement(AchievementName name)
	{
		SteamUserStats.ClearAchievement(name.ToString());
	}

	// Token: 0x06000D88 RID: 3464 RVA: 0x000523EB File Offset: 0x000505EB
	public void GetStat(StatName name, out int? data)
	{
		data = new int?(0);
	}

	// Token: 0x06000D89 RID: 3465 RVA: 0x000523F9 File Offset: 0x000505F9
	public void GetStat(StatName name, out float? data)
	{
		data = new float?(0f);
	}

	// Token: 0x06000D8A RID: 3466 RVA: 0x0005240B File Offset: 0x0005060B
	public void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
	}

	// Token: 0x06000D8B RID: 3467 RVA: 0x0005240D File Offset: 0x0005060D
	public void ResetStats()
	{
	}

	// Token: 0x06000D8C RID: 3468 RVA: 0x0005240F File Offset: 0x0005060F
	public void ResetStatsAndAchievements()
	{
	}

	// Token: 0x06000D8D RID: 3469 RVA: 0x00052411 File Offset: 0x00050611
	public void StoreStats()
	{
	}

	// Token: 0x06000D8E RID: 3470 RVA: 0x00052413 File Offset: 0x00050613
	public bool IsConnected()
	{
		return GameManager.Instance.SteamManager && GameManager.Instance.SteamManager.IsInitialized && this._IsInitialized && SteamUser.BLoggedOn();
	}

	// Token: 0x04000BD5 RID: 3029
	private bool _IsInitialized;
}
