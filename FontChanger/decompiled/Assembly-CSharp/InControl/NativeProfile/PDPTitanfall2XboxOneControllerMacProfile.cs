using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042C RID: 1068
	public class PDPTitanfall2XboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x0600259E RID: 9630 RVA: 0x000E0C38 File Offset: 0x000DEE38
		public PDPTitanfall2XboxOneControllerMacProfile()
		{
			base.Name = "PDP Titanfall 2 Xbox One Controller";
			base.Meta = "PDP Titanfall 2 Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)357)
				}
			};
		}
	}
}
