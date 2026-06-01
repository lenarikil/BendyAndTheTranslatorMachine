using System;
using System.Collections.Generic;
using TMG.Data;
using UnityEngine;

// Token: 0x0200014A RID: 330
public class BaconSoupController : BaseController
{
	// Token: 0x0600102C RID: 4140 RVA: 0x0005D26D File Offset: 0x0005B46D
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x0600102D RID: 4141 RVA: 0x0005D278 File Offset: 0x0005B478
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		if (this.m_Chapter == Chapters.ONE)
		{
			this.LoadBaconSoupCollected(GameManager.Instance.GameData.CH1AchievementData.BaconSoup);
			this.m_AchievementAssetKey = AchievementName.A_TASTE_OF_HOME;
			this.m_AchievementDataVO = GameManager.Instance.GameData.CH1AchievementData;
		}
		else if (this.m_Chapter == Chapters.TWO)
		{
			this.LoadBaconSoupCollected(GameManager.Instance.GameData.CH2AchievementData.BaconSoup);
			this.m_AchievementAssetKey = AchievementName.CANADIAN_BACON;
			this.m_AchievementDataVO = GameManager.Instance.GameData.CH2AchievementData;
		}
		else if (this.m_Chapter == Chapters.THREE)
		{
			this.LoadBaconSoupCollected(GameManager.Instance.GameData.CH3AchievementData.BaconSoup);
			this.m_AchievementAssetKey = AchievementName.BRING_HOME_THE_BACON;
			this.m_AchievementDataVO = GameManager.Instance.GameData.CH3AchievementData;
		}
		else if (this.m_Chapter == Chapters.FOUR)
		{
			this.LoadBaconSoupCollected(GameManager.Instance.GameData.CH4AchievementData.BaconSoup);
			this.m_AchievementAssetKey = AchievementName.JUST_LIKE_MOM_USED_TO_MAKE;
			this.m_AchievementDataVO = GameManager.Instance.GameData.CH4AchievementData;
		}
		else if (this.m_Chapter == Chapters.FIVE)
		{
			this.LoadBaconSoupCollected(GameManager.Instance.GameData.CH5AchievementData.BaconSoup);
			this.m_AchievementAssetKey = AchievementName.NO_NEED_FOR_A_SPOON;
			this.m_AchievementDataVO = GameManager.Instance.GameData.CH5AchievementData;
		}
		for (int i = 0; i < this.m_BaconSoups.Count; i++)
		{
			this.m_BaconSoups[i].OnInteracted += this.HandleCannedSoupOnInteracted;
		}
	}

	// Token: 0x0600102E RID: 4142 RVA: 0x0005D410 File Offset: 0x0005B610
	private void HandleCannedSoupOnInteracted(object sender, EventArgs e)
	{
		CannedSoupEdible cannedSoupEdible = (CannedSoupEdible)sender;
		cannedSoupEdible.OnInteracted -= this.HandleCannedSoupOnInteracted;
		int id = cannedSoupEdible.GetID();
		if (this.m_BaconSoups.Contains(cannedSoupEdible))
		{
			this.m_BaconSoups.Remove(cannedSoupEdible);
			this.m_AchievementDataVO.BaconSoup.Add(id);
		}
		if (this.m_BaconSoups.Count <= 0)
		{
			GameManager.Instance.AchievementManager.SetAchievement(this.m_AchievementAssetKey);
			this.CheckAllBaconSoupAchievements();
			base.Dispose();
		}
	}

	// Token: 0x0600102F RID: 4143 RVA: 0x0005D498 File Offset: 0x0005B698
	private void CheckAllBaconSoupAchievements()
	{
		if (GameManager.Instance.AchievementManager.GetAchievement(AchievementName.A_TASTE_OF_HOME) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.CANADIAN_BACON) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.BRING_HOME_THE_BACON) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.JUST_LIKE_MOM_USED_TO_MAKE) && GameManager.Instance.AchievementManager.GetAchievement(AchievementName.NO_NEED_FOR_A_SPOON))
		{
			GameManager.Instance.AchievementManager.SetAchievement(AchievementName.MASTER_OF_BACON);
		}
	}

	// Token: 0x06001030 RID: 4144 RVA: 0x0005D514 File Offset: 0x0005B714
	public void LoadBaconSoupCollected(List<int> _BaconSoupIDsCollected)
	{
		if (!GameManager.Instance.AchievementManager.GetAchievement(this.m_AchievementAssetKey))
		{
			for (int i = this.m_BaconSoups.Count - 1; i > -1; i--)
			{
				CannedSoupEdible cannedSoupEdible = this.m_BaconSoups[i];
				if (_BaconSoupIDsCollected.Contains(cannedSoupEdible.GetID()))
				{
					cannedSoupEdible.Dispose();
					this.m_BaconSoups.RemoveAt(i);
				}
			}
		}
	}

	// Token: 0x06001031 RID: 4145 RVA: 0x0005D57D File Offset: 0x0005B77D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000D9D RID: 3485
	[Header("Chapter")]
	[SerializeField]
	private Chapters m_Chapter;

	// Token: 0x04000D9E RID: 3486
	[Header("Bacon Soups")]
	[SerializeField]
	private List<CannedSoupEdible> m_BaconSoups;

	// Token: 0x04000D9F RID: 3487
	private AchievementName m_AchievementAssetKey;

	// Token: 0x04000DA0 RID: 3488
	private AchievementSaveData m_AchievementDataVO;
}
