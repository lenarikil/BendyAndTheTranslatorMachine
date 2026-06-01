using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003D9 RID: 985
	public class AirFloControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600254B RID: 9547 RVA: 0x000DE64C File Offset: 0x000DC84C
		public AirFloControllerMacProfile()
		{
			base.Name = "Air Flo Controller";
			base.Meta = "Air Flo Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21251)
				}
			};
		}
	}
}
