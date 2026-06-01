using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E7 RID: 999
	public class HoriEX2ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002559 RID: 9561 RVA: 0x000DECB0 File Offset: 0x000DCEB0
		public HoriEX2ControllerMacProfile()
		{
			base.Name = "Hori EX2 Controller";
			base.Meta = "Hori EX2 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)13)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62721)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21760)
				}
			};
		}
	}
}
