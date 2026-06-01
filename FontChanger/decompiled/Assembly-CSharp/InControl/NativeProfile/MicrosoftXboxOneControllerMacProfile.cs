using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000423 RID: 1059
	public class MicrosoftXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x06002595 RID: 9621 RVA: 0x000E06D8 File Offset: 0x000DE8D8
		public MicrosoftXboxOneControllerMacProfile()
		{
			base.Name = "Microsoft Xbox One Controller";
			base.Meta = "Microsoft Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)721)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)733)
				}
			};
		}
	}
}
