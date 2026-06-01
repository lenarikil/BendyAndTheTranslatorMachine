using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F6 RID: 1014
	public class HoriRealArcadeProVKaiFightingStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002568 RID: 9576 RVA: 0x000DF338 File Offset: 0x000DD538
		public HoriRealArcadeProVKaiFightingStickMacProfile()
		{
			base.Name = "Hori Real Arcade Pro V Kai Fighting Stick";
			base.Meta = "Hori Real Arcade Pro V Kai Fighting Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21774)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)120)
				}
			};
		}
	}
}
