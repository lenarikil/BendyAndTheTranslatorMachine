using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000448 RID: 1096
	public class RockCandyXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x060025BA RID: 9658 RVA: 0x000E19DC File Offset: 0x000DFBDC
		public RockCandyXboxOneControllerMacProfile()
		{
			base.Name = "Rock Candy Xbox One Controller";
			base.Meta = "Rock Candy Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)326)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)582)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)838)
				}
			};
		}
	}
}
