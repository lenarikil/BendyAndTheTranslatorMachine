using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042D RID: 1069
	public class PDPTronControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600259F RID: 9631 RVA: 0x000E0C98 File Offset: 0x000DEE98
		public PDPTronControllerMacProfile()
		{
			base.Name = "PDP Tron Controller";
			base.Meta = "PDP Tron Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63747)
				}
			};
		}
	}
}
