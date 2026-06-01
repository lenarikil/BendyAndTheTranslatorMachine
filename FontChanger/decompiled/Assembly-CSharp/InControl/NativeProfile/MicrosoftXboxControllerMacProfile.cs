using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000422 RID: 1058
	public class MicrosoftXboxControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002594 RID: 9620 RVA: 0x000E057C File Offset: 0x000DE77C
		public MicrosoftXboxControllerMacProfile()
		{
			base.Name = "Microsoft Xbox Controller";
			base.Meta = "Microsoft Xbox Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)65535),
					ProductID = new ushort?((ushort)65535)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)649)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)648)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)645)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)514)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)647)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)1118),
					ProductID = new ushort?((ushort)648)
				}
			};
		}
	}
}
