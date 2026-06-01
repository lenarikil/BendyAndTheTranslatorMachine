using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000404 RID: 1028
	public class LogitechF510ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002576 RID: 9590 RVA: 0x000DF8C0 File Offset: 0x000DDAC0
		public LogitechF510ControllerMacProfile()
		{
			base.Name = "Logitech F510 Controller";
			base.Meta = "Logitech F510 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)49694)
				}
			};
		}
	}
}
