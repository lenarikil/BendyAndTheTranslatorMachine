using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000339 RID: 825
	[Obsolete("Custom profiles are deprecated. Use the bindings API instead.", false)]
	public class CustomInputDeviceProfile : UnityInputDeviceProfileBase
	{
		// Token: 0x060023E9 RID: 9193 RVA: 0x000C09F8 File Offset: 0x000BEBF8
		public CustomInputDeviceProfile()
		{
			base.Name = "Custom Device Profile";
			base.Meta = "Custom Device Profile";
			base.IncludePlatforms = new string[] { "Windows", "Mac", "Linux" };
			base.Sensitivity = 1f;
			base.LowerDeadZone = 0f;
			base.UpperDeadZone = 1f;
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x000C0A66 File Offset: 0x000BEC66
		public sealed override bool IsJoystick
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000C0A69 File Offset: 0x000BEC69
		public sealed override bool HasJoystickName(string joystickName)
		{
			return false;
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000C0A6C File Offset: 0x000BEC6C
		public sealed override bool HasLastResortRegex(string joystickName)
		{
			return false;
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000C0A6F File Offset: 0x000BEC6F
		public sealed override bool HasJoystickOrRegexName(string joystickName)
		{
			return false;
		}

		// Token: 0x060023EE RID: 9198 RVA: 0x000C0A72 File Offset: 0x000BEC72
		protected static InputControlSource KeyCodeButton(params KeyCode[] keyCodeList)
		{
			return new UnityKeyCodeSource(keyCodeList);
		}

		// Token: 0x060023EF RID: 9199 RVA: 0x000C0A7A File Offset: 0x000BEC7A
		protected static InputControlSource KeyCodeComboButton(params KeyCode[] keyCodeList)
		{
			return new UnityKeyCodeComboSource(keyCodeList);
		}

		// Token: 0x04001E44 RID: 7748
		protected static InputControlSource MouseButton0 = new UnityMouseButtonSource(0);

		// Token: 0x04001E45 RID: 7749
		protected static InputControlSource MouseButton1 = new UnityMouseButtonSource(1);

		// Token: 0x04001E46 RID: 7750
		protected static InputControlSource MouseButton2 = new UnityMouseButtonSource(2);

		// Token: 0x04001E47 RID: 7751
		protected static InputControlSource MouseXAxis = new UnityMouseAxisSource("x");

		// Token: 0x04001E48 RID: 7752
		protected static InputControlSource MouseYAxis = new UnityMouseAxisSource("y");

		// Token: 0x04001E49 RID: 7753
		protected static InputControlSource MouseScrollWheel = new UnityMouseAxisSource("z");
	}
}
