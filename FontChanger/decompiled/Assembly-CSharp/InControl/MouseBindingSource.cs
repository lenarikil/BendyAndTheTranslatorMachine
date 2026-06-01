using System;
using System.IO;
using UnityEngine;

namespace InControl
{
	// Token: 0x020002F2 RID: 754
	public class MouseBindingSource : BindingSource
	{
		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x000B4F6B File Offset: 0x000B316B
		// (set) Token: 0x06002045 RID: 8261 RVA: 0x000B4F73 File Offset: 0x000B3173
		public Mouse Control { get; protected set; }

		// Token: 0x06002046 RID: 8262 RVA: 0x000B4F7C File Offset: 0x000B317C
		internal MouseBindingSource()
		{
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000B4F84 File Offset: 0x000B3184
		public MouseBindingSource(Mouse mouseControl)
		{
			this.Control = mouseControl;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000B4F94 File Offset: 0x000B3194
		internal static bool SafeGetMouseButton(int button)
		{
			try
			{
				return Input.GetMouseButton(button);
			}
			catch (ArgumentException)
			{
			}
			return false;
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000B4FC0 File Offset: 0x000B31C0
		internal static bool ButtonIsPressed(Mouse control)
		{
			int num = MouseBindingSource.buttonTable[(int)control];
			return num >= 0 && MouseBindingSource.SafeGetMouseButton(num);
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000B4FE1 File Offset: 0x000B31E1
		internal static bool NegativeScrollWheelIsActive(float threshold)
		{
			return Mathf.Min(Input.GetAxisRaw("mouse z") * MouseBindingSource.ScaleZ, 0f) < -threshold;
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000B5001 File Offset: 0x000B3201
		internal static bool PositiveScrollWheelIsActive(float threshold)
		{
			return Mathf.Max(0f, Input.GetAxisRaw("mouse z") * MouseBindingSource.ScaleZ) > threshold;
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000B5020 File Offset: 0x000B3220
		internal static float GetValue(Mouse mouseControl)
		{
			int num = MouseBindingSource.buttonTable[(int)mouseControl];
			if (num >= 0)
			{
				if (!MouseBindingSource.SafeGetMouseButton(num))
				{
					return 0f;
				}
				return 1f;
			}
			else
			{
				switch (mouseControl)
				{
				case Mouse.NegativeX:
					return -Mathf.Min(Input.GetAxisRaw("mouse x") * MouseBindingSource.ScaleX, 0f);
				case Mouse.PositiveX:
					return Mathf.Max(0f, Input.GetAxisRaw("mouse x") * MouseBindingSource.ScaleX);
				case Mouse.NegativeY:
					return -Mathf.Min(Input.GetAxisRaw("mouse y") * MouseBindingSource.ScaleY, 0f);
				case Mouse.PositiveY:
					return Mathf.Max(0f, Input.GetAxisRaw("mouse y") * MouseBindingSource.ScaleY);
				case Mouse.PositiveScrollWheel:
					return Mathf.Max(0f, Input.GetAxisRaw("mouse z") * MouseBindingSource.ScaleZ);
				case Mouse.NegativeScrollWheel:
					return -Mathf.Min(Input.GetAxisRaw("mouse z") * MouseBindingSource.ScaleZ, 0f);
				default:
					return 0f;
				}
			}
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000B511C File Offset: 0x000B331C
		public override float GetValue(InputDevice inputDevice)
		{
			return MouseBindingSource.GetValue(this.Control);
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000B5129 File Offset: 0x000B3329
		public override bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x000B5138 File Offset: 0x000B3338
		public override string Name
		{
			get
			{
				return this.Control.ToString();
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06002050 RID: 8272 RVA: 0x000B5159 File Offset: 0x000B3359
		public override string DeviceName
		{
			get
			{
				return "Mouse";
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x000B5160 File Offset: 0x000B3360
		public override InputDeviceClass DeviceClass
		{
			get
			{
				return InputDeviceClass.Mouse;
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x06002052 RID: 8274 RVA: 0x000B5163 File Offset: 0x000B3363
		public override InputDeviceStyle DeviceStyle
		{
			get
			{
				return InputDeviceStyle.Unknown;
			}
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000B5168 File Offset: 0x000B3368
		public override bool Equals(BindingSource other)
		{
			if (other == null)
			{
				return false;
			}
			MouseBindingSource mouseBindingSource = other as MouseBindingSource;
			return mouseBindingSource != null && this.Control == mouseBindingSource.Control;
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000B51A0 File Offset: 0x000B33A0
		public override bool Equals(object other)
		{
			if (other == null)
			{
				return false;
			}
			MouseBindingSource mouseBindingSource = other as MouseBindingSource;
			return mouseBindingSource != null && this.Control == mouseBindingSource.Control;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000B51D4 File Offset: 0x000B33D4
		public override int GetHashCode()
		{
			return this.Control.GetHashCode();
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x06002056 RID: 8278 RVA: 0x000B51F5 File Offset: 0x000B33F5
		public override BindingSourceType BindingSourceType
		{
			get
			{
				return BindingSourceType.MouseBindingSource;
			}
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000B51F8 File Offset: 0x000B33F8
		internal override void Save(BinaryWriter writer)
		{
			writer.Write((int)this.Control);
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000B5206 File Offset: 0x000B3406
		internal override void Load(BinaryReader reader, ushort dataFormatVersion)
		{
			this.Control = (Mouse)reader.ReadInt32();
		}

		// Token: 0x04001B94 RID: 7060
		public static float ScaleX = 0.05f;

		// Token: 0x04001B95 RID: 7061
		public static float ScaleY = 0.05f;

		// Token: 0x04001B96 RID: 7062
		public static float ScaleZ = 0.05f;

		// Token: 0x04001B97 RID: 7063
		public static float JitterThreshold = 0.05f;

		// Token: 0x04001B98 RID: 7064
		private static readonly int[] buttonTable = new int[]
		{
			-1, 0, 1, 2, -1, -1, -1, -1, -1, -1,
			3, 4, 5, 6, 7, 8
		};
	}
}
