using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000319 RID: 793
	public class NativeInputDevice : InputDevice
	{
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x060022B3 RID: 8883 RVA: 0x000BBC33 File Offset: 0x000B9E33
		// (set) Token: 0x060022B4 RID: 8884 RVA: 0x000BBC3B File Offset: 0x000B9E3B
		internal uint Handle { get; private set; }

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060022B5 RID: 8885 RVA: 0x000BBC44 File Offset: 0x000B9E44
		// (set) Token: 0x060022B6 RID: 8886 RVA: 0x000BBC4C File Offset: 0x000B9E4C
		internal NativeDeviceInfo Info { get; private set; }

		// Token: 0x060022B7 RID: 8887 RVA: 0x000BBC55 File Offset: 0x000B9E55
		internal NativeInputDevice()
		{
		}

		// Token: 0x060022B8 RID: 8888 RVA: 0x000BBC60 File Offset: 0x000B9E60
		internal void Initialize(uint deviceHandle, NativeDeviceInfo deviceInfo, NativeInputDeviceProfile deviceProfile)
		{
			this.Handle = deviceHandle;
			this.Info = deviceInfo;
			this.profile = deviceProfile;
			base.SortOrder = (int)(1000U + this.Handle);
			this.numUnknownButtons = Math.Min((int)this.Info.numButtons, 20);
			this.numUnknownAnalogs = Math.Min((int)this.Info.numAnalogs, 20);
			this.buttons = new short[this.Info.numButtons];
			this.analogs = new short[this.Info.numAnalogs];
			base.AnalogSnapshot = null;
			base.ClearInputState();
			base.ClearControls();
			if (this.IsKnown)
			{
				base.Name = this.profile.Name ?? this.Info.name;
				base.Meta = this.profile.Meta ?? this.Info.name;
				base.DeviceClass = this.profile.DeviceClass;
				base.DeviceStyle = this.profile.DeviceStyle;
				int analogCount = this.profile.AnalogCount;
				for (int i = 0; i < analogCount; i++)
				{
					InputControlMapping inputControlMapping = this.profile.AnalogMappings[i];
					InputControl inputControl = base.AddControl(inputControlMapping.Target, inputControlMapping.Handle);
					inputControl.Sensitivity = Mathf.Min(this.profile.Sensitivity, inputControlMapping.Sensitivity);
					inputControl.LowerDeadZone = Mathf.Max(this.profile.LowerDeadZone, inputControlMapping.LowerDeadZone);
					inputControl.UpperDeadZone = Mathf.Min(this.profile.UpperDeadZone, inputControlMapping.UpperDeadZone);
					inputControl.Raw = inputControlMapping.Raw;
					inputControl.Passive = inputControlMapping.Passive;
				}
				int buttonCount = this.profile.ButtonCount;
				for (int j = 0; j < buttonCount; j++)
				{
					InputControlMapping inputControlMapping2 = this.profile.ButtonMappings[j];
					base.AddControl(inputControlMapping2.Target, inputControlMapping2.Handle).Passive = inputControlMapping2.Passive;
				}
			}
			else
			{
				base.Name = "Unknown Device";
				base.Meta = this.Info.name;
				for (int k = 0; k < this.NumUnknownButtons; k++)
				{
					base.AddControl(InputControlType.Button0 + k, "Button " + k.ToString());
				}
				for (int l = 0; l < this.NumUnknownAnalogs; l++)
				{
					base.AddControl(InputControlType.Analog0 + l, "Analog " + l.ToString(), 0.2f, 0.9f);
				}
			}
			this.skipUpdateFrames = 1;
		}

		// Token: 0x060022B9 RID: 8889 RVA: 0x000BBF01 File Offset: 0x000BA101
		internal void Initialize(uint deviceHandle, NativeDeviceInfo deviceInfo)
		{
			this.Initialize(deviceHandle, deviceInfo, this.profile);
		}

		// Token: 0x060022BA RID: 8890 RVA: 0x000BBF14 File Offset: 0x000BA114
		public override void Update(ulong updateTick, float deltaTime)
		{
			if (this.skipUpdateFrames > 0)
			{
				this.skipUpdateFrames--;
				return;
			}
			IntPtr intPtr;
			if (Native.GetDeviceState(this.Handle, out intPtr))
			{
				Marshal.Copy(intPtr, this.buttons, 0, this.buttons.Length);
				intPtr = new IntPtr(intPtr.ToInt64() + (long)(this.buttons.Length * 2));
				Marshal.Copy(intPtr, this.analogs, 0, this.analogs.Length);
			}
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

		// Token: 0x060022BB RID: 8891 RVA: 0x000BC0B5 File Offset: 0x000BA2B5
		internal override bool ReadRawButtonState(int index)
		{
			return index < this.buttons.Length && this.buttons[index] > -32767;
		}

		// Token: 0x060022BC RID: 8892 RVA: 0x000BC0D3 File Offset: 0x000BA2D3
		internal override float ReadRawAnalogValue(int index)
		{
			if (index < this.analogs.Length)
			{
				return (float)this.analogs[index] / 32767f;
			}
			return 0f;
		}

		// Token: 0x060022BD RID: 8893 RVA: 0x000BC0F5 File Offset: 0x000BA2F5
		private byte FloatToByte(float value)
		{
			return (byte)(Mathf.Clamp01(value) * 255f);
		}

		// Token: 0x060022BE RID: 8894 RVA: 0x000BC104 File Offset: 0x000BA304
		public override void Vibrate(float leftMotor, float rightMotor)
		{
			Native.SetHapticState(this.Handle, this.FloatToByte(leftMotor), this.FloatToByte(rightMotor));
		}

		// Token: 0x060022BF RID: 8895 RVA: 0x000BC11F File Offset: 0x000BA31F
		public override void SetLightColor(float red, float green, float blue)
		{
			Native.SetLightColor(this.Handle, this.FloatToByte(red), this.FloatToByte(green), this.FloatToByte(blue));
		}

		// Token: 0x060022C0 RID: 8896 RVA: 0x000BC141 File Offset: 0x000BA341
		public override void SetLightFlash(float flashOnDuration, float flashOffDuration)
		{
			Native.SetLightFlash(this.Handle, this.FloatToByte(flashOnDuration), this.FloatToByte(flashOffDuration));
		}

		// Token: 0x060022C1 RID: 8897 RVA: 0x000BC15C File Offset: 0x000BA35C
		public bool HasSameVendorID(NativeDeviceInfo deviceInfo)
		{
			return this.Info.HasSameVendorID(deviceInfo);
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x000BC178 File Offset: 0x000BA378
		public bool HasSameProductID(NativeDeviceInfo deviceInfo)
		{
			return this.Info.HasSameProductID(deviceInfo);
		}

		// Token: 0x060022C3 RID: 8899 RVA: 0x000BC194 File Offset: 0x000BA394
		public bool HasSameVersionNumber(NativeDeviceInfo deviceInfo)
		{
			return this.Info.HasSameVersionNumber(deviceInfo);
		}

		// Token: 0x060022C4 RID: 8900 RVA: 0x000BC1B0 File Offset: 0x000BA3B0
		public bool HasSameLocation(NativeDeviceInfo deviceInfo)
		{
			return this.Info.HasSameLocation(deviceInfo);
		}

		// Token: 0x060022C5 RID: 8901 RVA: 0x000BC1CC File Offset: 0x000BA3CC
		public bool HasSameSerialNumber(NativeDeviceInfo deviceInfo)
		{
			return this.Info.HasSameSerialNumber(deviceInfo);
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060022C6 RID: 8902 RVA: 0x000BC1E8 File Offset: 0x000BA3E8
		public override bool IsSupportedOnThisPlatform
		{
			get
			{
				return this.profile == null || this.profile.IsSupportedOnThisPlatform;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x000BC1FF File Offset: 0x000BA3FF
		public override bool IsKnown
		{
			get
			{
				return this.profile != null;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000BC20A File Offset: 0x000BA40A
		internal override int NumUnknownButtons
		{
			get
			{
				return this.numUnknownButtons;
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060022C9 RID: 8905 RVA: 0x000BC212 File Offset: 0x000BA412
		internal override int NumUnknownAnalogs
		{
			get
			{
				return this.numUnknownAnalogs;
			}
		}

		// Token: 0x04001D77 RID: 7543
		private const int maxUnknownButtons = 20;

		// Token: 0x04001D78 RID: 7544
		private const int maxUnknownAnalogs = 20;

		// Token: 0x04001D7B RID: 7547
		private short[] buttons;

		// Token: 0x04001D7C RID: 7548
		private short[] analogs;

		// Token: 0x04001D7D RID: 7549
		private NativeInputDeviceProfile profile;

		// Token: 0x04001D7E RID: 7550
		private int skipUpdateFrames;

		// Token: 0x04001D7F RID: 7551
		private int numUnknownButtons;

		// Token: 0x04001D80 RID: 7552
		private int numUnknownAnalogs;
	}
}
