using System;
using System.Collections.Generic;
using I2.Loc;
using TMG.Core;
using UnityEngine;

// Token: 0x0200017D RID: 381
public class ObjectiveDataVO : TMGAbstractDisposable
{
	// Token: 0x06001139 RID: 4409 RVA: 0x000624B0 File Offset: 0x000606B0
	public static ObjectiveDataVO Create(string header, string objective, string tip, float delay = 0f, bool isCurrentObjective = false, float playInDelay = 0f)
	{
		return new ObjectiveDataVO
		{
			Header = header,
			Objective = objective,
			Tip = tip,
			Delay = delay,
			PlayInDelay = playInDelay,
			IsCurrentObjective = isCurrentObjective
		};
	}

	// Token: 0x0600113A RID: 4410 RVA: 0x00062500 File Offset: 0x00060700
	public void AddItems(List<Sprite> items)
	{
		this.Items = items;
		this.Collected = new List<bool>();
		for (int i = 0; i < this.Items.Count; i++)
		{
			this.Collected.Add(false);
		}
	}

	// Token: 0x0600113B RID: 4411 RVA: 0x00062541 File Offset: 0x00060741
	public void AddItemCounter(Sprite item, int itemCounter)
	{
		this.Item = item;
		this.ItemCounter = itemCounter;
	}

	// Token: 0x04001087 RID: 4231
	public LocalizedString Header;

	// Token: 0x04001088 RID: 4232
	public LocalizedString Objective;

	// Token: 0x04001089 RID: 4233
	public LocalizedString Tip;

	// Token: 0x0400108A RID: 4234
	public float Delay;

	// Token: 0x0400108B RID: 4235
	public float PlayInDelay;

	// Token: 0x0400108C RID: 4236
	public bool IsCurrentObjective;

	// Token: 0x0400108D RID: 4237
	public int ItemCounter;

	// Token: 0x0400108E RID: 4238
	public Sprite Item;

	// Token: 0x0400108F RID: 4239
	public List<Sprite> Items;

	// Token: 0x04001090 RID: 4240
	public List<bool> Collected;
}
