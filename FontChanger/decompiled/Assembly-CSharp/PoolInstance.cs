using System;

// Token: 0x02000009 RID: 9
[Serializable]
public class PoolInstance
{
	// Token: 0x0600004B RID: 75 RVA: 0x00004554 File Offset: 0x00002754
	public PoolInstance(string Title, PoolInstance[] CurrentInstances)
	{
		this.id = this.UniqueID(CurrentInstances);
		this.title = Title;
		this.limits = new int[15];
		for (int i = 0; i < this.limits.Length; i++)
		{
			this.limits[i] = 250 + i * 50;
		}
	}

	// Token: 0x0600004C RID: 76 RVA: 0x000045B0 File Offset: 0x000027B0
	private int UniqueID(PoolInstance[] CurrentInstances)
	{
		int num = 0;
		bool flag = false;
		if (CurrentInstances != null)
		{
			while (!flag)
			{
				num++;
				flag = true;
				for (int i = 0; i < CurrentInstances.Length; i++)
				{
					if (CurrentInstances[i] != null && num == CurrentInstances[i].id)
					{
						flag = false;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x0400004B RID: 75
	public int id;

	// Token: 0x0400004C RID: 76
	public string title;

	// Token: 0x0400004D RID: 77
	public int[] limits;
}
