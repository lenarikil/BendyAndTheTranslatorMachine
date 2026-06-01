using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F4 RID: 1012
	public class HoriRealArcadeProIVMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002566 RID: 9574 RVA: 0x000DF278 File Offset: 0x000DD478
		public HoriRealArcadeProIVMacProfile()
		{
			base.Name = "Hori Real Arcade Pro IV";
			base.Meta = "Hori Real Arcade Pro IV on Mac";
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
