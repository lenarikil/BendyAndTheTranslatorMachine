using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F5 RID: 1013
	public class HoriRealArcadeProVHayabusaMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002567 RID: 9575 RVA: 0x000DF2D8 File Offset: 0x000DD4D8
		public HoriRealArcadeProVHayabusaMacProfile()
		{
			base.Name = "Hori Real Arcade Pro V Hayabusa";
			base.Meta = "Hori Real Arcade Pro V Hayabusa on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)216)
				}
			};
		}
	}
}
