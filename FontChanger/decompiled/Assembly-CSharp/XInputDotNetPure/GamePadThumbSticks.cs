using System;
using UnityEngine;

namespace XInputDotNetPure
{
	// Token: 0x020002DD RID: 733
	public struct GamePadThumbSticks
	{
		// Token: 0x06001FC5 RID: 8133 RVA: 0x000B2FFD File Offset: 0x000B11FD
		internal GamePadThumbSticks(GamePadThumbSticks.StickValue left, GamePadThumbSticks.StickValue right)
		{
			this.left = left;
			this.right = right;
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x000B300D File Offset: 0x000B120D
		public GamePadThumbSticks.StickValue Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x000B3015 File Offset: 0x000B1215
		public GamePadThumbSticks.StickValue Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x04001AD3 RID: 6867
		private GamePadThumbSticks.StickValue left;

		// Token: 0x04001AD4 RID: 6868
		private GamePadThumbSticks.StickValue right;

		// Token: 0x02000615 RID: 1557
		public struct StickValue
		{
			// Token: 0x06002C88 RID: 11400 RVA: 0x0010886E File Offset: 0x00106A6E
			internal StickValue(float x, float y)
			{
				this.vector = new Vector2(x, y);
			}

			// Token: 0x170004D5 RID: 1237
			// (get) Token: 0x06002C89 RID: 11401 RVA: 0x0010887D File Offset: 0x00106A7D
			public float X
			{
				get
				{
					return this.vector.x;
				}
			}

			// Token: 0x170004D6 RID: 1238
			// (get) Token: 0x06002C8A RID: 11402 RVA: 0x0010888A File Offset: 0x00106A8A
			public float Y
			{
				get
				{
					return this.vector.y;
				}
			}

			// Token: 0x170004D7 RID: 1239
			// (get) Token: 0x06002C8B RID: 11403 RVA: 0x00108897 File Offset: 0x00106A97
			public Vector2 Vector
			{
				get
				{
					return this.vector;
				}
			}

			// Token: 0x0400312D RID: 12589
			private Vector2 vector;
		}
	}
}
