using System;

namespace InControl
{
	// Token: 0x020003C4 RID: 964
	[AutoDiscover]
	public class XTR_G2_WindowsUnityProfile : UnityInputDeviceProfile
	{
		// Token: 0x0600247B RID: 9339 RVA: 0x000D9F00 File Offset: 0x000D8100
		public XTR_G2_WindowsUnityProfile()
		{
			base.Name = "KMODEL Simulator XTR G2 FMS Controller";
			base.Meta = "KMODEL Simulator XTR G2 FMS Controller on Windows";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "Windows" };
			this.JoystickNames = new string[] { "KMODEL Simulator - XTR+G2+FMS Controller" };
		}
	}
}
