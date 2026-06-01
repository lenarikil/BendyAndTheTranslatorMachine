using System;

namespace XInputDotNetPure
{
	// Token: 0x020002DE RID: 734
	public struct GamePadTriggers
	{
		// Token: 0x06001FC8 RID: 8136 RVA: 0x000B301D File Offset: 0x000B121D
		internal GamePadTriggers(float left, float right)
		{
			this.left = left;
			this.right = right;
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000B302D File Offset: 0x000B122D
		public float Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x000B3035 File Offset: 0x000B1235
		public float Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x04001AD5 RID: 6869
		private float left;

		// Token: 0x04001AD6 RID: 6870
		private float right;
	}
}
