using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F8 RID: 1016
	public class HoriRealArcadeProVXSAMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600256A RID: 9578 RVA: 0x000DF41C File Offset: 0x000DD61C
		public HoriRealArcadeProVXSAMacProfile()
		{
			base.Name = "Hori Real Arcade Pro VX SA";
			base.Meta = "Hori Real Arcade Pro VX SA on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62722)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21761)
				}
			};
		}
	}
}
