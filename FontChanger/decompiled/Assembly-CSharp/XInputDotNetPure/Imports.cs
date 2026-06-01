using System;
using System.Runtime.InteropServices;

namespace XInputDotNetPure
{
	// Token: 0x020002D9 RID: 729
	internal class Imports
	{
		// Token: 0x06001FAE RID: 8110
		[DllImport("XInputInterface32", EntryPoint = "XInputGamePadGetState")]
		public static extern uint XInputGamePadGetState32(uint playerIndex, IntPtr state);

		// Token: 0x06001FAF RID: 8111
		[DllImport("XInputInterface32", EntryPoint = "XInputGamePadSetState")]
		public static extern void XInputGamePadSetState32(uint playerIndex, float leftMotor, float rightMotor);

		// Token: 0x06001FB0 RID: 8112
		[DllImport("XInputInterface64", EntryPoint = "XInputGamePadGetState")]
		public static extern uint XInputGamePadGetState64(uint playerIndex, IntPtr state);

		// Token: 0x06001FB1 RID: 8113
		[DllImport("XInputInterface64", EntryPoint = "XInputGamePadSetState")]
		public static extern void XInputGamePadSetState64(uint playerIndex, float leftMotor, float rightMotor);

		// Token: 0x06001FB2 RID: 8114 RVA: 0x000B2ED8 File Offset: 0x000B10D8
		public static uint XInputGamePadGetState(uint playerIndex, IntPtr state)
		{
			if (IntPtr.Size == 4)
			{
				return Imports.XInputGamePadGetState32(playerIndex, state);
			}
			return Imports.XInputGamePadGetState64(playerIndex, state);
		}

		// Token: 0x06001FB3 RID: 8115 RVA: 0x000B2EF1 File Offset: 0x000B10F1
		public static void XInputGamePadSetState(uint playerIndex, float leftMotor, float rightMotor)
		{
			if (IntPtr.Size == 4)
			{
				Imports.XInputGamePadSetState32(playerIndex, leftMotor, rightMotor);
				return;
			}
			Imports.XInputGamePadSetState64(playerIndex, leftMotor, rightMotor);
		}
	}
}
