using System;
using System.Collections.Generic;

// Token: 0x0200009B RID: 155
[Serializable]
public class CH3DataVO : ChapterDataVO
{
	// Token: 0x0600075A RID: 1882 RVA: 0x00030564 File Offset: 0x0002E764
	public CH3DataVO()
	{
		this.SetObject(ref this.GearTask, new int[] { 0, 1, 2 });
		this.SetObject(ref this.ThickInkTask, new int[] { 0, 1, 2 });
		this.SetObject(ref this.PowerCoreTask, new int[] { 0, 1, 2 });
		this.SetObject(ref this.CutoutTask, new int[]
		{
			0, 1, 2, 3, 4, 5, 6, 7, 8, 9,
			10, 11, 12, 13, 14, 15
		});
		this.SetObject(ref this.HeartTask, new int[] { 0, 1, 2, 3, 4 });
	}

	// Token: 0x0600075B RID: 1883 RVA: 0x000306C8 File Offset: 0x0002E8C8
	private void SetObject(ref ObjectiveIDDataVO data, params int[] ids)
	{
		List<ObjectDataVO> list = new List<ObjectDataVO>();
		for (int i = 0; i < ids.Length; i++)
		{
			list.Add(new ObjectDataVO
			{
				ID = i,
				IsComplete = false
			});
		}
		data.Object = list.ToArray();
	}

	// Token: 0x04000684 RID: 1668
	public int InternecionValue;

	// Token: 0x04000685 RID: 1669
	public int LiftFloor;

	// Token: 0x04000686 RID: 1670
	public List<int> SqueakyToys = new List<int>();

	// Token: 0x04000687 RID: 1671
	public int Toy;

	// Token: 0x04000688 RID: 1672
	public bool ChoseDevilsPath;

	// Token: 0x04000689 RID: 1673
	public bool HasTommyGun;

	// Token: 0x0400068A RID: 1674
	public bool HasBorisBone;

	// Token: 0x0400068B RID: 1675
	public bool IsSpeakeasyComplete;

	// Token: 0x0400068C RID: 1676
	public bool IsHenryUnlocked;

	// Token: 0x0400068D RID: 1677
	public bool UsedAxe;

	// Token: 0x0400068E RID: 1678
	public bool IsProjectionistKilled;

	// Token: 0x0400068F RID: 1679
	public ObjectiveSaveDataVO AccountingRoom = new ObjectiveSaveDataVO();

	// Token: 0x04000690 RID: 1680
	public ObjectiveSaveDataVO SafehouseObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000691 RID: 1681
	public ObjectiveSaveDataVO DarkHallwayObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000692 RID: 1682
	public ObjectiveSaveDataVO HeavenlyToysObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000693 RID: 1683
	public ObjectiveSaveDataVO AliceRevealObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000694 RID: 1684
	public ObjectiveSaveDataVO DecisionObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000695 RID: 1685
	public ObjectiveSaveDataVO BorisJumpscareObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000696 RID: 1686
	public ObjectiveSaveDataVO PosterPiperObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000697 RID: 1687
	public ObjectiveSaveDataVO EnterLiftObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000698 RID: 1688
	public ObjectiveSaveDataVO AliceLairObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000699 RID: 1689
	public ObjectiveSaveDataVO AliceTasksObjective = new ObjectiveSaveDataVO();

	// Token: 0x0400069A RID: 1690
	public ObjectiveIDDataVO GearTask = new ObjectiveIDDataVO();

	// Token: 0x0400069B RID: 1691
	public ObjectiveIDDataVO ThickInkTask = new ObjectiveIDDataVO();

	// Token: 0x0400069C RID: 1692
	public ObjectiveIDDataVO PowerCoreTask = new ObjectiveIDDataVO();

	// Token: 0x0400069D RID: 1693
	public ObjectiveIDDataVO CutoutTask = new ObjectiveIDDataVO();

	// Token: 0x0400069E RID: 1694
	public ObjectiveSaveDataVO ButcherGangTask = new ObjectiveSaveDataVO();

	// Token: 0x0400069F RID: 1695
	public ObjectiveIDDataVO HeartTask = new ObjectiveIDDataVO();
}
