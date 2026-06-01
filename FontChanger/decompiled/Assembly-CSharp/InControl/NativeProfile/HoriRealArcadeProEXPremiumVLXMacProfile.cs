using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F1 RID: 1009
	public class HoriRealArcadeProEXPremiumVLXMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002563 RID: 9571 RVA: 0x000DF160 File Offset: 0x000DD360
		public HoriRealArcadeProEXPremiumVLXMacProfile()
		{
			base.Name = "Hori Real Arcade Pro EX Premium VLX";
			base.Meta = "Hori Real Arcade Pro EX Premium VLX on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62726)
				}
			};
		}
	}
}
