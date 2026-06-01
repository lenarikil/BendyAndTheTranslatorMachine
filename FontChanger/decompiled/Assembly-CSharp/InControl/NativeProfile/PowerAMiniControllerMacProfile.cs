using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000434 RID: 1076
	public class PowerAMiniControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A6 RID: 9638 RVA: 0x000E110C File Offset: 0x000DF30C
		public PowerAMiniControllerMacProfile()
		{
			base.Name = "PowerA Mini Controller";
			base.Meta = "PowerA Mini Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21530)
				}
			};
		}
	}
}
