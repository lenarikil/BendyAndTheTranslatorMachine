using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000403 RID: 1027
	public class LogitechF310ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002575 RID: 9589 RVA: 0x000DF860 File Offset: 0x000DDA60
		public LogitechF310ControllerMacProfile()
		{
			base.Name = "Logitech F310 Controller";
			base.Meta = "Logitech F310 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)49693)
				}
			};
		}
	}
}
