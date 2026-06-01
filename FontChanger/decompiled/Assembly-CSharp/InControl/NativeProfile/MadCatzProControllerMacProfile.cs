using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000417 RID: 1047
	public class MadCatzProControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002589 RID: 9609 RVA: 0x000E008C File Offset: 0x000DE28C
		public MadCatzProControllerMacProfile()
		{
			base.Name = "Mad Catz Pro Controller";
			base.Meta = "Mad Catz Pro Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)18214)
				}
			};
		}
	}
}
