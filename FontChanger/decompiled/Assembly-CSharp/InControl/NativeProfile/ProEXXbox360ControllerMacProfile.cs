using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000438 RID: 1080
	public class ProEXXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025AA RID: 9642 RVA: 0x000E12E0 File Offset: 0x000DF4E0
		public ProEXXbox360ControllerMacProfile()
		{
			base.Name = "Pro EX Xbox 360 Controller";
			base.Meta = "Pro EX Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21258)
				}
			};
		}
	}
}
