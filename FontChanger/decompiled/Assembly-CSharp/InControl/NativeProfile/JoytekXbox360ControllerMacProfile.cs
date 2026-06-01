using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FE RID: 1022
	public class JoytekXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002570 RID: 9584 RVA: 0x000DF684 File Offset: 0x000DD884
		public JoytekXbox360ControllerMacProfile()
		{
			base.Name = "Joytek Xbox 360 Controller";
			base.Meta = "Joytek Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5678),
					ProductID = new ushort?((ushort)48879)
				}
			};
		}
	}
}
