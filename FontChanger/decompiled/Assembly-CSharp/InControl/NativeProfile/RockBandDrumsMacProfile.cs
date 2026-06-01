using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000443 RID: 1091
	public class RockBandDrumsMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B5 RID: 9653 RVA: 0x000E17D8 File Offset: 0x000DF9D8
		public RockBandDrumsMacProfile()
		{
			base.Name = "Rock Band Drums";
			base.Meta = "Rock Band Drums on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)3)
				}
			};
		}
	}
}
