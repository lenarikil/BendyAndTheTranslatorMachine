using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000406 RID: 1030
	public class LogitechG920RacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002578 RID: 9592 RVA: 0x000DF980 File Offset: 0x000DDB80
		public LogitechG920RacingWheelMacProfile()
		{
			base.Name = "Logitech G920 Racing Wheel";
			base.Meta = "Logitech G920 Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)49761)
				}
			};
		}
	}
}
