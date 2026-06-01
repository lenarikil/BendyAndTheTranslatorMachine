using System;
using System.IO;
using UnityEngine;

namespace InControl
{
	// Token: 0x020002EA RID: 746
	public class DeviceBindingSource : BindingSource
	{
		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x000B363B File Offset: 0x000B183B
		// (set) Token: 0x06001FF9 RID: 8185 RVA: 0x000B3643 File Offset: 0x000B1843
		public InputControlType Control { get; protected set; }

		// Token: 0x06001FFA RID: 8186 RVA: 0x000B364C File Offset: 0x000B184C
		internal DeviceBindingSource()
		{
			this.Control = InputControlType.None;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000B365B File Offset: 0x000B185B
		public DeviceBindingSource(InputControlType control)
		{
			this.Control = control;
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000B366A File Offset: 0x000B186A
		public override float GetValue(InputDevice inputDevice)
		{
			if (inputDevice == null)
			{
				return 0f;
			}
			return inputDevice.GetControl(this.Control).Value;
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000B3686 File Offset: 0x000B1886
		public override bool GetState(InputDevice inputDevice)
		{
			return inputDevice != null && inputDevice.GetControl(this.Control).State;
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x000B36A0 File Offset: 0x000B18A0
		public override string Name
		{
			get
			{
				if (base.BoundTo == null)
				{
					return "";
				}
				InputDevice device = base.BoundTo.Device;
				if (device.GetControl(this.Control) == InputControl.Null)
				{
					return this.Control.ToString();
				}
				return device.GetControl(this.Control).Handle;
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x000B3700 File Offset: 0x000B1900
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
					return "Controller";
				}
				return device.Name;
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x000B373B File Offset: 0x000B193B
		public override InputDeviceClass DeviceClass
		{
			get
			{
				if (base.BoundTo != null)
				{
					return base.BoundTo.Device.DeviceClass;
				}
				return InputDeviceClass.Unknown;
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x000B3757 File Offset: 0x000B1957
		public override InputDeviceStyle DeviceStyle
		{
			get
			{
				if (base.BoundTo != null)
				{
					return base.BoundTo.Device.DeviceStyle;
				}
				return InputDeviceStyle.Unknown;
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000B3774 File Offset: 0x000B1974
		public override bool Equals(BindingSource other)
		{
			if (other == null)
			{
				return false;
			}
			DeviceBindingSource deviceBindingSource = other as DeviceBindingSource;
			return deviceBindingSource != null && this.Control == deviceBindingSource.Control;
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000B37AC File Offset: 0x000B19AC
		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			DeviceBindingSource deviceBindingSource = other as DeviceBindingSource;
			return deviceBindingSource != null && this.Control == deviceBindingSource.Control;
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000B37E0 File Offset: 0x000B19E0
		public override int GetHashCode()
		{
			return this.Control.GetHashCode();
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x000B3801 File Offset: 0x000B1A01
		public override BindingSourceType BindingSourceType
		{
			get
			{
				return BindingSourceType.DeviceBindingSource;
			}
		}

		// Token: 0x06002006 RID: 8198 RVA: 0x000B3804 File Offset: 0x000B1A04
		internal override void Save(BinaryWriter writer)
		{
			writer.Write((int)this.Control);
		}

		// Token: 0x06002007 RID: 8199 RVA: 0x000B3812 File Offset: 0x000B1A12
		internal override void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			this.Control = (InputControlType)reader.ReadInt32();
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x000B3820 File Offset: 0x000B1A20
		internal override bool IsValid
		{
			get
			{
				if (base.BoundTo == null)
				{
					Debug.LogError("Cannot query property 'IsValid' for unbound BindingSource.");
					return false;
				}
				return base.BoundTo.Device.HasControl(this.Control) || Utility.TargetIsStandard(this.Control);
			}
		}
	}
}
