using System;

// Token: 0x0200011C RID: 284
public class StatAchievement
{
	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000D74 RID: 3444 RVA: 0x00052195 File Offset: 0x00050395
	// (set) Token: 0x06000D75 RID: 3445 RVA: 0x0005219D File Offset: 0x0005039D
	public int? CurrentValue
	{
		get
		{
			return this._CurrentValue;
		}
		set
		{
			this._CurrentValue = value;
		}
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x06000D76 RID: 3446 RVA: 0x000521A6 File Offset: 0x000503A6
	public StatName StatKey
	{
		get
		{
			return this._StatName;
		}
	}

	// Token: 0x06000D77 RID: 3447 RVA: 0x000521AE File Offset: 0x000503AE
	public StatAchievement(StatName statName)
	{
		this._StatName = statName;
		AchievementsController.GetStat(this._StatName, out this._CurrentValue);
	}

	// Token: 0x06000D78 RID: 3448 RVA: 0x000521D0 File Offset: 0x000503D0
	public void IncrementStat()
	{
		this._CurrentValue++;
		this.SaveStat();
	}

	// Token: 0x06000D79 RID: 3449 RVA: 0x00052214 File Offset: 0x00050414
	public void IncrementStatByValue(int incrementAmount)
	{
		this._CurrentValue += incrementAmount;
		this.SaveStat();
	}

	// Token: 0x06000D7A RID: 3450 RVA: 0x00052258 File Offset: 0x00050458
	public void SaveStat()
	{
		if (this._CurrentValue == null)
		{
			this._CurrentValue = new int?(0);
		}
		AchievementsController.SetStat(this._StatName, this._CurrentValue.Value);
	}

	// Token: 0x04000BD1 RID: 3025
	private StatName _StatName;

	// Token: 0x04000BD2 RID: 3026
	private int? _CurrentValue;
}
