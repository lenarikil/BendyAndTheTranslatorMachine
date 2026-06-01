using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E5 RID: 997
	public class HoriControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002557 RID: 9559 RVA: 0x000DEB78 File Offset: 0x000DCD78
		public HoriControllerMacProfile()
		{
			base.Name = "Hori Controller";
			base.Meta = "Hori Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)103)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)256)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)21760)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)654)
				}
			};
		}
	}
}
