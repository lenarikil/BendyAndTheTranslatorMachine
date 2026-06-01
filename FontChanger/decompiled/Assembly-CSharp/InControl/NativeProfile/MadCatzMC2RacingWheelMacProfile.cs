using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000411 RID: 1041
	public class MadCatzMC2RacingWheelMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002583 RID: 9603 RVA: 0x000DFE4C File Offset: 0x000DE04C
		public MadCatzMC2RacingWheelMacProfile()
		{
			base.Name = "MadCatz MC2 Racing Wheel";
			base.Meta = "MadCatz MC2 Racing Wheel on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61472)
				}
			};
		}
	}
}
