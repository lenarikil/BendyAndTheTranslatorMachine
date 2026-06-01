using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003E3 RID: 995
	public class GuitarHeroControllerMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x06002555 RID: 9557 RVA: 0x000DEAB8 File Offset: 0x000DCCB8
		public GuitarHeroControllerMacProfile()
		{
			base.Name = "Guitar Hero Controller";
			base.Meta = "Guitar Hero Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)5168),
					ProductID = new ushort?((ushort)18248)
				}
			};
		}
	}
}
