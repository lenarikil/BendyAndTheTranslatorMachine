using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000405 RID: 1029
	public class LogitechF710ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002577 RID: 9591 RVA: 0x000DF920 File Offset: 0x000DDB20
		public LogitechF710ControllerMacProfile()
		{
			base.Name = "Logitech F710 Controller";
			base.Meta = "Logitech F710 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)49695)
				}
			};
		}
	}
}
