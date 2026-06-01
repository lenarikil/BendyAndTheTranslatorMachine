using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DD RID: 989
	public class BigBenControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600254F RID: 9551 RVA: 0x000DE7F8 File Offset: 0x000DC9F8
		public BigBenControllerMacProfile()
		{
			base.Name = "Big Ben Controller";
			base.Meta = "Big Ben Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5227),
					ProductID = new ushort?((ushort)1537)
				}
			};
		}
	}
}
