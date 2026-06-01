using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003EE RID: 1006
	public class HoriPadEXTurboControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002560 RID: 9568 RVA: 0x000DF044 File Offset: 0x000DD244
		public HoriPadEXTurboControllerMacProfile()
		{
			base.Name = "Hori Pad EX Turbo Controller";
			base.Meta = "Hori Pad EX Turbo Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)12)
				}
			};
		}
	}
}
