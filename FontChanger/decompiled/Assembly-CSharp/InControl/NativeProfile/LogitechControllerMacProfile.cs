using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000401 RID: 1025
	public class LogitechControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002573 RID: 9587 RVA: 0x000DF7A0 File Offset: 0x000DD9A0
		public LogitechControllerMacProfile()
		{
			base.Name = "Logitech Controller";
			base.Meta = "Logitech Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)62209)
				}
			};
		}
	}
}
