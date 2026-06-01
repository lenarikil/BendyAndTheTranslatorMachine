using System;

namespace InControl
{
	// Token: 0x020002E3 RID: 739
	public class OuyaEverywhereDeviceManager : InputDeviceManager
	{
		// Token: 0x06001FDB RID: 8155 RVA: 0x000B34B0 File Offset: 0x000B16B0
		public OuyaEverywhereDeviceManager()
		{
			for (int i = 0; i < 4; i++)
			{
				this.devices.Add(new OuyaEverywhereDevice(i));
			}
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000B34EC File Offset: 0x000B16EC
		public override void Update(ulong updateTick, float deltaTime)
		{
			for (int i = 0; i < 4; i++)
			{
				OuyaEverywhereDevice ouyaEverywhereDevice = this.devices[i] as OuyaEverywhereDevice;
				if (ouyaEverywhereDevice.IsConnected != this.deviceConnected[i])
				{
					if (ouyaEverywhereDevice.IsConnected)
					{
						ouyaEverywhereDevice.BeforeAttach();
						InputManager.AttachDevice(ouyaEverywhereDevice);
					}
					else
					{
						InputManager.DetachDevice(ouyaEverywhereDevice);
					}
					this.deviceConnected[i] = ouyaEverywhereDevice.IsConnected;
				}
			}
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000B3551 File Offset: 0x000B1751
		public static void Enable()
		{
		}

		// Token: 0x04001AE5 RID: 6885
		private bool[] deviceConnected = new bool[4];
	}
}
