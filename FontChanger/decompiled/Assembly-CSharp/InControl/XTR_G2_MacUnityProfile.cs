using System;

namespace InControl
{
	// Token: 0x020003C3 RID: 963
	[AutoDiscover]
	public class XTR_G2_MacUnityProfile : UnityInputDeviceProfile
	{
		// Token: 0x0600247A RID: 9338 RVA: 0x000D9EA8 File Offset: 0x000D80A8
		public XTR_G2_MacUnityProfile()
		{
			base.Name = "KMODEL Simulator XTR G2 FMS Controller";
			base.Meta = "KMODEL Simulator XTR G2 FMS Controller on OS X";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "OS X" };
			this.JoystickNames = new string[] { "FeiYing Model KMODEL Simulator - XTR+G2+FMS Controller" };
		}
	}
}
