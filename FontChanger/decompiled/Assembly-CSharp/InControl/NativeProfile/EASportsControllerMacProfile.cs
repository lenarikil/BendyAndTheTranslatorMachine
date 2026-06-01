using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E0 RID: 992
	public class EASportsControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002552 RID: 9554 RVA: 0x000DE918 File Offset: 0x000DCB18
		public EASportsControllerMacProfile()
		{
			base.Name = "EA Sports Controller";
			base.Meta = "EA Sports Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)305)
				}
			};
		}
	}
}
