using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000441 RID: 1089
	public class RazerWolverineUltimateControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B3 RID: 9651 RVA: 0x000E16EC File Offset: 0x000DF8EC
		public RazerWolverineUltimateControllerMacProfile()
		{
			base.Name = "Razer Wolverine Ultimate Controller";
			base.Meta = "Razer Wolverine Ultimate Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5426),
					ProductID = new ushort?((ushort)2580)
				}
			};
		}
	}
}
