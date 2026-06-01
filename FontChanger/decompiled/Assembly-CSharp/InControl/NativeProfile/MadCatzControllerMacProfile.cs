using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040B RID: 1035
	public class MadCatzControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257D RID: 9597 RVA: 0x000DFB60 File Offset: 0x000DDD60
		public MadCatzControllerMacProfile()
		{
			base.Name = "Mad Catz Controller";
			base.Meta = "Mad Catz Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18198)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63746)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61642)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)672)
				}
			};
		}
	}
}
