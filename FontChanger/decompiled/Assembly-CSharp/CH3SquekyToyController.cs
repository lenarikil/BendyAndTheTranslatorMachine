using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000090 RID: 144
public class CH3SquekyToyController : BaseController
{
	// Token: 0x0600067F RID: 1663 RVA: 0x0002A20C File Offset: 0x0002840C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_SqueakyToys.Count; i++)
		{
			this.m_SqueakyToys[i].OnInteracted += this.HandleSqueakyToyOnInteracted;
		}
	}

	// Token: 0x06000680 RID: 1664 RVA: 0x0002A254 File Offset: 0x00028454
	private void HandleSqueakyToyOnInteracted(object sender, EventArgs e)
	{
		SqueakToy squeakToy = (SqueakToy)sender;
		if (!GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SqueakyToys.Contains(squeakToy.GetID()))
		{
			GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SqueakyToys.Add(squeakToy.GetID());
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH3Data.SqueakyToys.Count >= 25)
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.INNER_CHILD);
		}
	}

	// Token: 0x06000681 RID: 1665 RVA: 0x0002A2E5 File Offset: 0x000284E5
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040005F6 RID: 1526
	[SerializeField]
	private List<SqueakToy> m_SqueakyToys;
}
