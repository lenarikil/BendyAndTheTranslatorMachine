using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000430 RID: 1072
	public class PDPXboxOneArcadeStickMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x060025A2 RID: 9634 RVA: 0x000E0DB8 File Offset: 0x000DEFB8
		public PDPXboxOneArcadeStickMacProfile()
		{
			base.Name = "PDP Xbox One Arcade Stick";
			base.Meta = "PDP Xbox One Arcade Stick on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)348)
				}
			};
		}
	}
}
