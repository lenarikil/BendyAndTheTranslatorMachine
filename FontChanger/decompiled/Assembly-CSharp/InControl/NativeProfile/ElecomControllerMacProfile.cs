using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E1 RID: 993
	public class ElecomControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002553 RID: 9555 RVA: 0x000DE978 File Offset: 0x000DCB78
		public ElecomControllerMacProfile()
		{
			base.Name = "Elecom Controller";
			base.Meta = "Elecom Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1390),
					ProductID = new ushort?((ushort)8196)
				}
			};
		}
	}
}
