using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F3 RID: 1011
	public class HoriRealArcadeProHayabusaMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002565 RID: 9573 RVA: 0x000DF21C File Offset: 0x000DD41C
		public HoriRealArcadeProHayabusaMacProfile()
		{
			base.Name = "Hori Real Arcade Pro Hayabusa";
			base.Meta = "Hori Real Arcade Pro Hayabusa on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)99)
				}
			};
		}
	}
}
