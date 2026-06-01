using System;

namespace TMG.Data
{
	// Token: 0x020002CC RID: 716
	[Serializable]
	public class GameData
	{
		// Token: 0x04001A8B RID: 6795
		private const int SAVE_FILE_COUNT = 3;

		// Token: 0x04001A8C RID: 6796
		public SaveFileData[] SaveFiles = new SaveFileData[3];

		// Token: 0x04001A8D RID: 6797
		public SaveFileData CurrentSaveFile;

		// Token: 0x04001A8E RID: 6798
		public SaveFileData NoSaveFile;

		// Token: 0x04001A8F RID: 6799
		public AchievementSaveData CH1AchievementData = new AchievementSaveData();

		// Token: 0x04001A90 RID: 6800
		public AchievementSaveData CH2AchievementData = new AchievementSaveData();

		// Token: 0x04001A91 RID: 6801
		public AchievementSaveData CH3AchievementData = new AchievementSaveData();

		// Token: 0x04001A92 RID: 6802
		public AchievementSaveData CH4AchievementData = new AchievementSaveData();

		// Token: 0x04001A93 RID: 6803
		public AchievementSaveData CH5AchievementData = new AchievementSaveData();

		// Token: 0x04001A94 RID: 6804
		public int ContinueIndex;

		// Token: 0x04001A95 RID: 6805
		public bool HasChapter02;

		// Token: 0x04001A96 RID: 6806
		public bool HasChapter03;

		// Token: 0x04001A97 RID: 6807
		public bool HasChapter04;

		// Token: 0x04001A98 RID: 6808
		public bool HasChapter05;
	}
}
