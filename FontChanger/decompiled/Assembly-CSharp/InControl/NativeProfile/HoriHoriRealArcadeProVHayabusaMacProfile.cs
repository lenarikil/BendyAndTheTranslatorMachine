using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003ED RID: 1005
	public class HoriHoriRealArcadeProVHayabusaMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255F RID: 9567 RVA: 0x000DEFE4 File Offset: 0x000DD1E4
		public HoriHoriRealArcadeProVHayabusaMacProfile()
		{
			base.Name = "Hori Hori Real Arcade Pro V Hayabusa";
			base.Meta = "Hori Hori Real Arcade Pro V Hayabusa on Mac";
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
