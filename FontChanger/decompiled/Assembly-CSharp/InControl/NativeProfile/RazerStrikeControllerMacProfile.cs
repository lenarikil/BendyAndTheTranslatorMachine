using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043F RID: 1087
	public class RazerStrikeControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B1 RID: 9649 RVA: 0x000E1630 File Offset: 0x000DF830
		public RazerStrikeControllerMacProfile()
		{
			base.Name = "Razer Strike Controller";
			base.Meta = "Razer Strike Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5769),
					ProductID = new ushort?((ushort)1)
				}
			};
		}
	}
}
