using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000437 RID: 1079
	public class PowerASpectraIlluminatedControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A9 RID: 9641 RVA: 0x000E1280 File Offset: 0x000DF480
		public PowerASpectraIlluminatedControllerMacProfile()
		{
			base.Name = "PowerA Spectra Illuminated Controller";
			base.Meta = "PowerA Spectra Illuminated Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21546)
				}
			};
		}
	}
}
