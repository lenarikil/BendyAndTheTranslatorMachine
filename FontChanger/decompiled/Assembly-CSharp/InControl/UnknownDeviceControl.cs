using System;
using System.IO;

namespace InControl
{
	// Token: 0x020002FA RID: 762
	public struct UnknownDeviceControl : IEquatable<UnknownDeviceControl>
	{
		// Token: 0x060020EA RID: 8426 RVA: 0x000B7044 File Offset: 0x000B5244
		public UnknownDeviceControl(InputControlType control, InputRangeType sourceRange)
		{
			this.Control = control;
			this.SourceRange = sourceRange;
			this.IsButton = Utility.TargetIsButton(control);
			this.IsAnalog = !this.IsButton;
		}

		// Token: 0x060020EB RID: 8427 RVA: 0x000B706F File Offset: 0x000B526F
		internal float GetValue(InputDevice device)
		{
			if (device == null)
			{
				return 0f;
			}
			return InputRange.Remap(device.GetControl(this.Control).Value, this.SourceRange, InputRangeType.ZeroToOne);
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060020EC RID: 8428 RVA: 0x000B7097 File Offset: 0x000B5297
		public int Index
		{
			get
			{
				return this.Control - (this.IsButton ? InputControlType.Button0 : InputControlType.Analog0);
			}
		}

		// Token: 0x060020ED RID: 8429 RVA: 0x000B70B4 File Offset: 0x000B52B4
		public static bool operator ==(UnknownDeviceControl a, UnknownDeviceControl b)
		{
			if (a == null)
			{
				return b == null;
			}
			return a.Equals(b);
		}

		// Token: 0x060020EE RID: 8430 RVA: 0x000B70D0 File Offset: 0x000B52D0
		public static bool operator !=(UnknownDeviceControl a, UnknownDeviceControl b)
		{
			return !(a == b);
		}

		// Token: 0x060020EF RID: 8431 RVA: 0x000B70DC File Offset: 0x000B52DC
		public bool Equals(UnknownDeviceControl other)
		{
			return this.Control == other.Control && this.SourceRange == other.SourceRange;
		}

		// Token: 0x060020F0 RID: 8432 RVA: 0x000B70FC File Offset: 0x000B52FC
		public override bool Equals(object other)
		{
			return this.Equals((UnknownDeviceControl)other);
		}

		// Token: 0x060020F1 RID: 8433 RVA: 0x000B710A File Offset: 0x000B530A
		public override int GetHashCode()
		{
			return this.Control.GetHashCode() ^ this.SourceRange.GetHashCode();
		}

		// Token: 0x060020F2 RID: 8434 RVA: 0x000B712F File Offset: 0x000B532F
		public static implicit operator bool(UnknownDeviceControl control)
		{
			return control.Control > InputControlType.None;
		}

		// Token: 0x060020F3 RID: 8435 RVA: 0x000B713A File Offset: 0x000B533A
		public override string ToString()
		{
			return string.Format("UnknownDeviceControl( {0}, {1} )", this.Control.ToString(), this.SourceRange.ToString());
		}

		// Token: 0x060020F4 RID: 8436 RVA: 0x000B7168 File Offset: 0x000B5368
		internal void Save(BinaryWriter writer)
		{
			writer.Write((int)this.Control);
			writer.Write((int)this.SourceRange);
		}

		// Token: 0x060020F5 RID: 8437 RVA: 0x000B7182 File Offset: 0x000B5382
		internal void Load(BinaryReader reader)
		{
			this.Control = (InputControlType)reader.ReadInt32();
			this.SourceRange = (InputRangeType)reader.ReadInt32();
			this.IsButton = Utility.TargetIsButton(this.Control);
			this.IsAnalog = !this.IsButton;
		}

		// Token: 0x04001BD6 RID: 7126
		public static readonly UnknownDeviceControl None = new UnknownDeviceControl(InputControlType.None, InputRangeType.None);

		// Token: 0x04001BD7 RID: 7127
		public InputControlType Control;

		// Token: 0x04001BD8 RID: 7128
		public InputRangeType SourceRange;

		// Token: 0x04001BD9 RID: 7129
		public bool IsButton;

		// Token: 0x04001BDA RID: 7130
		public bool IsAnalog;
	}
}
