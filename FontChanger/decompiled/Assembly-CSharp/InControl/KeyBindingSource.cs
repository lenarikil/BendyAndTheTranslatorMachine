using System;
using System.IO;

namespace InControl
{
	// Token: 0x020002ED RID: 749
	public class KeyBindingSource : BindingSource
	{
		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x000B398C File Offset: 0x000B1B8C
		// (set) Token: 0x06002010 RID: 8208 RVA: 0x000B3994 File Offset: 0x000B1B94
		public KeyCombo Control { get; protected set; }

		// Token: 0x06002011 RID: 8209 RVA: 0x000B399D File Offset: 0x000B1B9D
		internal KeyBindingSource()
		{
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000B39A5 File Offset: 0x000B1BA5
		public KeyBindingSource(KeyCombo keyCombo)
		{
			this.Control = keyCombo;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000B39B4 File Offset: 0x000B1BB4
		public KeyBindingSource(params Key[] keys)
		{
			this.Control = new KeyCombo(keys);
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000B39C8 File Offset: 0x000B1BC8
		public override float GetValue(InputDevice inputDevice)
		{
			if (!this.GetState(inputDevice))
			{
				return 0f;
			}
			return 1f;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000B39E0 File Offset: 0x000B1BE0
		public override bool GetState(InputDevice inputDevice)
		{
			return this.Control.IsPressed;
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06002016 RID: 8214 RVA: 0x000B39FC File Offset: 0x000B1BFC
		public override string Name
		{
			get
			{
				return this.Control.ToString();
			}
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06002017 RID: 8215 RVA: 0x000B3A1D File Offset: 0x000B1C1D
		public override string DeviceName
		{
			get
			{
				return "Keyboard";
			}
		}

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06002018 RID: 8216 RVA: 0x000B3A24 File Offset: 0x000B1C24
		public override InputDeviceClass DeviceClass
		{
			get
			{
				return InputDeviceClass.Keyboard;
			}
		}

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06002019 RID: 8217 RVA: 0x000B3A27 File Offset: 0x000B1C27
		public override InputDeviceStyle DeviceStyle
		{
			get
			{
				return InputDeviceStyle.Unknown;
			}
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000B3A2C File Offset: 0x000B1C2C
		public override bool Equals(BindingSource other)
		{
			if (other == null)
			{
				return false;
			}
			KeyBindingSource keyBindingSource = other as KeyBindingSource;
			return keyBindingSource != null && this.Control == keyBindingSource.Control;
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000B3A68 File Offset: 0x000B1C68
		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			KeyBindingSource keyBindingSource = other as KeyBindingSource;
			return keyBindingSource != null && this.Control == keyBindingSource.Control;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000B3AA0 File Offset: 0x000B1CA0
		public override int GetHashCode()
		{
			return this.Control.GetHashCode();
		}

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600201D RID: 8221 RVA: 0x000B3AC1 File Offset: 0x000B1CC1
		public override BindingSourceType BindingSourceType
		{
			get
			{
				return BindingSourceType.KeyBindingSource;
			}
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x000B3AC4 File Offset: 0x000B1CC4
		internal override void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			KeyCombo keyCombo = default(KeyCombo);
			keyCombo.Load(reader, dataFormatVersion);
			this.Control = keyCombo;
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x000B3AEC File Offset: 0x000B1CEC
		internal override void Save(BinaryWriter writer)
		{
			this.Control.Save(writer);
		}
	}
}
