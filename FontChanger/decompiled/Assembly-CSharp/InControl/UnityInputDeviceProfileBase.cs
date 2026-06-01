using System;

namespace InControl
{
	// Token: 0x020003C9 RID: 969
	public abstract class UnityInputDeviceProfileBase : InputDeviceProfile
	{
		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060024B9 RID: 9401
		public abstract bool IsJoystick { get; }

		// Token: 0x060024BA RID: 9402
		public abstract bool HasJoystickName(string joystickName);

		// Token: 0x060024BB RID: 9403
		public abstract bool HasLastResortRegex(string joystickName);

		// Token: 0x060024BC RID: 9404
		public abstract bool HasJoystickOrRegexName(string joystickName);

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060024BD RID: 9405 RVA: 0x000DB1AA File Offset: 0x000D93AA
		public bool IsNotJoystick
		{
			get
			{
				return !this.IsJoystick;
			}
		}
	}
}
