using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043B RID: 1083
	public class RazerAtroxArcadeStickMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025AD RID: 9645 RVA: 0x000E1400 File Offset: 0x000DF600
		public RazerAtroxArcadeStickMacProfile()
		{
			base.Name = "Razer Atrox Arcade Stick";
			base.Meta = "Razer Atrox Arcade Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5426),
					ProductID = new ushort?((ushort)2560)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)20480)
				}
			};
		}
	}
}
