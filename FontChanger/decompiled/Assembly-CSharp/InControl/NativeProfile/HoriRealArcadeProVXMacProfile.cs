using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F7 RID: 1015
	public class HoriRealArcadeProVXMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002569 RID: 9577 RVA: 0x000DF3C0 File Offset: 0x000DD5C0
		public HoriRealArcadeProVXMacProfile()
		{
			base.Name = "Hori Real Arcade Pro VX";
			base.Meta = "Hori Real Arcade Pro VX on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)27)
				}
			};
		}
	}
}
