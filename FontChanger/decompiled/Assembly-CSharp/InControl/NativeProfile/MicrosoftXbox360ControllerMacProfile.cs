using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000421 RID: 1057
	public class MicrosoftXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002593 RID: 9619 RVA: 0x000E0448 File Offset: 0x000DE648
		public MicrosoftXbox360ControllerMacProfile()
		{
			base.Name = "Microsoft Xbox 360 Controller";
			base.Meta = "Microsoft Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)654)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)655)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)307)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)63233)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)672)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)672)
				}
			};
		}
	}
}
