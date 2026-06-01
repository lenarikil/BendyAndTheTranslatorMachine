using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000418 RID: 1048
	public class MadCatzSaitekAV8R02MacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600258A RID: 9610 RVA: 0x000E00EC File Offset: 0x000DE2EC
		public MadCatzSaitekAV8R02MacProfile()
		{
			base.Name = "Mad Catz Saitek AV8R02";
			base.Meta = "Mad Catz Saitek AV8R02 on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1848),
					ProductID = new ushort?((ushort)52009)
				}
			};
		}
	}
}
