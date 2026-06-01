using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003FB RID: 1019
	public class HyperkinX91MacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600256D RID: 9581 RVA: 0x000DF564 File Offset: 0x000DD764
		public HyperkinX91MacProfile()
		{
			base.Name = "Hyperkin X91";
			base.Meta = "Hyperkin X91 on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)11812),
					ProductID = new ushort?((ushort)5768)
				}
			};
		}
	}
}
