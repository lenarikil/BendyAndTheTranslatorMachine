using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003EC RID: 1004
	public class HoriHoriRealArcadeProIVMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255E RID: 9566 RVA: 0x000DEF84 File Offset: 0x000DD184
		public HoriHoriRealArcadeProIVMacProfile()
		{
			base.Name = "Hori Hori Real Arcade Pro IV";
			base.Meta = "Hori Hori Real Arcade Pro IV on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)140)
				}
			};
		}
	}
}
