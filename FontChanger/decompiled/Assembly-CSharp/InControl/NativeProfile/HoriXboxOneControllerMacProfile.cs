using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FA RID: 1018
	public class HoriXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x0600256C RID: 9580 RVA: 0x000DF508 File Offset: 0x000DD708
		public HoriXboxOneControllerMacProfile()
		{
			base.Name = "Hori Xbox One Controller";
			base.Meta = "Hori Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)103)
				}
			};
		}
	}
}
