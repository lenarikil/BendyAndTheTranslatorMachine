using System;

namespace InControl.NativeProfile
{
	// Token: 0x020003EA RID: 1002
	public class HoriFightingStickVXMacProfile : Xbox360DriverMacProfile
	{
		// Token: 0x0600255C RID: 9564 RVA: 0x000DEE9C File Offset: 0x000DD09C
		public HoriFightingStickVXMacProfile()
		{
			base.Name = "Hori Fighting Stick VX";
			base.Meta = "Hori Fighting Stick VX on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)7085),
					ProductID = new ushort?((ushort)62723)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21762)
				}
			};
		}
	}
}
