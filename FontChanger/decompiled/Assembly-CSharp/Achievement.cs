using System;

// Token: 0x02000112 RID: 274
public class Achievement
{
	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06000D1E RID: 3358 RVA: 0x000513FD File Offset: 0x0004F5FD
	// (set) Token: 0x06000D1F RID: 3359 RVA: 0x00051405 File Offset: 0x0004F605
	public AchievementName AchievementName { get; private set; }

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0005140E File Offset: 0x0004F60E
	// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00051416 File Offset: 0x0004F616
	public string DisplayName { get; private set; }

	// Token: 0x06000D22 RID: 3362 RVA: 0x0005141F File Offset: 0x0004F61F
	public Achievement(int id, AchievementName name, string displayName)
	{
		this.ID = id;
		this.AchievementName = name;
		this.DisplayName = displayName;
	}

	// Token: 0x06000D23 RID: 3363 RVA: 0x0005143C File Offset: 0x0004F63C
	public Achievement()
	{
	}

	// Token: 0x04000B79 RID: 2937
	public int ID;
}
