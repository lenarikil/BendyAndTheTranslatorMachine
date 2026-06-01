using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DF RID: 991
	public class BrookPS2ConverterMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002551 RID: 9553 RVA: 0x000DE8B8 File Offset: 0x000DCAB8
		public BrookPS2ConverterMacProfile()
		{
			base.Name = "Brook PS2 Converter";
			base.Meta = "Brook PS2 Converter on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3090),
					ProductID = new ushort?((ushort)2289)
				}
			};
		}
	}
}
