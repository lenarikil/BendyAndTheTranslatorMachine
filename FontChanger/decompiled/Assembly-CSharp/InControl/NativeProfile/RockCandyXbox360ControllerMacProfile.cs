using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000447 RID: 1095
	public class RockCandyXbox360ControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B9 RID: 9657 RVA: 0x000E1950 File Offset: 0x000DFB50
		public RockCandyXbox360ControllerMacProfile()
		{
			base.Name = "Rock Candy Xbox 360 Controller";
			base.Meta = "Rock Candy Xbox 360 Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)543)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)64254)
				}
			};
		}
	}
}
