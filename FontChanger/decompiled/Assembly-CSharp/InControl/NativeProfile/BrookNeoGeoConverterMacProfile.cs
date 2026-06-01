using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DE RID: 990
	public class BrookNeoGeoConverterMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002550 RID: 9552 RVA: 0x000DE858 File Offset: 0x000DCA58
		public BrookNeoGeoConverterMacProfile()
		{
			base.Name = "Brook NeoGeo Converter";
			base.Meta = "Brook NeoGeo Converter on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3090),
					ProductID = new ushort?((ushort)2036)
				}
			};
		}
	}
}
