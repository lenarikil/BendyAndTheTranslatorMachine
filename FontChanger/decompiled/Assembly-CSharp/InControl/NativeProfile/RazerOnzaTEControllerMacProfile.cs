using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043D RID: 1085
	public class RazerOnzaTEControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025AF RID: 9647 RVA: 0x000E1518 File Offset: 0x000DF718
		public RazerOnzaTEControllerMacProfile()
		{
			base.Name = "Razer Onza TE Controller";
			base.Meta = "Razer Onza TE Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)64768)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5769),
					ProductID = new ushort?((ushort)64768)
				}
			};
		}
	}
}
