using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040C RID: 1036
	public class MadCatzFightPadControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257E RID: 9598 RVA: 0x000DFC40 File Offset: 0x000DDE40
		public MadCatzFightPadControllerMacProfile()
		{
			base.Name = "Mad Catz FightPad Controller";
			base.Meta = "Mad Catz FightPad Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61480)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18216)
				}
			};
		}
	}
}
