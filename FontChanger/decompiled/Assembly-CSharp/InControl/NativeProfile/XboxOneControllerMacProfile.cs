using System;

namespace InControl.NativeProfile
{
	// Token: 0x02000452 RID: 1106
	public class XboxOneControllerMacProfile : XboxOneDriverMacProfile
	{
		// Token: 0x060025C4 RID: 9668 RVA: 0x000E1E44 File Offset: 0x000E0044
		public XboxOneControllerMacProfile()
		{
			base.Name = "Xbox One Controller";
			base.Meta = "Xbox One Controller on Mac";
			this.Matchers = new NativeInputDeviceMatcher[]
			{
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)21786)
				},
				new NativeInputDeviceMatcher
				{
					VendorID = new ushort?((ushort)9414),
					ProductID = new ushort?((ushort)22042)
				}
			};
		}
	}
}
