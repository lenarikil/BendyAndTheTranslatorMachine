using System;

// Token: 0x02000119 RID: 281
public class InGameAchievementTracker
{
	// Token: 0x06000D5B RID: 3419 RVA: 0x000520C1 File Offset: 0x000502C1
	public InGameAchievementTracker(AchievementName achievement, int unlockValue)
	{
		this._CurrentValue = 0;
		this._UnlockValue = unlockValue;
		this._Achievement = achievement;
	}

	// Token: 0x06000D5C RID: 3420 RVA: 0x000520DE File Offset: 0x000502DE
	public void IncrementValue()
	{
		this._CurrentValue++;
		if (this._CurrentValue >= this._UnlockValue)
		{
			AchievementsController.SetAchievement(this._Achievement);
		}
	}

	// Token: 0x06000D5D RID: 3421 RVA: 0x00052107 File Offset: 0x00050307
	public void Reset()
	{
		this._CurrentValue = 0;
	}

	// Token: 0x04000BCD RID: 3021
	private int _CurrentValue;

	// Token: 0x04000BCE RID: 3022
	private int _UnlockValue;

	// Token: 0x04000BCF RID: 3023
	private AchievementName _Achievement;
}
