using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042E RID: 1070
	public class PDPVersusControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A0 RID: 9632 RVA: 0x000E0CF8 File Offset: 0x000DEEF8
		public PDPVersusControllerMacProfile()
		{
			base.Name = "PDP Versus Controller";
			base.Meta = "PDP Versus Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)63748)
				}
			};
		}
	}
}
