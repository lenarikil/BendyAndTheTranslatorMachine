using System;
using TMG.Core;

// Token: 0x020001AA RID: 426
public class AchievementManager : TMGAbstractDisposable
{
	// Token: 0x0600126D RID: 4717 RVA: 0x00066C5A File Offset: 0x00064E5A
	public void Init()
	{
		this.m_AchievementIDs = new AchievementIDMapping[0];
		this.m_AchievementController = new SteamAchievements();
		if (this.m_AchievementController != null)
		{
			this.m_AchievementController.Initialize(this.m_AchievementIDs);
		}
	}

	// Token: 0x0600126E RID: 4718 RVA: 0x00066C8C File Offset: 0x00064E8C
	private void InitializeStatAchievements()
	{
	}

	// Token: 0x0600126F RID: 4719 RVA: 0x00066C8E File Offset: 0x00064E8E
	public void CheckAchievementsAgainstStatRequirements(StatName statUpdated)
	{
	}

	// Token: 0x06001270 RID: 4720 RVA: 0x00066C90 File Offset: 0x00064E90
	private void DebugOutAllStatProgress()
	{
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x00066C92 File Offset: 0x00064E92
	private StatAchievement GetStatAchievementByStatName(StatName statName)
	{
		return null;
	}

	// Token: 0x06001272 RID: 4722 RVA: 0x00066C95 File Offset: 0x00064E95
	public bool GetAchievement(AchievementName key)
	{
		return this.CanUseAchievements() && this.m_AchievementController.GetAchievement(key);
	}

	// Token: 0x06001273 RID: 4723 RVA: 0x00066CAD File Offset: 0x00064EAD
	public void SetAchievement(AchievementName key)
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.SetAchievement(key);
		this.m_AchievementController.StoreStats();
	}

	// Token: 0x06001274 RID: 4724 RVA: 0x00066CCF File Offset: 0x00064ECF
	public void ClearAchievement(AchievementName key)
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.ClearAchievement(key);
	}

	// Token: 0x06001275 RID: 4725 RVA: 0x00066CE6 File Offset: 0x00064EE6
	public void GetStat(StatName name, out int? data)
	{
		if (!this.CanUseAchievements())
		{
			data = null;
			return;
		}
		this.m_AchievementController.GetStat(name, out data);
	}

	// Token: 0x06001276 RID: 4726 RVA: 0x00066D05 File Offset: 0x00064F05
	public void GetStat(StatName name, out float? data)
	{
		if (!this.CanUseAchievements())
		{
			data = null;
			return;
		}
		this.m_AchievementController.GetStat(name, out data);
	}

	// Token: 0x06001277 RID: 4727 RVA: 0x00066D24 File Offset: 0x00064F24
	public void SetStat(StatName name, int data)
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		StatAchievement statAchievementByStatName = this.GetStatAchievementByStatName(name);
		if (statAchievementByStatName != null)
		{
			statAchievementByStatName.CurrentValue = new int?(data);
		}
		this.m_AchievementController.SetStat(name, data);
	}

	// Token: 0x06001278 RID: 4728 RVA: 0x00066D5E File Offset: 0x00064F5E
	public void SetStat(StatName name, float data)
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.SetStat(name, data);
	}

	// Token: 0x06001279 RID: 4729 RVA: 0x00066D76 File Offset: 0x00064F76
	public void IncrementStatAchievement(StatName name)
	{
		this.CanUseAchievements();
	}

	// Token: 0x0600127A RID: 4730 RVA: 0x00066D7F File Offset: 0x00064F7F
	public void IncrementStatByValue(StatName name, int incrementAmount)
	{
		this.CanUseAchievements();
	}

	// Token: 0x0600127B RID: 4731 RVA: 0x00066D88 File Offset: 0x00064F88
	public void SaveStatAchievement(StatName name)
	{
		this.CanUseAchievements();
	}

	// Token: 0x0600127C RID: 4732 RVA: 0x00066D91 File Offset: 0x00064F91
	public void IndicateProgress(AchievementName name, uint currentProgress, uint maxProgress)
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.IndicateProgress(name, currentProgress, maxProgress);
	}

	// Token: 0x0600127D RID: 4733 RVA: 0x00066DAA File Offset: 0x00064FAA
	public void StoreStats()
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.StoreStats();
	}

	// Token: 0x0600127E RID: 4734 RVA: 0x00066DC0 File Offset: 0x00064FC0
	public void ResetStats()
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.ResetStats();
		this.m_AchievementController.StoreStats();
	}

	// Token: 0x0600127F RID: 4735 RVA: 0x00066DE1 File Offset: 0x00064FE1
	public void ResetStatsAndAchievements()
	{
		if (!this.CanUseAchievements())
		{
			return;
		}
		this.m_AchievementController.ResetStatsAndAchievements();
		this.m_AchievementController.StoreStats();
	}

	// Token: 0x06001280 RID: 4736 RVA: 0x00066E02 File Offset: 0x00065002
	public void SetAchievementUser(int id)
	{
		this.m_AchievementController.SetAchievementUser(id);
	}

	// Token: 0x06001281 RID: 4737 RVA: 0x00066E10 File Offset: 0x00065010
	private bool CanUseAchievements()
	{
		return this.m_AchievementController != null && this.m_AchievementController.IsConnected();
	}

	// Token: 0x040011B8 RID: 4536
	private IAchievements m_AchievementController;

	// Token: 0x040011B9 RID: 4537
	private AchievementIDMapping[] m_AchievementIDs;
}
