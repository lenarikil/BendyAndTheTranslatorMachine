using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000433 RID: 1075
	public class POWERAFUS1ONTournamentControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x060025A5 RID: 9637 RVA: 0x000E10AC File Offset: 0x000DF2AC
		public POWERAFUS1ONTournamentControllerMacProfile()
		{
			base.Name = "POWER A FUS1ON Tournament Controller";
			base.Meta = "POWER A FUS1ON Tournament Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21399)
				}
			};
		}
	}
}
