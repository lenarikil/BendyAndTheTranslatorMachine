using System;

namespace InControl
{
	// Token: 0x02000316 RID: 790
	public enum NativeDeviceDriverType : ushort
	{
		// Token: 0x04001D62 RID: 7522
		Unknown,
		// Token: 0x04001D63 RID: 7523
		HID,
		// Token: 0x04001D64 RID: 7524
		USB,
		// Token: 0x04001D65 RID: 7525
		Bluetooth,
		// Token: 0x04001D66 RID: 7526
		XInput,
		// Token: 0x04001D67 RID: 7527
		DirectInput,
		// Token: 0x04001D68 RID: 7528
		RawInput
	}
}
