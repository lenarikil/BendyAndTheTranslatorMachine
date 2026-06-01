using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000412 RID: 1042
	public class MadCatzMicroConControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002584 RID: 9604 RVA: 0x000DFEAC File Offset: 0x000DE0AC
		public MadCatzMicroConControllerMacProfile()
		{
			base.Name = "Mad Catz MicroCon Controller";
			base.Meta = "Mad Catz MicroCon Controller on Mac";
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
