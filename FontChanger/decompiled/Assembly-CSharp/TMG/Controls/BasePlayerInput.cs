using System;
using InControl;
using TMG.GamepadControl;
using UnityEngine;

namespace TMG.Controls
{
	// Token: 0x020002D5 RID: 725
	public class BasePlayerInput
	{
		// Token: 0x06001F8B RID: 8075 RVA: 0x000B2A63 File Offset: 0x000B0C63
		public static bool VirtualMouseLeftOnPressed()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonDown(InputControlType.Action1), Input.GetMouseButtonDown(0));
		}

		// Token: 0x06001F8C RID: 8076 RVA: 0x000B2A77 File Offset: 0x000B0C77
		public static bool VirtualMouseLeftOnReleased()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonUp(InputControlType.Action1), Input.GetMouseButtonUp(0));
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x000B2A8B File Offset: 0x000B0C8B
		public static bool VirtualMouseRightOnPressed()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonDown(InputControlType.Action2), Input.GetMouseButtonDown(1));
		}

		// Token: 0x06001F8E RID: 8078 RVA: 0x000B2A9F File Offset: 0x000B0C9F
		public static bool VirtualMouseRightOnReleased()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonUp(InputControlType.Action2), Input.GetMouseButtonUp(1));
		}

		// Token: 0x06001F8F RID: 8079 RVA: 0x000B2AB3 File Offset: 0x000B0CB3
		public static bool VirtualMouseMiddleOnPressed()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonDown(InputControlType.Action3), Input.GetMouseButtonDown(2));
		}

		// Token: 0x06001F90 RID: 8080 RVA: 0x000B2AC7 File Offset: 0x000B0CC7
		public static bool VirtualMouseMiddleOnReleased()
		{
			return BasePlayerInput.GetInput<bool>(GamepadInput.GetButtonUp(InputControlType.Action3), Input.GetMouseButtonUp(2));
		}

		// Token: 0x06001F91 RID: 8081 RVA: 0x000B2ADB File Offset: 0x000B0CDB
		protected static bool GetInputBool(bool inputGamepad, bool inputKeyboard)
		{
			if (inputGamepad)
			{
				return inputGamepad;
			}
			return inputKeyboard && inputKeyboard;
		}

		// Token: 0x06001F92 RID: 8082 RVA: 0x000B2AE8 File Offset: 0x000B0CE8
		protected static float GetInputFloat(float inputGamepad, float inputKeyboard)
		{
			if (Mathf.Abs(inputGamepad) > 1E-45f)
			{
				return inputGamepad;
			}
			if (Mathf.Abs(inputKeyboard) > 1E-45f)
			{
				return inputKeyboard;
			}
			return 0f;
		}

		// Token: 0x06001F93 RID: 8083 RVA: 0x000B2B10 File Offset: 0x000B0D10
		protected static T GetInput<T>(T inputGamepad, T inputKeyboard)
		{
			T t = default(T);
			if (!inputGamepad.Equals(default(T)))
			{
				t = inputGamepad;
			}
			else if (!inputKeyboard.Equals(default(T)))
			{
				t = inputKeyboard;
			}
			return t;
		}
	}
}
