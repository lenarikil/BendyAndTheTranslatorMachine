using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E2 RID: 994
	public class GameStopControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002554 RID: 9556 RVA: 0x000DE9D8 File Offset: 0x000DCBD8
		public GameStopControllerMacProfile()
		{
			base.Name = "GameStop Controller";
			base.Meta = "GameStop Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)1025)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)769)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4779),
					ProductID = new ushort?((ushort)770)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63745)
				}
			};
		}
	}
}
