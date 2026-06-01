using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044E RID: 1102
	public class TrustPredatorJoystickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025C0 RID: 9664 RVA: 0x000E1CC8 File Offset: 0x000DFEC8
		public TrustPredatorJoystickMacProfile()
		{
			base.Name = "Trust Predator Joystick";
			base.Meta = "Trust Predator Joystick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)2064),
					ProductID = new ushort?((ushort)3)
				}
			};
		}
	}
}
