using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044B RID: 1099
	public class ThrustmasterFerrari458RacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025BD RID: 9661 RVA: 0x000E1B50 File Offset: 0x000DFD50
		public ThrustmasterFerrari458RacingWheelMacProfile()
		{
			base.Name = "Thrustmaster Ferrari 458 Racing Wheel";
			base.Meta = "Thrustmaster Ferrari 458 Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)23296)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)23299)
				}
			};
		}
	}
}
