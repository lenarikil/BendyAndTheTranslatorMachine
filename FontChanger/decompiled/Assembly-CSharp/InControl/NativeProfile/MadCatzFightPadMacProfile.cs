using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040D RID: 1037
	public class MadCatzFightPadMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257F RID: 9599 RVA: 0x000DFCCC File Offset: 0x000DDECC
		public MadCatzFightPadMacProfile()
		{
			base.Name = "Mad Catz FightPad";
			base.Meta = "Mad Catz FightPad on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61486)
				}
			};
		}
	}
}
