using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000439 RID: 1081
	public class ProEXXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x060025AB RID: 9643 RVA: 0x000E1340 File Offset: 0x000DF540
		public ProEXXboxOneControllerMacProfile()
		{
			base.Name = "Pro EX Xbox One Controller";
			base.Meta = "Pro EX Xbox One Controller on Mac";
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
