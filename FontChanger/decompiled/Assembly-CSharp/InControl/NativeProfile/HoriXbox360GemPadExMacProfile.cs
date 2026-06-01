using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003F9 RID: 1017
	public class HoriXbox360GemPadExMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600256B RID: 9579 RVA: 0x000DF4A8 File Offset: 0x000DD6A8
		public HoriXbox360GemPadExMacProfile()
		{
			base.Name = "Hori Xbox 360 Gem Pad Ex";
			base.Meta = "Hori Xbox 360 Gem Pad Ex on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21773)
				}
			};
		}
	}
}
