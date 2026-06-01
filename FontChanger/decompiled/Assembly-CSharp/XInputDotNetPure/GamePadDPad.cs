using System;

namespace XInputDotNetPure
{
	// Token: 0x020002DC RID: 732
	public struct GamePadDPad
	{
		// Token: 0x06001FC0 RID: 8128 RVA: 0x000B2FBE File Offset: 0x000B11BE
		internal GamePadDPad(ButtonState up, ButtonState down, ButtonState left, ButtonState right)
		{
			this.up = up;
			this.down = down;
			this.left = left;
			this.right = right;
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x000B2FDD File Offset: 0x000B11DD
		public ButtonState Up
		{
			get
			{
				return this.up;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06001FC2 RID: 8130 RVA: 0x000B2FE5 File Offset: 0x000B11E5
		public ButtonState Down
		{
			get
			{
				return this.down;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x000B2FED File Offset: 0x000B11ED
		public ButtonState Left
		{
			get
			{
				return this.left;
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001FC4 RID: 8132 RVA: 0x000B2FF5 File Offset: 0x000B11F5
		public ButtonState Right
		{
			get
			{
				return this.right;
			}
		}

		// Token: 0x04001ACF RID: 6863
		private ButtonState up;

		// Token: 0x04001AD0 RID: 6864
		private ButtonState down;

		// Token: 0x04001AD1 RID: 6865
		private ButtonState left;

		// Token: 0x04001AD2 RID: 6866
		private ButtonState right;
	}
}
