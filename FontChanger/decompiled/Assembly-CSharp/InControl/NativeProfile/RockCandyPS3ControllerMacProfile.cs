using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000446 RID: 1094
	public class RockCandyPS3ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B8 RID: 9656 RVA: 0x000E18F0 File Offset: 0x000DFAF0
		public RockCandyPS3ControllerMacProfile()
		{
			base.Name = "Rock Candy PS3 Controller";
			base.Meta = "Rock Candy PS3 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)286)
				}
			};
		}
	}
}
