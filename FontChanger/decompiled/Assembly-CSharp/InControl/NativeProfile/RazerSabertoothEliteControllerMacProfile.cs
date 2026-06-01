using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200043E RID: 1086
	public class RazerSabertoothEliteControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B0 RID: 9648 RVA: 0x000E15A4 File Offset: 0x000DF7A4
		public RazerSabertoothEliteControllerMacProfile()
		{
			base.Name = "Razer Sabertooth Elite Controller";
			base.Meta = "Razer Sabertooth Elite Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5769),
					ProductID = new ushort?((ushort)65024)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)23812)
				}
			};
		}
	}
}
