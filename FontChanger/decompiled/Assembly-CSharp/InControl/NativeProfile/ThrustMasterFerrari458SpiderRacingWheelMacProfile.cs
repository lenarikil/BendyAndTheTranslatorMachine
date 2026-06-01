using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200044C RID: 1100
	public class ThrustMasterFerrari458SpiderRacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025BE RID: 9662 RVA: 0x000E1BDC File Offset: 0x000DFDDC
		public ThrustMasterFerrari458SpiderRacingWheelMacProfile()
		{
			base.Name = "ThrustMaster Ferrari 458 Spider Racing Wheel";
			base.Meta = "ThrustMaster Ferrari 458 Spider Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1103),
					ProductID = new ushort?((ushort)46705)
				}
			};
		}
	}
}
