using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043C RID: 1084
	public class RazerOnzaControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025AE RID: 9646 RVA: 0x000E148C File Offset: 0x000DF68C
		public RazerOnzaControllerMacProfile()
		{
			base.Name = "Razer Onza Controller";
			base.Meta = "Razer Onza Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)64769)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5769),
					ProductID = new ushort?((ushort)64769)
				}
			};
		}
	}
}
