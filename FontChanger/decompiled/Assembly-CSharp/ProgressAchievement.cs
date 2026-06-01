using System;

// Token: 0x0200011A RID: 282
public class ProgressAchievement : Achievement
{
	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00052110 File Offset: 0x00050310
	// (set) Token: 0x06000D5F RID: 3423 RVA: 0x00052118 File Offset: 0x00050318
	public StatRequirement StatRequirement { get; private set; }

	// Token: 0x06000D60 RID: 3424 RVA: 0x00052121 File Offset: 0x00050321
	public ProgressAchievement(int id, AchievementName name, string displayName, StatRequirement statRequirement)
		: base(id, name, displayName)
	{
		this.StatRequirement = statRequirement;
	}

	// Token: 0x06000D61 RID: 3425 RVA: 0x00052134 File Offset: 0x00050334
	public ProgressAchievement()
	{
	}
}
