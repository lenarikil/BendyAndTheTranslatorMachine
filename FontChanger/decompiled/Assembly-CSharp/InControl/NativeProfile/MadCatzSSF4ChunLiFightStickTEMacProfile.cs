using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041D RID: 1053
	public class MadCatzSSF4ChunLiFightStickTEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258F RID: 9615 RVA: 0x000E02CC File Offset: 0x000DE4CC
		public MadCatzSSF4ChunLiFightStickTEMacProfile()
		{
			base.Name = "Mad Catz SSF4 Chun-Li Fight Stick TE";
			base.Meta = "Mad Catz SSF4 Chun-Li Fight Stick TE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61501)
				}
			};
		}
	}
}
