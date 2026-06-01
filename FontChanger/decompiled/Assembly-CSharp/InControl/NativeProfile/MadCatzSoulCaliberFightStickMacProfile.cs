using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200041C RID: 1052
	public class MadCatzSoulCaliberFightStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258E RID: 9614 RVA: 0x000E026C File Offset: 0x000DE46C
		public MadCatzSoulCaliberFightStickMacProfile()
		{
			base.Name = "Mad Catz Soul Caliber Fight Stick";
			base.Meta = "Mad Catz Soul Caliber Fight Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61503)
				}
			};
		}
	}
}
