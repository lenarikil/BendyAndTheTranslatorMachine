using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E8 RID: 1000
	public class HoriFightingCommanderMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255A RID: 9562 RVA: 0x000DED60 File Offset: 0x000DCF60
		public HoriFightingCommanderMacProfile()
		{
			base.Name = "Hori Fighting Commander";
			base.Meta = "Hori Fighting Commander on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3853),
					ProductID = new ushort?((ushort)197)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21776)
				}
			};
		}
	}
}
