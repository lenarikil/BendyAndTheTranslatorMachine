using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

// Token: 0x02000116 RID: 278
public class AchievementsController : MonoBehaviour
{
	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000D27 RID: 3367 RVA: 0x0005146F File Offset: 0x0004F66F
	public static Dictionary<AchievementName, string> AchievementNames
	{
		get
		{
			return AchievementsController._AchievementNames;
		}
	}

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00051476 File Offset: 0x0004F676
	public static ReadOnlyCollection<StatAchievement> Stats
	{
		get
		{
			return AchievementsController._StatAchievements.AsReadOnly();
		}
	}

	// Token: 0x06000D29 RID: 3369 RVA: 0x00051484 File Offset: 0x0004F684
	public static void Initialize()
	{
		AchievementIDMapping[] array = new AchievementIDMapping[0];
		AchievementsController._CurrentAchievementsController = new SteamAchievements();
		if (AchievementsController._CurrentAchievementsController != null)
		{
			AchievementsController._CurrentAchievementsController.Initialize(array);
		}
		AchievementsController.InitializeStatAchievements();
		AchievementsController.InitializeAchievementNames();
	}

	// Token: 0x06000D2A RID: 3370 RVA: 0x000514BE File Offset: 0x0004F6BE
	private void Awake()
	{
		AchievementsController.achievementMappers = base.gameObject.GetComponentsInChildren<AchievementMapper>();
	}

	// Token: 0x06000D2B RID: 3371 RVA: 0x000514D0 File Offset: 0x0004F6D0
	private void Start()
	{
	}

	// Token: 0x06000D2C RID: 3372 RVA: 0x000514D2 File Offset: 0x0004F6D2
	private static void InitializeAchievementNames()
	{
		AchievementsController._AchievementNames = new Dictionary<AchievementName, string>();
		AchievementsController.Achievements = new List<Achievement>();
	}

	// Token: 0x06000D2D RID: 3373 RVA: 0x000514E8 File Offset: 0x0004F6E8
	public static void CheckAchievementsAgainstStatRequirements(StatName statUpdated)
	{
		StatAchievement statAchievementByStatName = AchievementsController.GetStatAchievementByStatName(statUpdated);
		foreach (ProgressAchievement progressAchievement in AchievementsController.Achievements.OfType<ProgressAchievement>())
		{
			if (progressAchievement.StatRequirement.Stat == statAchievementByStatName)
			{
				int? currentValue = statAchievementByStatName.CurrentValue;
				int minimumRequirement = progressAchievement.StatRequirement.MinimumRequirement;
				if ((currentValue.GetValueOrDefault() >= minimumRequirement) & (currentValue != null))
				{
					Debug.Log("*AchievementController* Awarding achievement " + progressAchievement.DisplayName);
					AchievementsController._CurrentAchievementsController.SetAchievement(progressAchievement.AchievementName);
				}
			}
		}
		AchievementsController.DebugOutAllStatProgress();
	}

	// Token: 0x06000D2E RID: 3374 RVA: 0x000515A0 File Offset: 0x0004F7A0
	private static void DebugOutAllStatProgress()
	{
		foreach (ProgressAchievement progressAchievement in AchievementsController.Achievements.OfType<ProgressAchievement>())
		{
			StatAchievement statAchievementByStatName = AchievementsController.GetStatAchievementByStatName(progressAchievement.StatRequirement.Stat.StatKey);
			Debug.Log(string.Concat(new string[]
			{
				"*AchievementController* Checking achievement ",
				progressAchievement.DisplayName,
				" with stat requirement ",
				progressAchievement.StatRequirement.Stat.StatKey.ToString(),
				" and minimum req ",
				progressAchievement.StatRequirement.MinimumRequirement.ToString(),
				" current amount is ",
				statAchievementByStatName.CurrentValue.ToString()
			}));
		}
	}

	// Token: 0x06000D2F RID: 3375 RVA: 0x00051690 File Offset: 0x0004F890
	private static StatAchievement GetStatAchievementByStatName(StatName statName)
	{
		return AchievementsController._StatAchievements.Find((StatAchievement statAchievement) => statAchievement.StatKey == statName);
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x000516C0 File Offset: 0x0004F8C0
	private static void InitializeStatAchievements()
	{
		Debug.Log("Initializing stat achievements.");
		AchievementsController._StatAchievements = new List<StatAchievement>();
		foreach (StatAchievement statAchievement in AchievementsController._StatAchievements)
		{
		}
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x00051720 File Offset: 0x0004F920
	public static bool GetAchievement(AchievementName key)
	{
		return AchievementsController.CanUseAchievements() && AchievementsController._CurrentAchievementsController.GetAchievement(key);
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x00051736 File Offset: 0x0004F936
	public static void SetAchievement(AchievementName key)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.SetAchievement(key);
		AchievementsController._CurrentAchievementsController.StoreStats();
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x00051755 File Offset: 0x0004F955
	public static void ClearAchievement(AchievementName key)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.ClearAchievement(key);
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0005176A File Offset: 0x0004F96A
	public static void GetStat(StatName name, out int? data)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			data = null;
			return;
		}
		AchievementsController._CurrentAchievementsController.GetStat(name, out data);
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x00051787 File Offset: 0x0004F987
	public static void GetStat(StatName name, out float? data)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			data = null;
			return;
		}
		AchievementsController._CurrentAchievementsController.GetStat(name, out data);
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x000517A4 File Offset: 0x0004F9A4
	public static void SetStat(StatName name, int data)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			Debug.Log("AchievementController - cannot set achievement");
			return;
		}
		StatAchievement statAchievementByStatName = AchievementsController.GetStatAchievementByStatName(name);
		if (statAchievementByStatName != null)
		{
			Debug.Log("Got stat " + name.ToString() + ", now setting it to " + data.ToString());
			statAchievementByStatName.CurrentValue = new int?(data);
		}
		AchievementsController._CurrentAchievementsController.SetStat(name, data);
	}

	// Token: 0x06000D37 RID: 3383 RVA: 0x0005180D File Offset: 0x0004FA0D
	public static void SetStat(StatName name, float data)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.SetStat(name, data);
	}

	// Token: 0x06000D38 RID: 3384 RVA: 0x00051824 File Offset: 0x0004FA24
	public static void IncrementStatAchievement(StatName name)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		Debug.Log("*Can save stat " + name.ToString() + ". Now trying to find it in collection and increment.*");
		AchievementsController._StatAchievements.Find((StatAchievement achievement) => achievement.StatKey == name).IncrementStat();
	}

	// Token: 0x06000D39 RID: 3385 RVA: 0x00051888 File Offset: 0x0004FA88
	public static void IncrementStatByValue(StatName name, int incrementAmount)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._StatAchievements.Find((StatAchievement achievement) => achievement.StatKey == name).IncrementStatByValue(incrementAmount);
	}

	// Token: 0x06000D3A RID: 3386 RVA: 0x000518C8 File Offset: 0x0004FAC8
	public static void SaveStatAchievement(StatName name)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._StatAchievements.Find((StatAchievement achievement) => achievement.StatKey == name).SaveStat();
	}

	// Token: 0x06000D3B RID: 3387 RVA: 0x00051905 File Offset: 0x0004FB05
	public static void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.IndicateProgress(name, currentProgress, maxProgress);
	}

	// Token: 0x06000D3C RID: 3388 RVA: 0x0005191C File Offset: 0x0004FB1C
	public static void StoreStats()
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.StoreStats();
	}

	// Token: 0x06000D3D RID: 3389 RVA: 0x00051930 File Offset: 0x0004FB30
	public static void ResetStats()
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.ResetStats();
		AchievementsController._CurrentAchievementsController.StoreStats();
	}

	// Token: 0x06000D3E RID: 3390 RVA: 0x0005194E File Offset: 0x0004FB4E
	public static void ResetStatsAndAchievements()
	{
		if (!AchievementsController.CanUseAchievements())
		{
			return;
		}
		AchievementsController._CurrentAchievementsController.ResetStatsAndAchievements();
		AchievementsController._CurrentAchievementsController.StoreStats();
	}

	// Token: 0x06000D3F RID: 3391 RVA: 0x0005196C File Offset: 0x0004FB6C
	public static void SetAchievementUser(int id)
	{
		AchievementsController._CurrentAchievementsController.SetAchievementUser(id);
	}

	// Token: 0x06000D40 RID: 3392 RVA: 0x00051979 File Offset: 0x0004FB79
	private static bool CanUseAchievements()
	{
		return false;
	}

	// Token: 0x04000BBD RID: 3005
	private static IAchievements _CurrentAchievementsController;

	// Token: 0x04000BBE RID: 3006
	private static List<Achievement> Achievements;

	// Token: 0x04000BBF RID: 3007
	private static Dictionary<AchievementName, string> _AchievementNames;

	// Token: 0x04000BC0 RID: 3008
	private static List<StatAchievement> _StatAchievements;

	// Token: 0x04000BC1 RID: 3009
	private static AchievementMapper[] achievementMappers;
}
