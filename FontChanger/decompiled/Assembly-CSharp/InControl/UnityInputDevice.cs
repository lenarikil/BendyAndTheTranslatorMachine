using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003C5 RID: 965
	public class UnityInputDevice : InputDevice
	{
		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x0600247C RID: 9340 RVA: 0x000D9F58 File Offset: 0x000D8158
		// (set) Token: 0x0600247D RID: 9341 RVA: 0x000D9F60 File Offset: 0x000D8160
		internal int JoystickId { get; private set; }

		// Token: 0x0600247E RID: 9342 RVA: 0x000D9F69 File Offset: 0x000D8169
		public UnityInputDevice(UnityInputDeviceProfileBase deviceProfile)
			: this(deviceProfile, 0, "")
		{
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x000D9F78 File Offset: 0x000D8178
		public UnityInputDevice(int joystickId, string joystickName)
			: this(null, joystickId, joystickName)
		{
		}

		// Token: 0x06002480 RID: 9344 RVA: 0x000D9F84 File Offset: 0x000D8184
		public UnityInputDevice(UnityInputDeviceProfileBase deviceProfile, int joystickId, string joystickName)
		{
			this.profile = deviceProfile;
			this.JoystickId = joystickId;
			if (joystickId != 0)
			{
				base.SortOrder = 100 + joystickId;
			}
			UnityInputDevice.SetupAnalogQueries();
			UnityInputDevice.SetupButtonQueries();
			base.AnalogSnapshot = null;
			if (this.IsKnown)
			{
				base.Name = this.profile.Name;
				base.Meta = this.profile.Meta;
				base.DeviceClass = this.profile.DeviceClass;
				base.DeviceStyle = this.profile.DeviceStyle;
				int analogCount = this.profile.AnalogCount;
				for (int i = 0; i < analogCount; i++)
				{
					InputControlMapping inputControlMapping = this.profile.AnalogMappings[i];
					if (Utility.TargetIsAlias(inputControlMapping.Target))
					{
						Debug.LogError(string.Concat(new string[]
						{
							"Cannot map control \"",
							inputControlMapping.Handle,
							"\" as InputControlType.",
							inputControlMapping.Target.ToString(),
							" in profile \"",
							deviceProfile.Name,
							"\" because this target is reserved as an alias. The mapping will be ignored."
						}));
					}
					else
					{
						InputControl inputControl = base.AddControl(inputControlMapping.Target, inputControlMapping.Handle);
						inputControl.Sensitivity = Mathf.Min(this.profile.Sensitivity, inputControlMapping.Sensitivity);
						inputControl.LowerDeadZone = Mathf.Max(this.profile.LowerDeadZone, inputControlMapping.LowerDeadZone);
						inputControl.UpperDeadZone = Mathf.Min(this.profile.UpperDeadZone, inputControlMapping.UpperDeadZone);
						inputControl.Raw = inputControlMapping.Raw;
						inputControl.Passive = inputControlMapping.Passive;
					}
				}
				int buttonCount = this.profile.ButtonCount;
				for (int j = 0; j < buttonCount; j++)
				{
					InputControlMapping inputControlMapping2 = this.profile.ButtonMappings[j];
					if (Utility.TargetIsAlias(inputControlMapping2.Target))
					{
						Debug.LogError(string.Concat(new string[]
						{
							"Cannot map control \"",
							inputControlMapping2.Handle,
							"\" as InputControlType.",
							inputControlMapping2.Target.ToString(),
							" in profile \"",
							deviceProfile.Name,
							"\" because this target is reserved as an alias. The mapping will be ignored."
						}));
					}
					else
					{
						base.AddControl(inputControlMapping2.Target, inputControlMapping2.Handle).Passive = inputControlMapping2.Passive;
					}
				}
				return;
			}
			base.Name = "Unknown Device";
			base.Meta = "\"" + joystickName + "\"";
			for (int k = 0; k < this.NumUnknownButtons; k++)
			{
				base.AddControl(InputControlType.Button0 + k, "Button " + k.ToString());
			}
			for (int l = 0; l < this.NumUnknownAnalogs; l++)
			{
				base.AddControl(InputControlType.Analog0 + l, "Analog " + l.ToString(), 0.2f, 0.9f);
			}
		}

		// Token: 0x06002481 RID: 9345 RVA: 0x000DA270 File Offset: 0x000D8470
		public override void Update(ulong updateTick, float deltaTime)
		{
			if (this.IsKnown)
			{
				int analogCount = this.profile.AnalogCount;
				for (int i = 0; i < analogCount; i++)
				{
					InputControlMapping inputControlMapping = this.profile.AnalogMappings[i];
					float value = inputControlMapping.Source.GetValue(this);
					InputControl control = base.GetControl(inputControlMapping.Target);
					if (!inputControlMapping.IgnoreInitialZeroValue || !control.IsOnZeroTick || !Utility.IsZero(value))
					{
						float num = inputControlMapping.MapValue(value);
						control.UpdateWithValue(num, updateTick, deltaTime);
					}
				}
				int buttonCount = this.profile.ButtonCount;
				for (int j = 0; j < buttonCount; j++)
				{
					InputControlMapping inputControlMapping2 = this.profile.ButtonMappings[j];
					bool state = inputControlMapping2.Source.GetState(this);
					base.UpdateWithState(inputControlMapping2.Target, state, updateTick, deltaTime);
				}
				return;
			}
			for (int k = 0; k < this.NumUnknownButtons; k++)
			{
				base.UpdateWithState(InputControlType.Button0 + k, this.ReadRawButtonState(k), updateTick, deltaTime);
			}
			for (int l = 0; l < this.NumUnknownAnalogs; l++)
			{
				base.UpdateWithValue(InputControlType.Analog0 + l, this.ReadRawAnalogValue(l), updateTick, deltaTime);
			}
		}

		// Token: 0x06002482 RID: 9346 RVA: 0x000DA3A4 File Offset: 0x000D85A4
		private static void SetupAnalogQueries()
		{
			if (UnityInputDevice.analogQueries == null)
			{
				UnityInputDevice.analogQueries = new string[10, 20];
				for (int i = 1; i <= 10; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						UnityInputDevice.analogQueries[i - 1, j] = "joystick " + i.ToString() + " analog " + j.ToString();
					}
				}
			}
		}

		// Token: 0x06002483 RID: 9347 RVA: 0x000DA40C File Offset: 0x000D860C
		private static void SetupButtonQueries()
		{
			if (UnityInputDevice.buttonQueries == null)
			{
				UnityInputDevice.buttonQueries = new string[10, 20];
				for (int i = 1; i <= 10; i++)
				{
					for (int j = 0; j < 20; j++)
					{
						UnityInputDevice.buttonQueries[i - 1, j] = "joystick " + i.ToString() + " button " + j.ToString();
					}
				}
			}
		}

		// Token: 0x06002484 RID: 9348 RVA: 0x000DA473 File Offset: 0x000D8673
		private static string GetAnalogKey(int joystickId, int analogId)
		{
			return UnityInputDevice.analogQueries[joystickId - 1, analogId];
		}

		// Token: 0x06002485 RID: 9349 RVA: 0x000DA483 File Offset: 0x000D8683
		private static string GetButtonKey(int joystickId, int buttonId)
		{
			return UnityInputDevice.buttonQueries[joystickId - 1, buttonId];
		}

		// Token: 0x06002486 RID: 9350 RVA: 0x000DA493 File Offset: 0x000D8693
		internal override bool ReadRawButtonState(int index)
		{
			return index < 20 && Input.GetKey(UnityInputDevice.buttonQueries[this.JoystickId - 1, index]);
		}

		// Token: 0x06002487 RID: 9351 RVA: 0x000DA4B4 File Offset: 0x000D86B4
		internal override float ReadRawAnalogValue(int index)
		{
			if (index < 20)
			{
				return Input.GetAxisRaw(UnityInputDevice.analogQueries[this.JoystickId - 1, index]);
			}
			return 0f;
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06002488 RID: 9352 RVA: 0x000DA4D9 File Offset: 0x000D86D9
		public override bool IsSupportedOnThisPlatform
		{
			get
			{
				return this.profile == null || this.profile.IsSupportedOnThisPlatform;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000DA4F0 File Offset: 0x000D86F0
		public override bool IsKnown
		{
			get
			{
				return this.profile != null;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x0600248A RID: 9354 RVA: 0x000DA4FB File Offset: 0x000D86FB
		internal override int NumUnknownButtons
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x000DA4FF File Offset: 0x000D86FF
		internal override int NumUnknownAnalogs
		{
			get
			{
				return 20;
			}
		}

		// Token: 0x04001E4A RID: 7754
		private static string[,] analogQueries;

		// Token: 0x04001E4B RID: 7755
		private static string[,] buttonQueries;

		// Token: 0x04001E4C RID: 7756
		public const int MaxDevices = 10;

		// Token: 0x04001E4D RID: 7757
		public const int MaxButtons = 20;

		// Token: 0x04001E4E RID: 7758
		public const int MaxAnalogs = 20;

		// Token: 0x04001E50 RID: 7760
		private UnityInputDeviceProfileBase profile;
	}
}
