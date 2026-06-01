using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000450 RID: 1104
	public class Xbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025C2 RID: 9666 RVA: 0x000E1D84 File Offset: 0x000DFF84
		public Xbox360ControllerMacProfile()
		{
			base.Name = "Xbox 360 Controller";
			base.Meta = "Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)62721)
				}
			};
		}
	}
}
