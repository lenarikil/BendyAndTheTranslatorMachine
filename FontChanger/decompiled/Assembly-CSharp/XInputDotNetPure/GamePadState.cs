using System;

namespace XInputDotNetPure
{
	// Token: 0x020002DF RID: 735
	public struct GamePadState
	{
		// Token: 0x06001FCB RID: 8139 RVA: 0x000B3040 File Offset: 0x000B1240
		internal GamePadState(bool isConnected, GamePadState.RawState rawState)
		{
			this.isConnected = isConnected;
			if (!isConnected)
			{
				rawState.dwPacketNumber = 0U;
				rawState.Gamepad.dwButtons = 0;
				rawState.Gamepad.bLeftTrigger = 0;
				rawState.Gamepad.bRightTrigger = 0;
				rawState.Gamepad.sThumbLX = 0;
				rawState.Gamepad.sThumbLY = 0;
				rawState.Gamepad.sThumbRX = 0;
				rawState.Gamepad.sThumbRY = 0;
			}
			this.packetNumber = rawState.dwPacketNumber;
			this.buttons = new GamePadButtons(((rawState.Gamepad.dwButtons & 16) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 32) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 64) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 128) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 256) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 512) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 4096) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 8192) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 16384) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 32768) != 0) ? ButtonState.Pressed : ButtonState.Released);
			this.dPad = new GamePadDPad(((rawState.Gamepad.dwButtons & 1) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 2) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 4) != 0) ? ButtonState.Pressed : ButtonState.Released, ((rawState.Gamepad.dwButtons & 8) != 0) ? ButtonState.Pressed : ButtonState.Released);
			this.thumbSticks = new GamePadThumbSticks(new GamePadThumbSticks.StickValue((float)rawState.Gamepad.sThumbLX / 32767f, (float)rawState.Gamepad.sThumbLY / 32767f), new GamePadThumbSticks.StickValue((float)rawState.Gamepad.sThumbRX / 32767f, (float)rawState.Gamepad.sThumbRY / 32767f));
			this.triggers = new GamePadTriggers((float)rawState.Gamepad.bLeftTrigger / 255f, (float)rawState.Gamepad.bRightTrigger / 255f);
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x000B3291 File Offset: 0x000B1491
		public uint PacketNumber
		{
			get
			{
				return this.packetNumber;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x000B3299 File Offset: 0x000B1499
		public bool IsConnected
		{
			get
			{
				return this.isConnected;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x000B32A1 File Offset: 0x000B14A1
		public GamePadButtons Buttons
		{
			get
			{
				return this.buttons;
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000B32A9 File Offset: 0x000B14A9
		public GamePadDPad DPad
		{
			get
			{
				return this.dPad;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x000B32B1 File Offset: 0x000B14B1
		public GamePadTriggers Triggers
		{
			get
			{
				return this.triggers;
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x000B32B9 File Offset: 0x000B14B9
		public GamePadThumbSticks ThumbSticks
		{
			get
			{
				return this.thumbSticks;
			}
		}

		// Token: 0x04001AD7 RID: 6871
		private bool isConnected;

		// Token: 0x04001AD8 RID: 6872
		private uint packetNumber;

		// Token: 0x04001AD9 RID: 6873
		private GamePadButtons buttons;

		// Token: 0x04001ADA RID: 6874
		private GamePadDPad dPad;

		// Token: 0x04001ADB RID: 6875
		private GamePadThumbSticks thumbSticks;

		// Token: 0x04001ADC RID: 6876
		private GamePadTriggers triggers;

		// Token: 0x02000616 RID: 1558
		internal struct RawState
		{
			// Token: 0x0400312E RID: 12590
			public uint dwPacketNumber;

			// Token: 0x0400312F RID: 12591
			public GamePadState.RawState.GamePad Gamepad;

			// Token: 0x020006A4 RID: 1700
			public struct GamePad
			{
				// Token: 0x04003298 RID: 12952
				public ushort dwButtons;

				// Token: 0x04003299 RID: 12953
				public byte bLeftTrigger;

				// Token: 0x0400329A RID: 12954
				public byte bRightTrigger;

				// Token: 0x0400329B RID: 12955
				public short sThumbLX;

				// Token: 0x0400329C RID: 12956
				public short sThumbLY;

				// Token: 0x0400329D RID: 12957
				public short sThumbRX;

				// Token: 0x0400329E RID: 12958
				public short sThumbRY;
			}
		}

		// Token: 0x02000617 RID: 1559
		private enum ButtonsConstants
		{
			// Token: 0x04003131 RID: 12593
			DPadUp = 1,
			// Token: 0x04003132 RID: 12594
			DPadDown,
			// Token: 0x04003133 RID: 12595
			DPadLeft = 4,
			// Token: 0x04003134 RID: 12596
			DPadRight = 8,
			// Token: 0x04003135 RID: 12597
			Start = 16,
			// Token: 0x04003136 RID: 12598
			Back = 32,
			// Token: 0x04003137 RID: 12599
			LeftThumb = 64,
			// Token: 0x04003138 RID: 12600
			RightThumb = 128,
			// Token: 0x04003139 RID: 12601
			LeftShoulder = 256,
			// Token: 0x0400313A RID: 12602
			RightShoulder = 512,
			// Token: 0x0400313B RID: 12603
			A = 4096,
			// Token: 0x0400313C RID: 12604
			B = 8192,
			// Token: 0x0400313D RID: 12605
			X = 16384,
			// Token: 0x0400313E RID: 12606
			Y = 32768
		}
	}
}
