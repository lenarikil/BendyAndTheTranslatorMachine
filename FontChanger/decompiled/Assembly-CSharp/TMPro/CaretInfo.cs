using System;

namespace TMPro
{
	// Token: 0x020002BF RID: 703
	public struct CaretInfo
	{
		// Token: 0x06001E90 RID: 7824 RVA: 0x000AEB5B File Offset: 0x000ACD5B
		public CaretInfo(int index, CaretPosition position)
		{
			this.index = index;
			this.position = position;
		}

		// Token: 0x04001A3E RID: 6718
		public int index;

		// Token: 0x04001A3F RID: 6719
		public CaretPosition position;
	}
}
