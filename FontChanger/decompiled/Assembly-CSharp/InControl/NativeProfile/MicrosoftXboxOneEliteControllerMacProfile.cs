using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000424 RID: 1060
	public class MicrosoftXboxOneEliteControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x06002596 RID: 9622 RVA: 0x000E0764 File Offset: 0x000DE964
		public MicrosoftXboxOneEliteControllerMacProfile()
		{
			base.Name = "Microsoft Xbox One Elite Controller";
			base.Meta = "Microsoft Xbox One Elite Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)739)
				}
			};
		}
	}
}
