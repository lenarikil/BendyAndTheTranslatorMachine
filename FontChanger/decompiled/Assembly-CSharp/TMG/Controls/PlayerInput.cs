using System;
using InControl;
using TMG.GamepadControl;
using UnityEngine;

namespace TMG.Controls
{
	// Token: 0x020002D6 RID: 726
	public class PlayerInput : BasePlayerInput
	{
		// Token: 0x06001F95 RID: 8085 RVA: 0x000B2B6E File Offset: 0x000B0D6E
		public static bool Any()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Action1) || GamepadInput.GetButtonDown(InputControlType.Action2) || GamepadInput.GetButtonDown(InputControlType.Action3) || GamepadInput.GetButtonDown(InputControlType.Action4), Input.anyKeyDown);
		}

		// Token: 0x06001F96 RID: 8086 RVA: 0x000B2B9F File Offset: 0x000B0D9F
		public static bool Attack()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.RightTrigger), Input.GetMouseButtonDown(0));
		}

		// Token: 0x06001F97 RID: 8087 RVA: 0x000B2BB3 File Offset: 0x000B0DB3
		public static bool SeeingTool()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.LeftTrigger), Input.GetMouseButtonDown(1));
		}

		// Token: 0x06001F98 RID: 8088 RVA: 0x000B2BC7 File Offset: 0x000B0DC7
		public static bool AttackHold()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButton(InputControlType.RightTrigger), Input.GetMouseButton(0));
		}

		// Token: 0x06001F99 RID: 8089 RVA: 0x000B2BDB File Offset: 0x000B0DDB
		public static bool Run()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButton(InputControlType.LeftStickButton) || GamepadInput.GetButton(InputControlType.LeftBumper), Input.GetKey(KeyCode.LeftShift));
		}

		// Token: 0x06001F9A RID: 8090 RVA: 0x000B2BFE File Offset: 0x000B0DFE
		public static bool RunDown()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.LeftStickButton) || GamepadInput.GetButtonDown(InputControlType.LeftBumper), Input.GetKeyDown(KeyCode.LeftShift));
		}

		// Token: 0x06001F9B RID: 8091 RVA: 0x000B2C21 File Offset: 0x000B0E21
		public static bool Jump()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Action1), Input.GetKeyDown(KeyCode.Space));
		}

		// Token: 0x06001F9C RID: 8092 RVA: 0x000B2C36 File Offset: 0x000B0E36
		public static bool ExpoInvert()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Action4), Input.GetKeyDown(KeyCode.H));
		}

		// Token: 0x06001F9D RID: 8093 RVA: 0x000B2C4B File Offset: 0x000B0E4B
		public static bool Pause()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Start) || GamepadInput.GetButtonDown(InputControlType.Menu), Input.GetKeyDown(KeyCode.Escape));
		}

		// Token: 0x06001F9E RID: 8094 RVA: 0x000B2C6C File Offset: 0x000B0E6C
		public static float MoveX()
		{
			return BasePlayerInput.GetInputFloat(GamepadInput.GetAxis(InputControlType.LeftStickX), Input.GetAxis("Horizontal"));
		}

		// Token: 0x06001F9F RID: 8095 RVA: 0x000B2C87 File Offset: 0x000B0E87
		public static float MoveY()
		{
			return BasePlayerInput.GetInputFloat(GamepadInput.GetAxis(InputControlType.LeftStickY), Input.GetAxis("Vertical"));
		}

		// Token: 0x06001FA0 RID: 8096 RVA: 0x000B2CA2 File Offset: 0x000B0EA2
		public static float LookX(float TSpeed = 0f)
		{
			return BasePlayerInput.GetInputFloat(GamepadInput.GetAxis(InputControlType.RightStickX) * (1.25f + TSpeed), Input.GetAxis("Mouse X"));
		}

		// Token: 0x06001FA1 RID: 8097 RVA: 0x000B2CC8 File Offset: 0x000B0EC8
		public static float LookY(float TSpeed = 0f)
		{
			float num = (float)(GameManager.Instance.PlayerSettings.Inverted ? (-1) : 1);
			return BasePlayerInput.GetInputFloat(GamepadInput.GetAxis(InputControlType.RightStickY) * (0.75f + TSpeed), Input.GetAxis("Mouse Y")) * num;
		}

		// Token: 0x06001FA2 RID: 8098 RVA: 0x000B2D0F File Offset: 0x000B0F0F
		public static bool BackOnPressed()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Action2), Input.GetKeyDown(KeyCode.Q));
		}

		// Token: 0x06001FA3 RID: 8099 RVA: 0x000B2D24 File Offset: 0x000B0F24
		public static bool InteractOnPressed()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonDown(InputControlType.Action3), Input.GetKeyDown(KeyCode.E));
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x000B2D39 File Offset: 0x000B0F39
		public static bool InteractOnReleased()
		{
			return BasePlayerInput.GetInputBool(GamepadInput.GetButtonUp(InputControlType.Action3), Input.GetKeyUp(KeyCode.E));
		}
	}
}
