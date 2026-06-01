using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000440 RID: 1088
	public class RazerWildcatControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B2 RID: 9650 RVA: 0x000E168C File Offset: 0x000DF88C
		public RazerWildcatControllerMacProfile()
		{
			base.Name = "Razer Wildcat Controller";
			base.Meta = "Razer Wildcat Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5426),
					ProductID = new ushort?((ushort)2563)
				}
			};
		}
	}
}
