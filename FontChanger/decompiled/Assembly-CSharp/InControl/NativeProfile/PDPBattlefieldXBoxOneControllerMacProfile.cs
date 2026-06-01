using System;

namespace InControl.NativeProfile
{
	// Token: 0x0200042A RID: 1066
	public class PDPBattlefieldXBoxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x0600259C RID: 9628 RVA: 0x000E0B78 File Offset: 0x000DED78
		public PDPBattlefieldXBoxOneControllerMacProfile()
		{
			base.Name = "PDP Battlefield XBox One Controller";
			base.Meta = "PDP Battlefield XBox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)3695),
					ProductID = new ushort?((ushort)356)
				}
			};
		}
	}
}
