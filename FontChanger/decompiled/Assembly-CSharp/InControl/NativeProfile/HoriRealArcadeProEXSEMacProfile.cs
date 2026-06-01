using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F2 RID: 1010
	public class HoriRealArcadeProEXSEMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002564 RID: 9572 RVA: 0x000DF1C0 File Offset: 0x000DD3C0
		public HoriRealArcadeProEXSEMacProfile()
		{
			base.Name = "Hori Real Arcade Pro EX SE";
			base.Meta = "Hori Real Arcade Pro EX SE on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)22)
				}
			};
		}
	}
}
