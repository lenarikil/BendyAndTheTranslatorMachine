using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000435 RID: 1077
	public class PowerAMiniProExControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A7 RID: 9639 RVA: 0x000E116C File Offset: 0x000DF36C
		public PowerAMiniProExControllerMacProfile()
		{
			base.Name = "PowerA Mini Pro Ex Controller";
			base.Meta = "PowerA Mini Pro Ex Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5604),
					ProductID = new ushort?((ushort)16128)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21274)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21248)
				}
			};
		}
	}
}
