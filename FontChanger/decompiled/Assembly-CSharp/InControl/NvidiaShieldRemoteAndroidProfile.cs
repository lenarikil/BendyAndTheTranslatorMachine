using System;

namespace InControl
{
	// Token: 0x0200038D RID: 909
	[AutoDiscover]
	public class NvidiaShieldRemoteAndroidProfile : UnityInputDeviceProfile
	{
		// Token: 0x06002444 RID: 9284 RVA: 0x000CF4C8 File Offset: 0x000CD6C8
		public NvidiaShieldRemoteAndroidProfile()
		{
			base.Name = "NVIDIA Shield Remote";
			base.Meta = "NVIDIA Shield Remote on Android";
			base.DeviceClass = InputDeviceClass.Remote;
			base.DeviceStyle = InputDeviceStyle.NVIDIAShield;
			base.IncludePlatforms = new string[] { "Android" };
			this.JoystickNames = new string[] { "SHIELD Remote" };
			this.JoystickRegex = new string[] { "SHIELD Remote" };
			base.ButtonMappings = new InputControlMapping[]
			{
				new InputControlMapping
				{
					Handle = "A",
					Target = InputControlType.Action1,
					Source = UnityInputDeviceProfile.Button0
				}
			};
			base.AnalogMappings = new InputControlMapping[]
			{
				UnityInputDeviceProfile.DPadLeftMapping(UnityInputDeviceProfile.Analog4),
				UnityInputDeviceProfile.DPadRightMapping(UnityInputDeviceProfile.Analog4),
				UnityInputDeviceProfile.DPadUpMapping(UnityInputDeviceProfile.Analog5),
				UnityInputDeviceProfile.DPadDownMapping(UnityInputDeviceProfile.Analog5)
			};
		}
	}
}
