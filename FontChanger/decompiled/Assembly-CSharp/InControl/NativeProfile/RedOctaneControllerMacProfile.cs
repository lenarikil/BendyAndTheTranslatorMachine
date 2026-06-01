using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000442 RID: 1090
	public class RedOctaneControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B4 RID: 9652 RVA: 0x000E174C File Offset: 0x000DF94C
		public RedOctaneControllerMacProfile()
		{
			base.Name = "Red Octane Controller";
			base.Meta = "Red Octane Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5168),
					ProductID = new ushort?((ushort)63489)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5168),
					ProductID = new ushort?((ushort)672)
				}
			};
		}
	}
}
