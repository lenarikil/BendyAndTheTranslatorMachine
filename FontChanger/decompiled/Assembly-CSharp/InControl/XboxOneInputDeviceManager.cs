using System;
using System.Collections.Generic;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003D3 RID: 979
	public class XboxOneInputDeviceManager : InputDeviceManager
	{
		// Token: 0x0600251F RID: 9503 RVA: 0x000DCCC8 File Offset: 0x000DAEC8
		public XboxOneInputDeviceManager()
		{
			for (uint num = 1U; num <= 8U; num += 1U)
			{
				this.devices.Add(new XboxOneInputDevice(num));
			}
			this.UpdateInternal(0UL, 0f);
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x000DCD14 File Offset: 0x000DAF14
		private void UpdateInternal(ulong updateTick, float deltaTime)
		{
			for (int i = 0; i < 8; i++)
			{
				XboxOneInputDevice xboxOneInputDevice = this.devices[i] as XboxOneInputDevice;
				if (xboxOneInputDevice.IsConnected != this.deviceConnected[i])
				{
					if (xboxOneInputDevice.IsConnected)
					{
						InputManager.AttachDevice(xboxOneInputDevice);
					}
					else
					{
						InputManager.DetachDevice(xboxOneInputDevice);
					}
					this.deviceConnected[i] = xboxOneInputDevice.IsConnected;
				}
			}
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x000DCD73 File Offset: 0x000DAF73
		public override void Update(ulong updateTick, float deltaTime)
		{
			this.UpdateInternal(updateTick, deltaTime);
		}

		// Token: 0x06002522 RID: 9506 RVA: 0x000DCD7D File Offset: 0x000DAF7D
		public override void Destroy()
		{
		}

		// Token: 0x06002523 RID: 9507 RVA: 0x000DCD7F File Offset: 0x000DAF7F
		public static bool CheckPlatformSupport(ICollection<string> errors)
		{
			return Application.platform == RuntimePlatform.XboxOne;
		}

		// Token: 0x06002524 RID: 9508 RVA: 0x000DCD90 File Offset: 0x000DAF90
		internal static bool Enable()
		{
			List<string> list = new List<string>();
			if (XboxOneInputDeviceManager.CheckPlatformSupport(list))
			{
				InputManager.AddDeviceManager<XboxOneInputDeviceManager>();
				return true;
			}
			foreach (string text in list)
			{
				Logger.LogError(text);
			}
			return false;
		}

		// Token: 0x04001EAD RID: 7853
		private const int maxDevices = 8;

		// Token: 0x04001EAE RID: 7854
		private bool[] deviceConnected = new bool[8];
	}
}
