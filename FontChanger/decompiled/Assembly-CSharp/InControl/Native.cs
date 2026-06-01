using System;
using System.Runtime.InteropServices;

namespace InControl
{
	// Token: 0x02000315 RID: 789
	internal static class Native
	{
		// Token: 0x060022A5 RID: 8869
		[DllImport("InControlNative", EntryPoint = "InControl_Init")]
		public static extern void Init(NativeInputOptions options);

		// Token: 0x060022A6 RID: 8870
		[DllImport("InControlNative", EntryPoint = "InControl_Stop")]
		public static extern void Stop();

		// Token: 0x060022A7 RID: 8871
		[DllImport("InControlNative", EntryPoint = "InControl_GetVersionInfo")]
		public static extern void GetVersionInfo(out NativeVersionInfo versionInfo);

		// Token: 0x060022A8 RID: 8872
		[DllImport("InControlNative", EntryPoint = "InControl_GetDeviceInfo")]
		public static extern bool GetDeviceInfo(uint handle, out NativeDeviceInfo deviceInfo);

		// Token: 0x060022A9 RID: 8873
		[DllImport("InControlNative", EntryPoint = "InControl_GetDeviceState")]
		public static extern bool GetDeviceState(uint handle, out IntPtr deviceState);

		// Token: 0x060022AA RID: 8874
		[DllImport("InControlNative", EntryPoint = "InControl_GetDeviceEvents")]
		public static extern int GetDeviceEvents(out IntPtr deviceEvents);

		// Token: 0x060022AB RID: 8875
		[DllImport("InControlNative", EntryPoint = "InControl_SetHapticState")]
		public static extern void SetHapticState(uint handle, byte motor0, byte motor1);

		// Token: 0x060022AC RID: 8876
		[DllImport("InControlNative", EntryPoint = "InControl_SetLightColor")]
		public static extern void SetLightColor(uint handle, byte red, byte green, byte blue);

		// Token: 0x060022AD RID: 8877
		[DllImport("InControlNative", EntryPoint = "InControl_SetLightFlash")]
		public static extern void SetLightFlash(uint handle, byte flashOnDuration, byte flashOffDuration);

		// Token: 0x04001D60 RID: 7520
		private const string LibraryName = "InControlNative";
	}
}
