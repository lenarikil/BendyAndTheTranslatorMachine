using System;

namespace InControl
{
	// Token: 0x020003C1 RID: 961
	[AutoDiscover]
	public class XTR55_G2_MacUnityProfile : UnityInputDeviceProfile
	{
		// Token: 0x06002478 RID: 9336 RVA: 0x000D9DF8 File Offset: 0x000D7FF8
		public XTR55_G2_MacUnityProfile()
		{
			base.Name = "SAILI Simulator XTR5.5 G2 FMS Controller";
			base.Meta = "SAILI Simulator XTR5.5 G2 FMS Controller on OS X";
			base.DeviceClass = InputDeviceClass.Controller;
			base.IncludePlatforms = new string[] { "OS X" };
			this.JoystickNames = new string[] { "              SAILI Simulator --- XTR5.5+G2+FMS Controller" };
		}
	}
}
