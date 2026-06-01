using System;

namespace InControl
{
	// Token: 0x020003D2 RID: 978
	public class XboxOneInputDevice : InputDevice
	{
		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06002513 RID: 9491 RVA: 0x000DC9F9 File Offset: 0x000DABF9
		// (set) Token: 0x06002514 RID: 9492 RVA: 0x000DCA01 File Offset: 0x000DAC01
		internal uint JoystickId { get; private set; }

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06002515 RID: 9493 RVA: 0x000DCA0A File Offset: 0x000DAC0A
		// (set) Token: 0x06002516 RID: 9494 RVA: 0x000DCA12 File Offset: 0x000DAC12
		public ulong ControllerId { get; private set; }

		// Token: 0x06002517 RID: 9495 RVA: 0x000DCA1C File Offset: 0x000DAC1C
		public XboxOneInputDevice(uint joystickId)
			: base("Xbox One Controller")
		{
			this.JoystickId = joystickId;
			base.SortOrder = (int)joystickId;
			base.Meta = "Xbox One Device #" + joystickId.ToString();
			base.DeviceClass = InputDeviceClass.Controller;
			base.DeviceStyle = InputDeviceStyle.XboxOne;
			this.CacheAnalogAxisNames();
			base.AddControl(InputControlType.LeftStickLeft, "Left Stick Left", 0.2f, 0.9f);
			base.AddControl(InputControlType.LeftStickRight, "Left Stick Right", 0.2f, 0.9f);
			base.AddControl(InputControlType.LeftStickUp, "Left Stick Up", 0.2f, 0.9f);
			base.AddControl(InputControlType.LeftStickDown, "Left Stick Down", 0.2f, 0.9f);
			base.AddControl(InputControlType.RightStickLeft, "Right Stick Left", 0.2f, 0.9f);
			base.AddControl(InputControlType.RightStickRight, "Right Stick Right", 0.2f, 0.9f);
			base.AddControl(InputControlType.RightStickUp, "Right Stick Up", 0.2f, 0.9f);
			base.AddControl(InputControlType.RightStickDown, "Right Stick Down", 0.2f, 0.9f);
			base.AddControl(InputControlType.LeftTrigger, "Left Trigger", 0.2f, 0.9f);
			base.AddControl(InputControlType.RightTrigger, "Right Trigger", 0.2f, 0.9f);
			base.AddControl(InputControlType.DPadUp, "DPad Up", 0.2f, 0.9f);
			base.AddControl(InputControlType.DPadDown, "DPad Down", 0.2f, 0.9f);
			base.AddControl(InputControlType.DPadLeft, "DPad Left", 0.2f, 0.9f);
			base.AddControl(InputControlType.DPadRight, "DPad Right", 0.2f, 0.9f);
			base.AddControl(InputControlType.Action1, "A");
			base.AddControl(InputControlType.Action2, "B");
			base.AddControl(InputControlType.Action3, "X");
			base.AddControl(InputControlType.Action4, "Y");
			base.AddControl(InputControlType.LeftBumper, "Left Bumper");
			base.AddControl(InputControlType.RightBumper, "Right Bumper");
			base.AddControl(InputControlType.LeftStickButton, "Left Stick Button");
			base.AddControl(InputControlType.RightStickButton, "Right Stick Button");
			base.AddControl(InputControlType.View, "View");
			base.AddControl(InputControlType.Menu, "Menu");
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000DCC41 File Offset: 0x000DAE41
		public override void Update(ulong updateTick, float deltaTime)
		{
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06002519 RID: 9497 RVA: 0x000DCC43 File Offset: 0x000DAE43
		public bool IsConnected
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000DCC46 File Offset: 0x000DAE46
		public override void Vibrate(float leftMotor, float rightMotor)
		{
		}

		// Token: 0x0600251B RID: 9499 RVA: 0x000DCC48 File Offset: 0x000DAE48
		public void Vibrate(float leftMotor, float rightMotor, float leftTrigger, float rightTrigger)
		{
		}

		// Token: 0x0600251C RID: 9500 RVA: 0x000DCC4A File Offset: 0x000DAE4A
		private string AnalogAxisNameForId(uint analogId)
		{
			return this.analogAxisNameForId[(int)analogId];
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x000DCC54 File Offset: 0x000DAE54
		private void CacheAnalogAxisNameForId(uint analogId)
		{
			this.analogAxisNameForId[(int)analogId] = "joystick " + this.JoystickId.ToString() + " analog " + analogId.ToString();
		}

		// Token: 0x0600251E RID: 9502 RVA: 0x000DCC8D File Offset: 0x000DAE8D
		private void CacheAnalogAxisNames()
		{
			this.analogAxisNameForId = new string[16];
			this.CacheAnalogAxisNameForId(0U);
			this.CacheAnalogAxisNameForId(1U);
			this.CacheAnalogAxisNameForId(3U);
			this.CacheAnalogAxisNameForId(4U);
			this.CacheAnalogAxisNameForId(8U);
			this.CacheAnalogAxisNameForId(9U);
		}

		// Token: 0x04001EA2 RID: 7842
		private const uint AnalogLeftStickX = 0U;

		// Token: 0x04001EA3 RID: 7843
		private const uint AnalogLeftStickY = 1U;

		// Token: 0x04001EA4 RID: 7844
		private const uint AnalogRightStickX = 3U;

		// Token: 0x04001EA5 RID: 7845
		private const uint AnalogRightStickY = 4U;

		// Token: 0x04001EA6 RID: 7846
		private const uint AnalogLeftTrigger = 8U;

		// Token: 0x04001EA7 RID: 7847
		private const uint AnalogRightTrigger = 9U;

		// Token: 0x04001EA8 RID: 7848
		private const float LowerDeadZone = 0.2f;

		// Token: 0x04001EA9 RID: 7849
		private const float UpperDeadZone = 0.9f;

		// Token: 0x04001EAC RID: 7852
		private string[] analogAxisNameForId;
	}
}
