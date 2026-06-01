using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200040A RID: 1034
	public class MadCatzCODControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600257C RID: 9596 RVA: 0x000DFB00 File Offset: 0x000DDD00
		public MadCatzCODControllerMacProfile()
		{
			base.Name = "Mad Catz COD Controller";
			base.Meta = "Mad Catz COD Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)61477)
				}
			};
		}
	}
}
