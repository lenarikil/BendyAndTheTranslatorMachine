using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E4 RID: 996
	public class HoriBlueSoloControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002556 RID: 9558 RVA: 0x000DEB18 File Offset: 0x000DCD18
		public HoriBlueSoloControllerMacProfile()
		{
			base.Name = "Hori Blue Solo Controller ";
			base.Meta = "Hori Blue Solo Controller\ton Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)64001)
				}
			};
		}
	}
}
