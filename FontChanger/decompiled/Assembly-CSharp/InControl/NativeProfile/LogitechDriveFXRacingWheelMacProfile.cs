using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000402 RID: 1026
	public class LogitechDriveFXRacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002574 RID: 9588 RVA: 0x000DF800 File Offset: 0x000DDA00
		public LogitechDriveFXRacingWheelMacProfile()
		{
			base.Name = "Logitech DriveFX Racing Wheel";
			base.Meta = "Logitech DriveFX Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1133),
					ProductID = new ushort?((ushort)51875)
				}
			};
		}
	}
}
