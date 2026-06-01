using System;

namespace InControl
{
	// Token: 0x020003C2 RID: 962
	[AutoDiscover]
	public class XTR55_G2_WindowsUnityProfile : UnityInputDeviceProfile
	{
		// Token: 0x06002479 RID: 9337 RVA: 0x000D9E50 File Offset: 0x000D8050
		public XTR55_G2_WindowsUnityProfile()
		{
			base.Name = "SAILI Simulator XTR5.5 G2 FMS Controller";
			base.Meta = "SAILI Simulator XTR5.5 G2 FMS Controller on Windows";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "Windows" };
			this.JoystickNames = new string[] { "SAILI Simulator --- XTR5.5+G2+FMS Controller" };
		}
	}
}
