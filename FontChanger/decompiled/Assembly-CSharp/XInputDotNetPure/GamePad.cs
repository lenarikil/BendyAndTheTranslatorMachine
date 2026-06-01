using System;
using System.Runtime.InteropServices;

namespace XInputDotNetPure
{
	// Token: 0x020002E1 RID: 737
	public class GamePad
	{
		// Token: 0x06001FD2 RID: 8146 RVA: 0x000B32C4 File Offset: 0x000B14C4
		public static GamePadState GetState(PlayerIndex playerIndex)
		{
			IntPtr intPtr = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(GamePadState.RawState)));
			int num = (int)Imports.XInputGamePadGetState((uint)playerIndex, intPtr);
			GamePadState.RawState rawState = (GamePadState.RawState)Marshal.PtrToStructure(intPtr, typeof(GamePadState.RawState));
			return new GamePadState(num == 0, rawState);
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000B330C File Offset: 0x000B150C
		public static void SetVibration(PlayerIndex playerIndex, float leftMotor, float rightMotor)
		{
			Imports.XInputGamePadSetState((uint)playerIndex, leftMotor, rightMotor);
		}
	}
}
