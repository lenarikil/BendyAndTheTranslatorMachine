using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000436 RID: 1078
	public class PowerAMiniXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x060025A8 RID: 9640 RVA: 0x000E1220 File Offset: 0x000DF420
		public PowerAMiniXboxOneControllerMacProfile()
		{
			base.Name = "Power A Mini Xbox One Controller";
			base.Meta = "Power A Mini Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21562)
				}
			};
		}
	}
}
