using System;

// Token: 0x0200011D RID: 285
public class StatRequirement
{
	// Token: 0x170000EB RID: 235
	// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00052289 File Offset: 0x00050489
	// (set) Token: 0x06000D7C RID: 3452 RVA: 0x00052291 File Offset: 0x00050491
	public StatAchievement Stat
	{
		get
		{
			return this.stat;
		}
		set
		{
			this.stat = value;
		}
	}

	// Token: 0x170000EC RID: 236
	// (get) Token: 0x06000D7D RID: 3453 RVA: 0x0005229A File Offset: 0x0005049A
	// (set) Token: 0x06000D7E RID: 3454 RVA: 0x000522A2 File Offset: 0x000504A2
	public int MinimumRequirement
	{
		get
		{
			return this.minimumRequirement;
		}
		set
		{
			this.minimumRequirement = value;
		}
	}

	// Token: 0x06000D7F RID: 3455 RVA: 0x000522AB File Offset: 0x000504AB
	public StatRequirement(StatAchievement stat, int minimumRequirement)
	{
		this.stat = stat;
		this.minimumRequirement = minimumRequirement;
	}

	// Token: 0x06000D80 RID: 3456 RVA: 0x000522C1 File Offset: 0x000504C1
	public StatRequirement()
	{
	}

	// Token: 0x04000BD3 RID: 3027
	private StatAchievement stat;

	// Token: 0x04000BD4 RID: 3028
	private int minimumRequirement;
}
