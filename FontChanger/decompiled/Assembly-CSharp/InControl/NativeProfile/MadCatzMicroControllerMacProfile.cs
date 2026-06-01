using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000413 RID: 1043
	public class MadCatzMicroControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002585 RID: 9605 RVA: 0x000DFF0C File Offset: 0x000DE10C
		public MadCatzMicroControllerMacProfile()
		{
			base.Name = "Mad Catz Micro Controller";
			base.Meta = "Mad Catz Micro Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18230)
				}
			};
		}
	}
}
