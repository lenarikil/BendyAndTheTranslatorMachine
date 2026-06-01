using System;
using InControl;
using UnityEngine;

// Token: 0x02000165 RID: 357
public static class InputUtil
{
	// Token: 0x0600110B RID: 4363 RVA: 0x00060D90 File Offset: 0x0005EF90
	public static bool GetInputY(out float axis)
	{
		bool flag = false;
		return InputUtil.GetInputY(out axis, out flag);
	}

	// Token: 0x0600110C RID: 4364 RVA: 0x00060DA8 File Offset: 0x0005EFA8
	public static bool GetInputY(out float axis, out bool hasMouse)
	{
		bool flag = false;
		hasMouse = false;
		if (GameManager.Instance.HasController)
		{
			float axis2 = Input.GetAxis("Mouse Y");
			float value = InputManager.ActiveDevice.LeftStickY.Value;
			float value2 = InputManager.ActiveDevice.DPadY.Value;
			if (axis2 != 0f)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				hasMouse = true;
				flag = false;
				axis = 0f;
			}
			else if (value != 0f)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				hasMouse = false;
				flag = true;
				axis = value;
			}
			else if (value2 != 0f)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				hasMouse = false;
				flag = true;
				axis = value2;
			}
			else
			{
				axis = 0f;
			}
		}
		else
		{
			if (Input.GetAxis("Mouse Y") != 0f)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				hasMouse = true;
				flag = false;
			}
			axis = 0f;
		}
		return flag;
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x00060E84 File Offset: 0x0005F084
	public static bool GetInputX(out float axis)
	{
		bool flag = false;
		return InputUtil.GetInputX(out axis, out flag);
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x00060E9C File Offset: 0x0005F09C
	public static bool GetInputX(out float axis, out bool hasMouse)
	{
		bool flag = false;
		hasMouse = false;
		if (GameManager.Instance.HasController)
		{
			float axis2 = Input.GetAxis("Mouse X");
			float value = InputManager.ActiveDevice.LeftStickX.Value;
			float value2 = InputManager.ActiveDevice.DPadX.Value;
			if (axis2 != 0f)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				hasMouse = true;
				flag = false;
				axis = 0f;
			}
			else if (value != 0f)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				hasMouse = false;
				flag = true;
				axis = value;
			}
			else if (value2 != 0f)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
				hasMouse = false;
				flag = true;
				axis = value2;
			}
			else
			{
				axis = 0f;
			}
		}
		else
		{
			if (Input.GetAxis("Mouse X") != 0f)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				hasMouse = true;
				flag = false;
			}
			axis = 0f;
		}
		return flag;
	}
}
