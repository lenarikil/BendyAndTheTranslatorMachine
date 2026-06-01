using System;

// Token: 0x020001D4 RID: 468
public static class SeasonalCheck
{
	// Token: 0x0600140D RID: 5133 RVA: 0x0006D7EC File Offset: 0x0006B9EC
	public static bool IsSeasonal()
	{
		bool flag = false;
		if (SeasonalCheck.GetCurrentSeason() != SeasonalType.None)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x0600140E RID: 5134 RVA: 0x0006D808 File Offset: 0x0006BA08
	public static bool IsSeasonal(out SeasonalType seasonalType)
	{
		bool flag = false;
		seasonalType = SeasonalCheck.GetCurrentSeason();
		if (seasonalType != SeasonalType.None)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x0600140F RID: 5135 RVA: 0x0006D828 File Offset: 0x0006BA28
	public static SeasonalType GetCurrentSeason()
	{
		SeasonalType seasonalType = SeasonalType.None;
		DateTime now = DateTime.Now;
		if (now.Month == 2 && now.Day > 10 && now.Day < 16)
		{
			seasonalType = (SeasonalType)1;
		}
		else if (now.Month == 10 && now.Day >= 23)
		{
			seasonalType = SeasonalType.InkDemonsEve;
		}
		else if (now.Month == 11 && now.Day > 19 && now.Day < 30)
		{
			seasonalType = (SeasonalType)3;
		}
		else if (now.Month == 12 && now.Day > 23 && now.Day < 27)
		{
			seasonalType = (SeasonalType)4;
		}
		return seasonalType;
	}
}
