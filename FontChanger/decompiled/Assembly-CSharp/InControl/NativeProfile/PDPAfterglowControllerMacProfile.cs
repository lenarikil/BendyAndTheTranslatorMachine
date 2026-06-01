using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000429 RID: 1065
	public class PDPAfterglowControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600259B RID: 9627 RVA: 0x000E0970 File Offset: 0x000DEB70
		public PDPAfterglowControllerMacProfile()
		{
			base.Name = "PDP Afterglow Controller";
			base.Meta = "PDP Afterglow Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)64252)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63751)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)64253)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)742)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)768)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)1043)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63744)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)63744)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)275)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)531)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4779),
					ProductID = new ushort?((ushort)769)
				}
			};
		}
	}
}
