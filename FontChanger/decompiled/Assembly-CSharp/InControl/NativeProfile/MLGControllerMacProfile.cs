using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000426 RID: 1062
	public class MLGControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002598 RID: 9624 RVA: 0x000E0824 File Offset: 0x000DEA24
		public MLGControllerMacProfile()
		{
			base.Name = "MLG Controller";
			base.Meta = "MLG Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61475)
				}
			};
		}
	}
}
