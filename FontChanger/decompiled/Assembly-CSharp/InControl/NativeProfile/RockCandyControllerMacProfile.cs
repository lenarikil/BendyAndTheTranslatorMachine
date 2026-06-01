using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000445 RID: 1093
	public class RockCandyControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B7 RID: 9655 RVA: 0x000E1890 File Offset: 0x000DFA90
		public RockCandyControllerMacProfile()
		{
			base.Name = "Rock Candy Controller";
			base.Meta = "Rock Candy Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)287)
				}
			};
		}
	}
}
