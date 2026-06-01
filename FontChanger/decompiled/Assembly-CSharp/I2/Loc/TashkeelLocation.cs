using System;

namespace I2.Loc
{
	// Token: 0x020004CA RID: 1226
	internal class TashkeelLocation
	{
		// Token: 0x0600280E RID: 10254 RVA: 0x000FC3BC File Offset: 0x000FA5BC
		public TashkeelLocation(char tashkeel, int position)
		{
			this.tashkeel = tashkeel;
			this.position = position;
		}

		// Token: 0x04001FEA RID: 8170
		public char tashkeel;

		// Token: 0x04001FEB RID: 8171
		public int position;
	}
}
