using System;
using InControl;

namespace TMG.GamepadControl
{
	// Token: 0x020002D4 RID: 724
	public static class GamepadInput
	{
		// Token: 0x06001F85 RID: 8069 RVA: 0x000B2988 File Offset: 0x000B0B88
		public static bool GetButton(InputControlType inputControlType)
		{
			InputControl control = GamepadInput.GetControl(inputControlType);
			bool flag = false;
			if (control != null)
			{
				flag = control.IsPressed;
			}
			return flag;
		}

		// Token: 0x06001F86 RID: 8070 RVA: 0x000B29AC File Offset: 0x000B0BAC
		public static bool GetButtonDown(InputControlType inputControlType)
		{
			InputControl control = GamepadInput.GetControl(inputControlType);
			bool flag = false;
			if (control != null)
			{
				flag = control.WasPressed;
			}
			return flag;
		}

		// Token: 0x06001F87 RID: 8071 RVA: 0x000B29D0 File Offset: 0x000B0BD0
		public static bool GetButtonUp(InputControlType inputControlType)
		{
			InputControl control = GamepadInput.GetControl(inputControlType);
			bool flag = false;
			if (control != null)
			{
				flag = control.WasReleased;
			}
			return flag;
		}

		// Token: 0x06001F88 RID: 8072 RVA: 0x000B29F4 File Offset: 0x000B0BF4
		public static float GetAxis(InputControlType inputControlType)
		{
			InputControl control = GamepadInput.GetControl(inputControlType);
			float num = 0f;
			if (control != null)
			{
				num = control.Value;
			}
			return num;
		}

		// Token: 0x06001F89 RID: 8073 RVA: 0x000B2A1C File Offset: 0x000B0C1C
		public static float GetAxisRaw(InputControlType inputControlType)
		{
			InputControl control = GamepadInput.GetControl(inputControlType);
			float num = 0f;
			if (control != null)
			{
				num = control.RawValue;
			}
			return num;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x000B2A44 File Offset: 0x000B0C44
		private static InputControl GetControl(InputControlType inputControlType)
		{
			InputDevice activeDevice = InputManager.ActiveDevice;
			if (activeDevice != null)
			{
				return activeDevice.GetControl(inputControlType);
			}
			return null;
		}
	}
}
