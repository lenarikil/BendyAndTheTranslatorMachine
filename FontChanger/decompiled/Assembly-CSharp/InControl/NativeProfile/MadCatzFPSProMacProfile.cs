using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000410 RID: 1040
	public class MadCatzFPSProMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002582 RID: 9602 RVA: 0x000DFDEC File Offset: 0x000DDFEC
		public MadCatzFPSProMacProfile()
		{
			base.Name = "Mad Catz FPS Pro";
			base.Meta = "Mad Catz FPS Pro on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61479)
				}
			};
		}
	}
}
