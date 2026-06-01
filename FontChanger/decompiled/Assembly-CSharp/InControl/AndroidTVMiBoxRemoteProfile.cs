using System;

namespace InControl
{
	// Token: 0x0200033F RID: 831
	[AutoDiscover]
	public class AndroidTVMiBoxRemoteProfile : UnityInputDeviceProfile
	{
		// Token: 0x060023F6 RID: 9206 RVA: 0x000C17C0 File Offset: 0x000BF9C0
		public AndroidTVMiBoxRemoteProfile()
		{
			base.Name = "Xiaomi Remote";
			base.Meta = "Xiaomi Remote on Android TV";
			base.DeviceClass = InputDeviceClass.Remote;
			base.IncludePlatforms = new string[] { "Android" };
			this.JoystickNames = new string[] { "Xiaomi Remote" };
			base.ButtonMappings = new InputControlMapping[]
			{
				new InputControlMapping
				{
					Handle = "A",
					Target = InputControlType.Action1,
					Source = UnityInputDeviceProfile.Button0
				},
				new InputControlMapping
				{
					Handle = "Back",
					Target = InputControlType.Back,
					Source = UnityInputDeviceProfile.EscapeKey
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
