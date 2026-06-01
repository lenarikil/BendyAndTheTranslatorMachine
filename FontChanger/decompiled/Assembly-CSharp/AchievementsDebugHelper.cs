using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000117 RID: 279
public class AchievementsDebugHelper : MonoBehaviour
{
	// Token: 0x06000D42 RID: 3394 RVA: 0x00051984 File Offset: 0x0004FB84
	private void OnGUI()
	{
		bool showDebugInfo = this._ShowDebugInfo;
	}

	// Token: 0x06000D43 RID: 3395 RVA: 0x0005198D File Offset: 0x0004FB8D
	private void DrawAchievements()
	{
		if (this._IsShowingAchievements)
		{
			if (!this._IsShowingIndividualAchievement)
			{
				this.DrawAchievementButtons();
				return;
			}
			this.DrawIndividualAchievement();
		}
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x000519AC File Offset: 0x0004FBAC
	private void DrawAchievementButtons()
	{
		int num = this._DefaultXOffset;
		int num2 = 10;
		foreach (KeyValuePair<AchievementName, string> keyValuePair in AchievementsController.AchievementNames)
		{
			if (GUI.Button(new Rect((float)num, (float)num2, 130f, (float)this._ButtonHeight), keyValuePair.Value))
			{
				this._IsShowingIndividualAchievement = true;
				this._CurrentAchievementShowing = keyValuePair;
			}
			num += this._DefaultXOffset;
			if (num > 600)
			{
				num = this._DefaultXOffset;
				num2 += 40;
			}
		}
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x00051A50 File Offset: 0x0004FC50
	private void DrawIndividualAchievement()
	{
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 10f, 130f, (float)this._ButtonHeight), this._CurrentAchievementShowing.Value))
		{
			this._IsShowingIndividualAchievement = false;
			this._AchievementStatus = string.Empty;
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 60f, 200f, (float)this._ButtonHeight), "Unlock Achievement"))
		{
			AchievementsController.SetAchievement(this._CurrentAchievementShowing.Key);
			this._AchievementStatus = "Achievement Status: Successfully got an achievement!";
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 100f, 200f, (float)this._ButtonHeight), "Clear Achievement"))
		{
			AchievementsController.ClearAchievement(this._CurrentAchievementShowing.Key);
			this._AchievementStatus = "Achievement Status: Successfully cleared an achievement!";
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 140f, 200f, (float)this._ButtonHeight), "Check Achievement"))
		{
			if (AchievementsController.GetAchievement(this._CurrentAchievementShowing.Key))
			{
				this._AchievementStatus = "Achievement Status: achievement is unlocked!";
			}
			else
			{
				this._AchievementStatus = "Achievement Status: achievement is locked!";
			}
		}
		GUI.Label(new Rect((float)this._DefaultXOffset, 170f, 500f, 20f), this._AchievementStatus);
	}

	// Token: 0x06000D46 RID: 3398 RVA: 0x00051B9F File Offset: 0x0004FD9F
	private void DrawStats()
	{
		if (this._IsShowingStats)
		{
			if (this._IsShowingIndividualStat)
			{
				this.DrawIndividualStat();
				return;
			}
			this.DrawStatsButtons();
		}
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x00051BC0 File Offset: 0x0004FDC0
	private void DrawStatsButtons()
	{
		int num = this._DefaultXOffset;
		int num2 = 10;
		foreach (StatAchievement statAchievement in AchievementsController.Stats)
		{
			if (GUI.Button(new Rect((float)num, (float)num2, 130f, (float)this._ButtonHeight), statAchievement.StatKey.ToString()))
			{
				this._IsShowingIndividualStat = true;
				this._CurrentStatName = statAchievement.StatKey;
				AchievementsController.GetStat(this._CurrentStatName, out this._CurrentStatValue);
			}
			num += this._DefaultXOffset;
			if (num > 600)
			{
				num = this._DefaultXOffset;
				num2 += 40;
			}
		}
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x00051C84 File Offset: 0x0004FE84
	private void DrawIndividualStat()
	{
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 10f, 130f, (float)this._ButtonHeight), this._CurrentStatName.ToString()))
		{
			this._IsShowingIndividualStat = false;
		}
		if (this._CurrentStatValue != null)
		{
			GUI.Label(new Rect((float)(this._DefaultXOffset * 2), 10f, 250f, (float)(this._ButtonHeight * 2)), this._CurrentStatValue.ToString());
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 60f, 60f, (float)this._ButtonHeight), "+1"))
		{
			this._CurrentStatValue++;
			AchievementsController.IncrementStatByValue(this._CurrentStatName, 1);
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 110f, 60f, (float)this._ButtonHeight), "+10"))
		{
			this._CurrentStatValue += 10;
			AchievementsController.IncrementStatByValue(this._CurrentStatName, 10);
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 160f, 60f, (float)this._ButtonHeight), "+100"))
		{
			this._CurrentStatValue += 100;
			AchievementsController.IncrementStatByValue(this._CurrentStatName, 100);
		}
		if (GUI.Button(new Rect((float)this._DefaultXOffset, 210f, 60f, (float)this._ButtonHeight), "+1,000"))
		{
			this._CurrentStatValue += 1000;
			AchievementsController.IncrementStatByValue(this._CurrentStatName, 1000);
		}
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x00051EB0 File Offset: 0x000500B0
	private void DrawHideShowAchievementButton()
	{
		if (GUI.Button(new Rect(10f, 10f, 130f, (float)this._ButtonHeight), this._IsShowingAchievements ? "Hide Achievements" : "Show Achievements"))
		{
			this._IsShowingAchievements = !this._IsShowingAchievements;
			if (!this._IsShowingAchievements)
			{
				this._IsShowingIndividualAchievement = false;
			}
			this._IsShowingIndividualStat = false;
			this._IsShowingStats = false;
		}
	}

	// Token: 0x06000D4A RID: 3402 RVA: 0x00051F20 File Offset: 0x00050120
	private void DrawShowHideStatButton()
	{
		if (GUI.Button(new Rect(10f, 50f, 130f, (float)this._ButtonHeight), this._IsShowingStats ? "Hide Stats" : "Show Stats"))
		{
			this._IsShowingStats = !this._IsShowingStats;
			if (!this._IsShowingStats)
			{
				this._IsShowingIndividualAchievement = false;
			}
			this._IsShowingAchievements = false;
			this._IsShowingIndividualStat = false;
		}
	}

	// Token: 0x06000D4B RID: 3403 RVA: 0x00051F90 File Offset: 0x00050190
	private void DrawResetButtons()
	{
		if (GUI.Button(new Rect(10f, 90f, 130f, (float)this._ButtonHeight), "Reset Stats"))
		{
			AchievementsController.ResetStats();
		}
		if (GUI.Button(new Rect(10f, 130f, 130f, (float)this._ButtonHeight), "Reset Achievements"))
		{
			foreach (KeyValuePair<AchievementName, string> keyValuePair in AchievementsController.AchievementNames)
			{
				AchievementsController.ClearAchievement(keyValuePair.Key);
			}
			AchievementsController.StoreStats();
		}
		GUI.Button(new Rect(10f, 170f, 130f, (float)this._ButtonHeight), "Clear All Level Times");
		if (GUI.Button(new Rect(10f, 200f, 130f, (float)this._ButtonHeight), "Clear All PlayerPrefs"))
		{
			PlayerPrefs.DeleteAll();
		}
	}

	// Token: 0x04000BC2 RID: 3010
	[SerializeField]
	private bool _ShowDebugInfo = true;

	// Token: 0x04000BC3 RID: 3011
	private bool _IsShowingAchievements;

	// Token: 0x04000BC4 RID: 3012
	private bool _IsShowingIndividualAchievement;

	// Token: 0x04000BC5 RID: 3013
	private bool _IsShowingStats;

	// Token: 0x04000BC6 RID: 3014
	private bool _IsShowingIndividualStat;

	// Token: 0x04000BC7 RID: 3015
	private string _AchievementStatus = string.Empty;

	// Token: 0x04000BC8 RID: 3016
	private int? _CurrentStatValue;

	// Token: 0x04000BC9 RID: 3017
	private int _DefaultXOffset = 150;

	// Token: 0x04000BCA RID: 3018
	private int _ButtonHeight = 30;

	// Token: 0x04000BCB RID: 3019
	private KeyValuePair<AchievementName, string> _CurrentAchievementShowing;

	// Token: 0x04000BCC RID: 3020
	private StatName _CurrentStatName;
}
