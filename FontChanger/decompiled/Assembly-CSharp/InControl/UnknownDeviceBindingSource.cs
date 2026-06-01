using System;
using System.IO;
using UnityEngine;

namespace InControl
{
	// Token: 0x020002F8 RID: 760
	public class UnknownDeviceBindingSource : BindingSource
	{
		// Token: 0x1700032D RID: 813
		// (get) Token: 0x060020D3 RID: 8403 RVA: 0x000B6C6F File Offset: 0x000B4E6F
		// (set) Token: 0x060020D4 RID: 8404 RVA: 0x000B6C77 File Offset: 0x000B4E77
		public UnknownDeviceControl Control { get; protected set; }

		// Token: 0x060020D5 RID: 8405 RVA: 0x000B6C80 File Offset: 0x000B4E80
		internal UnknownDeviceBindingSource()
		{
			this.Control = UnknownDeviceControl.None;
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000B6C93 File Offset: 0x000B4E93
		public UnknownDeviceBindingSource(UnknownDeviceControl control)
		{
			this.Control = control;
		}

		// Token: 0x060020D7 RID: 8407 RVA: 0x000B6CA4 File Offset: 0x000B4EA4
		public override float GetValue(InputDevice device)
		{
			return this.Control.GetValue(device);
		}

		// Token: 0x060020D8 RID: 8408 RVA: 0x000B6CC0 File Offset: 0x000B4EC0
		public override bool GetState(InputDevice device)
		{
			return device != null && Utility.IsNotZero(this.GetValue(device));
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x060020D9 RID: 8409 RVA: 0x000B6CD4 File Offset: 0x000B4ED4
		public override string Name
		{
			get
			{
				if (base.BoundTo == null)
				{
					return "";
				}
				string text = "";
				if (this.Control.SourceRange == InputRangeType.ZeroToMinusOne)
				{
					text = "Negative ";
				}
				else if (this.Control.SourceRange == InputRangeType.ZeroToOne)
				{
					text = "Positive ";
				}
				InputDevice device = base.BoundTo.Device;
				if (device == InputDevice.Null)
				{
					string text2 = text;
					UnknownDeviceControl unknownDeviceControl = this.Control;
					return text2 + unknownDeviceControl.Control.ToString();
				}
				InputControl control = device.GetControl(this.Control.Control);
				if (control == InputControl.Null)
				{
					string text3 = text;
					UnknownDeviceControl unknownDeviceControl = this.Control;
					return text3 + unknownDeviceControl.Control.ToString();
				}
				return text + control.Handle;
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x060020DA RID: 8410 RVA: 0x000B6D9C File Offset: 0x000B4F9C
		public override string DeviceName
		{
			get
			{
				if (base.BoundTo == null)
				{
					return "";
				}
				InputDevice device = base.BoundTo.Device;
				if (device == InputDevice.Null)
				{
					return "Unknown Controller";
				}
				return device.Name;
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x060020DB RID: 8411 RVA: 0x000B6DD7 File Offset: 0x000B4FD7
		public override InputDeviceClass DeviceClass
		{
			get
			{
				return InputDeviceClass.Controller;
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x060020DC RID: 8412 RVA: 0x000B6DDA File Offset: 0x000B4FDA
		public override InputDeviceStyle DeviceStyle
		{
			get
			{
				return InputDeviceStyle.Unknown;
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000B6DE0 File Offset: 0x000B4FE0
		public override bool Equals(BindingSource other)
		{
			if (other == null)
			{
				return false;
			}
			UnknownDeviceBindingSource unknownDeviceBindingSource = other as UnknownDeviceBindingSource;
			return unknownDeviceBindingSource != null && this.Control == unknownDeviceBindingSource.Control;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000B6E1C File Offset: 0x000B501C
		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			UnknownDeviceBindingSource unknownDeviceBindingSource = other as UnknownDeviceBindingSource;
			return unknownDeviceBindingSource != null && this.Control == unknownDeviceBindingSource.Control;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x000B6E54 File Offset: 0x000B5054
		public override int GetHashCode()
		{
			return this.Control.GetHashCode();
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060020E0 RID: 8416 RVA: 0x000B6E75 File Offset: 0x000B5075
		public override BindingSourceType BindingSourceType
		{
			get
			{
				return BindingSourceType.UnknownDeviceBindingSource;
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060020E1 RID: 8417 RVA: 0x000B6E78 File Offset: 0x000B5078
		internal override bool IsValid
		{
			get
			{
				if (base.BoundTo == null)
				{
					Debug.LogError("Cannot query property 'IsValid' for unbound BindingSource.");
					return false;
				}
				InputDevice device = base.BoundTo.Device;
				return device == InputDevice.Null || device.HasControl(this.Control.Control);
			}
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000B6EC0 File Offset: 0x000B50C0
		internal override void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			UnknownDeviceControl unknownDeviceControl = default(UnknownDeviceControl);
			unknownDeviceControl.Load(reader);
			this.Control = unknownDeviceControl;
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000B6EE4 File Offset: 0x000B50E4
		internal override void Save(BinaryWriter writer)
		{
			this.Control.Save(writer);
		}
	}
}
