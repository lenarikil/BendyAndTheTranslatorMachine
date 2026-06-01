using System;
using System.IO;

namespace InControl
{
	// Token: 0x020002E6 RID: 742
	public abstract class BindingSource : InputControlSource, IEquatable<BindingSource>
	{
		// Token: 0x06001FE4 RID: 8164
		public abstract float GetValue(InputDevice inputDevice);

		// Token: 0x06001FE5 RID: 8165
		public abstract bool GetState(InputDevice inputDevice);

		// Token: 0x06001FE6 RID: 8166
		public abstract bool Equals(BindingSource other);

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06001FE7 RID: 8167
		public abstract string Name { get; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06001FE8 RID: 8168
		public abstract string DeviceName { get; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06001FE9 RID: 8169
		public abstract InputDeviceClass DeviceClass { get; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06001FEA RID: 8170
		public abstract InputDeviceStyle DeviceStyle { get; }

		// Token: 0x06001FEB RID: 8171 RVA: 0x000B35D6 File Offset: 0x000B17D6
		public static bool operator ==(BindingSource a, BindingSource b)
		{
			return a == b || (a != null && b != null && a.BindingSourceType == b.BindingSourceType && a.Equals(b));
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000B35FD File Offset: 0x000B17FD
		public static bool operator !=(BindingSource a, BindingSource b)
		{
			return !(a == b);
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000B3609 File Offset: 0x000B1809
		public override bool Equals(object obj)
		{
			return this.Equals((BindingSource)obj);
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x000B3617 File Offset: 0x000B1817
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06001FEF RID: 8175
		public abstract BindingSourceType BindingSourceType { get; }

		// Token: 0x06001FF0 RID: 8176
		internal abstract void Save(BinaryWriter writer);

		// Token: 0x06001FF1 RID: 8177
		internal abstract void Load(BinaryReader reader, ushort dataFormatVersion);

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x000B361F File Offset: 0x000B181F
		// (set) Token: 0x06001FF3 RID: 8179 RVA: 0x000B3627 File Offset: 0x000B1827
		internal PlayerAction BoundTo { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x000B3630 File Offset: 0x000B1830
		internal virtual bool IsValid
		{
			get
			{
				return true;
			}
		}
	}
}
