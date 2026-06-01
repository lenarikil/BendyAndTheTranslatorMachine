using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003D8 RID: 984
	public class AfterglowPrismaticXboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x0600254A RID: 9546 RVA: 0x000DE5EC File Offset: 0x000DC7EC
		public AfterglowPrismaticXboxOneControllerMacProfile()
		{
			base.Name = "Afterglow Prismatic Xbox One Controller";
			base.Meta = "Afterglow Prismatic Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)313)
				}
			};
		}
	}
}
