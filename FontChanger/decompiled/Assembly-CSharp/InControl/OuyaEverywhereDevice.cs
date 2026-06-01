using System;

namespace InControl
{
	// Token: 0x020002E2 RID: 738
	public class OuyaEverywhereDevice : InputDevice
	{
		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x000B331E File Offset: 0x000B151E
		// (set) Token: 0x06001FD6 RID: 8150 RVA: 0x000B3326 File Offset: 0x000B1526
		public int DeviceIndex { get; private set; }

		// Token: 0x06001FD7 RID: 8151 RVA: 0x000B3330 File Offset: 0x000B1530
		public OuyaEverywhereDevice(int deviceIndex)
			: base("OUYA Controller")
		{
			this.DeviceIndex = deviceIndex;
			base.SortOrder = deviceIndex;
			base.Meta = "OUYA Everywhere Device #" + deviceIndex.ToString();
			base.AddControl(InputControlType.LeftStickLeft, "Left Stick Left");
			base.AddControl(InputControlType.LeftStickRight, "Left Stick Right");
			base.AddControl(InputControlType.LeftStickUp, "Left Stick Up");
			base.AddControl(InputControlType.LeftStickDown, "Left Stick Down");
			base.AddControl(InputControlType.RightStickLeft, "Right Stick Left");
			base.AddControl(InputControlType.RightStickRight, "Right Stick Right");
			base.AddControl(InputControlType.RightStickUp, "Right Stick Up");
			base.AddControl(InputControlType.RightStickDown, "Right Stick Down");
			base.AddControl(InputControlType.LeftTrigger, "Left Trigger");
			base.AddControl(InputControlType.RightTrigger, "Right Trigger");
			base.AddControl(InputControlType.DPadUp, "DPad Up");
			base.AddControl(InputControlType.DPadDown, "DPad Down");
			base.AddControl(InputControlType.DPadLeft, "DPad Left");
			base.AddControl(InputControlType.DPadRight, "DPad Right");
			base.AddControl(InputControlType.Action1, "O");
			base.AddControl(InputControlType.Action2, "A");
			base.AddControl(InputControlType.Action3, "Y");
			base.AddControl(InputControlType.Action4, "U");
			base.AddControl(InputControlType.LeftBumper, "Left Bumper");
			base.AddControl(InputControlType.RightBumper, "Right Bumper");
			base.AddControl(InputControlType.LeftStickButton, "Left Stick Button");
			base.AddControl(InputControlType.RightStickButton, "Right Stick Button");
			base.AddControl(InputControlType.Menu, "Menu");
		}

		// Token: 0x06001FD8 RID: 8152 RVA: 0x000B34A7 File Offset: 0x000B16A7
		public void BeforeAttach()
		{
		}

		// Token: 0x06001FD9 RID: 8153 RVA: 0x000B34A9 File Offset: 0x000B16A9
		public override void Update(ulong updateTick, float deltaTime)
		{
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000B34AB File Offset: 0x000B16AB
		public bool IsConnected
		{
			get
			{
				return false;
			}
		}

		// Token: 0x04001AE2 RID: 6882
		private const float LowerDeadZone = 0.2f;

		// Token: 0x04001AE3 RID: 6883
		private const float UpperDeadZone = 0.9f;
	}
}
