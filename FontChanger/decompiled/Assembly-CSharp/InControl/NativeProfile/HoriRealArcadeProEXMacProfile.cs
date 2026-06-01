using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F0 RID: 1008
	public class HoriRealArcadeProEXMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002562 RID: 9570 RVA: 0x000DF100 File Offset: 0x000DD300
		public HoriRealArcadeProEXMacProfile()
		{
			base.Name = "Hori Real Arcade Pro EX";
			base.Meta = "Hori Real Arcade Pro EX on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62724)
				}
			};
		}
	}
}
