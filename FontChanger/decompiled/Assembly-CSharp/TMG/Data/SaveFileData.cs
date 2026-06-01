using System;

namespace TMG.Data
{
	// Token: 0x020002CD RID: 717
	[Serializable]
	public class SaveFileData
	{
		// Token: 0x06001F0B RID: 7947 RVA: 0x000B155E File Offset: 0x000AF75E
		public SaveFileData(int id)
		{
			this.ID = id;
		}

		// Token: 0x04001A99 RID: 6809
		public int ID;

		// Token: 0x04001A9A RID: 6810
		public int CurrentChapter;

		// Token: 0x04001A9B RID: 6811
		public bool HasDied;

		// Token: 0x04001A9C RID: 6812
		public float PlayTime;

		// Token: 0x04001A9D RID: 6813
		public bool IsNewGamePlus;

		// Token: 0x04001A9E RID: 6814
		public int CompleteCount;

		// Token: 0x04001A9F RID: 6815
		public int[] Internecions = new int[5];

		// Token: 0x04001AA0 RID: 6816
		public string Internecion = "";

		// Token: 0x04001AA1 RID: 6817
		public CH1DataVO CH1Data;

		// Token: 0x04001AA2 RID: 6818
		public CH2DataVO CH2Data;

		// Token: 0x04001AA3 RID: 6819
		public CH3DataVO CH3Data;

		// Token: 0x04001AA4 RID: 6820
		public CH4DataVO CH4Data;

		// Token: 0x04001AA5 RID: 6821
		public CH5DataVO CH5Data;
	}
}
