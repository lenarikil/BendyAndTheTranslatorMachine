using System;

// Token: 0x020000C4 RID: 196
[Serializable]
public class CH4DataVO : ChapterDataVO
{
	// Token: 0x0400086D RID: 2157
	public bool HasPlunger;

	// Token: 0x0400086E RID: 2158
	public int[] InternecionValues = new int[] { 1, 2, 3, 4, 5, 6 };

	// Token: 0x0400086F RID: 2159
	public int[] InternecionBools = new int[6];

	// Token: 0x04000870 RID: 2160
	public ObjectiveSaveDataVO AccountingObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000871 RID: 2161
	public ObjectiveSaveDataVO BridgeMachineObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000872 RID: 2162
	public ObjectiveSaveDataVO LostOnesObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000873 RID: 2163
	public ObjectiveSaveDataVO VentObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000874 RID: 2164
	public ObjectiveSaveDataVO MapRoomObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000875 RID: 2165
	public ObjectiveSaveDataVO WarehouseObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000876 RID: 2166
	public ObjectiveSaveDataVO FairGamesObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000877 RID: 2167
	public ObjectiveSaveDataVO ResearchObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000878 RID: 2168
	public ObjectiveSaveDataVO RideStorageObjective = new ObjectiveSaveDataVO();

	// Token: 0x04000879 RID: 2169
	public ObjectiveSaveDataVO MaintenanceObjective = new ObjectiveSaveDataVO();

	// Token: 0x0400087A RID: 2170
	public ObjectiveSaveDataVO HauntedHouseObjective = new ObjectiveSaveDataVO();
}
