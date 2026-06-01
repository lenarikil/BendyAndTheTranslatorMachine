using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000444 RID: 1092
	public class RockBandGuitarMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025B6 RID: 9654 RVA: 0x000E1834 File Offset: 0x000DFA34
		public RockBandGuitarMacProfile()
		{
			base.Name = "Rock Band Guitar";
			base.Meta = "Rock Band Guitar on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)2)
				}
			};
		}
	}
}
