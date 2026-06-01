using System;

namespace XInputDotNetPure
{
	// Token: 0x020002DB RID: 731
	public struct GamePadButtons
	{
		// Token: 0x06001FB5 RID: 8117 RVA: 0x000B2F14 File Offset: 0x000B1114
		internal GamePadButtons(ButtonState start, ButtonState back, ButtonState leftStick, ButtonState rightStick, ButtonState leftShoulder, ButtonState rightShoulder, ButtonState a, ButtonState b, ButtonState x, ButtonState y)
		{
			this.start = start;
			this.back = back;
			this.leftStick = leftStick;
			this.rightStick = rightStick;
			this.leftShoulder = leftShoulder;
			this.rightShoulder = rightShoulder;
			this.a = a;
			this.b = b;
			this.x = x;
			this.y = y;
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06001FB6 RID: 8118 RVA: 0x000B2F6E File Offset: 0x000B116E
		public ButtonState Start
		{
			get
			{
				return this.start;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06001FB7 RID: 8119 RVA: 0x000B2F76 File Offset: 0x000B1176
		public ButtonState Back
		{
			get
			{
				return this.back;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06001FB8 RID: 8120 RVA: 0x000B2F7E File Offset: 0x000B117E
		public ButtonState LeftStick
		{
			get
			{
				return this.leftStick;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x000B2F86 File Offset: 0x000B1186
		public ButtonState RightStick
		{
			get
			{
				return this.rightStick;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x000B2F8E File Offset: 0x000B118E
		public ButtonState LeftShoulder
		{
			get
			{
				return this.leftShoulder;
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06001FBB RID: 8123 RVA: 0x000B2F96 File Offset: 0x000B1196
		public ButtonState RightShoulder
		{
			get
			{
				return this.rightShoulder;
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06001FBC RID: 8124 RVA: 0x000B2F9E File Offset: 0x000B119E
		public ButtonState A
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06001FBD RID: 8125 RVA: 0x000B2FA6 File Offset: 0x000B11A6
		public ButtonState B
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x000B2FAE File Offset: 0x000B11AE
		public ButtonState X
		{
			get
			{
				return this.x;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001FBF RID: 8127 RVA: 0x000B2FB6 File Offset: 0x000B11B6
		public ButtonState Y
		{
			get
			{
				return this.y;
			}
		}

		// Token: 0x04001AC5 RID: 6853
		private ButtonState start;

		// Token: 0x04001AC6 RID: 6854
		private ButtonState back;

		// Token: 0x04001AC7 RID: 6855
		private ButtonState leftStick;

		// Token: 0x04001AC8 RID: 6856
		private ButtonState rightStick;

		// Token: 0x04001AC9 RID: 6857
		private ButtonState leftShoulder;

		// Token: 0x04001ACA RID: 6858
		private ButtonState rightShoulder;

		// Token: 0x04001ACB RID: 6859
		private ButtonState a;

		// Token: 0x04001ACC RID: 6860
		private ButtonState b;

		// Token: 0x04001ACD RID: 6861
		private ButtonState x;

		// Token: 0x04001ACE RID: 6862
		private ButtonState y;
	}
}
