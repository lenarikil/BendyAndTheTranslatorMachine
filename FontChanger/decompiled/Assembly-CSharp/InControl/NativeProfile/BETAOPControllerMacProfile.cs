using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003DC RID: 988
	public class BETAOPControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600254E RID: 9550 RVA: 0x000DE798 File Offset: 0x000DC998
		public BETAOPControllerMacProfile()
		{
			base.Name = "BETAOP Controller";
			base.Meta = "BETAOP Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)4544),
					ProductID = new ushort?((ushort)21766)
				}
			};
		}
	}
}
