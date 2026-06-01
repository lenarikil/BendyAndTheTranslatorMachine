using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044A RID: 1098
	public class ThrustMasterFerrari430RacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025BC RID: 9660 RVA: 0x000E1AF0 File Offset: 0x000DFCF0
		public ThrustMasterFerrari430RacingWheelMacProfile()
		{
			base.Name = "ThrustMaster Ferrari 430 Racing Wheel";
			base.Meta = "ThrustMaster Ferrari 430 Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1103),
					ProductID = new ushort?((ushort)46683)
				}
			};
		}
	}
}
