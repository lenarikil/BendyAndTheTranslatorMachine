using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042F RID: 1071
	public class PDPXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A1 RID: 9633 RVA: 0x000E0D58 File Offset: 0x000DEF58
		public PDPXbox360ControllerMacProfile()
		{
			base.Name = "PDP Xbox 360 Controller";
			base.Meta = "PDP Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)1281)
				}
			};
		}
	}
}
