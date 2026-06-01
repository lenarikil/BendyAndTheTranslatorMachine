using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DB RID: 987
	public class BatarangControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600254D RID: 9549 RVA: 0x000DE738 File Offset: 0x000DC938
		public BatarangControllerMacProfile()
		{
			base.Name = "Batarang Controller";
			base.Meta = "Batarang Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5604),
					ProductID = new ushort?((ushort)16144)
				}
			};
		}
	}
}
