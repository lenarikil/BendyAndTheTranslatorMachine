using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000449 RID: 1097
	public class SaitekXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025BB RID: 9659 RVA: 0x000E1A90 File Offset: 0x000DFC90
		public SaitekXbox360ControllerMacProfile()
		{
			base.Name = "Saitek Xbox 360 Controller";
			base.Meta = "Saitek Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)51970)
				}
			};
		}
	}
}
