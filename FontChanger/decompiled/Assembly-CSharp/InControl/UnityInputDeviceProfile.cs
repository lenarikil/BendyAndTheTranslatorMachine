using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace InControl
{
	// Token: 0x020003C8 RID: 968
	public class UnityInputDeviceProfile : UnityInputDeviceProfileBase
	{
		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x0600249B RID: 9371 RVA: 0x000DAA5B File Offset: 0x000D8C5B
		// (set) Token: 0x0600249C RID: 9372 RVA: 0x000DAA63 File Offset: 0x000D8C63
		public VersionInfo MinUnityVersion { get; protected set; }

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x0600249D RID: 9373 RVA: 0x000DAA6C File Offset: 0x000D8C6C
		// (set) Token: 0x0600249E RID: 9374 RVA: 0x000DAA74 File Offset: 0x000D8C74
		public VersionInfo MaxUnityVersion { get; protected set; }

		// Token: 0x0600249F RID: 9375 RVA: 0x000DAA7D File Offset: 0x000D8C7D
		public UnityInputDeviceProfile()
		{
			base.Sensitivity = 1f;
			base.LowerDeadZone = 0.2f;
			base.UpperDeadZone = 0.9f;
			this.MinUnityVersion = VersionInfo.Min;
			this.MaxUnityVersion = VersionInfo.Max;
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060024A0 RID: 9376 RVA: 0x000DAABC File Offset: 0x000D8CBC
		public override bool IsJoystick
		{
			get
			{
				return this.LastResortRegex != null || (this.JoystickNames != null && this.JoystickNames.Length != 0) || (this.JoystickRegex != null && this.JoystickRegex.Length != 0);
			}
		}

		// Token: 0x060024A1 RID: 9377 RVA: 0x000DAAF0 File Offset: 0x000D8CF0
		public override bool HasJoystickName(string joystickName)
		{
			if (base.IsNotJoystick)
			{
				return false;
			}
			if (this.JoystickNames != null && this.JoystickNames.Contains(joystickName, StringComparer.OrdinalIgnoreCase))
			{
				return true;
			}
			if (this.JoystickRegex != null)
			{
				for (int i = 0; i < this.JoystickRegex.Length; i++)
				{
					if (Regex.IsMatch(joystickName, this.JoystickRegex[i], RegexOptions.IgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060024A2 RID: 9378 RVA: 0x000DAB53 File Offset: 0x000D8D53
		public override bool HasLastResortRegex(string joystickName)
		{
			return !base.IsNotJoystick && this.LastResortRegex != null && Regex.IsMatch(joystickName, this.LastResortRegex, RegexOptions.IgnoreCase);
		}

		// Token: 0x060024A3 RID: 9379 RVA: 0x000DAB76 File Offset: 0x000D8D76
		public override bool HasJoystickOrRegexName(string joystickName)
		{
			return this.HasJoystickName(joystickName) || this.HasLastResortRegex(joystickName);
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060024A4 RID: 9380 RVA: 0x000DAB8A File Offset: 0x000D8D8A
		public override bool IsSupportedOnThisPlatform
		{
			get
			{
				return this.IsSupportedOnThisVersionOfUnity && base.IsSupportedOnThisPlatform;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x000DAB9C File Offset: 0x000D8D9C
		private bool IsSupportedOnThisVersionOfUnity
		{
			get
			{
				VersionInfo versionInfo = VersionInfo.UnityVersion();
				return versionInfo >= this.MinUnityVersion && versionInfo <= this.MaxUnityVersion;
			}
		}

		// Token: 0x060024A6 RID: 9382 RVA: 0x000DABCB File Offset: 0x000D8DCB
		protected static InputControlSource Button(int index)
		{
			return new UnityButtonSource(index);
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000DABD3 File Offset: 0x000D8DD3
		protected static InputControlSource Analog(int index)
		{
			return new UnityAnalogSource(index);
		}

		// Token: 0x060024A8 RID: 9384 RVA: 0x000DABDB File Offset: 0x000D8DDB
		protected static InputControlMapping LeftStickLeftMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Left",
				Target = InputControlType.LeftStickLeft,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024A9 RID: 9385 RVA: 0x000DAC11 File Offset: 0x000D8E11
		protected static InputControlMapping LeftStickRightMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Right",
				Target = InputControlType.LeftStickRight,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x000DAC47 File Offset: 0x000D8E47
		protected static InputControlMapping LeftStickUpMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Up",
				Target = InputControlType.LeftStickUp,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000DAC7D File Offset: 0x000D8E7D
		protected static InputControlMapping LeftStickDownMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Down",
				Target = InputControlType.LeftStickDown,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AC RID: 9388 RVA: 0x000DACB3 File Offset: 0x000D8EB3
		protected static InputControlMapping RightStickLeftMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Left",
				Target = InputControlType.RightStickLeft,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000DACE9 File Offset: 0x000D8EE9
		protected static InputControlMapping RightStickRightMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Right",
				Target = InputControlType.RightStickRight,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000DAD20 File Offset: 0x000D8F20
		protected static InputControlMapping RightStickUpMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Up",
				Target = InputControlType.RightStickUp,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x000DAD56 File Offset: 0x000D8F56
		protected static InputControlMapping RightStickDownMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Down",
				Target = InputControlType.RightStickDown,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x000DAD8C File Offset: 0x000D8F8C
		protected static InputControlMapping LeftTriggerMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Trigger",
				Target = InputControlType.LeftTrigger,
				Source = analog,
				SourceRange = InputRange.MinusOneToOne,
				TargetRange = InputRange.ZeroToOne,
				IgnoreInitialZeroValue = true
			};
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x000DADCA File Offset: 0x000D8FCA
		protected static InputControlMapping RightTriggerMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Trigger",
				Target = InputControlType.RightTrigger,
				Source = analog,
				SourceRange = InputRange.MinusOneToOne,
				TargetRange = InputRange.ZeroToOne,
				IgnoreInitialZeroValue = true
			};
		}

		// Token: 0x060024B2 RID: 9394 RVA: 0x000DAE08 File Offset: 0x000D9008
		protected static InputControlMapping DPadLeftMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Left",
				Target = InputControlType.DPadLeft,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B3 RID: 9395 RVA: 0x000DAE3F File Offset: 0x000D903F
		protected static InputControlMapping DPadRightMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Right",
				Target = InputControlType.DPadRight,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000DAE76 File Offset: 0x000D9076
		protected static InputControlMapping DPadUpMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Up",
				Target = InputControlType.DPadUp,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000DAEAD File Offset: 0x000D90AD
		protected static InputControlMapping DPadDownMapping(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Down",
				Target = InputControlType.DPadDown,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B6 RID: 9398 RVA: 0x000DAEE4 File Offset: 0x000D90E4
		protected static InputControlMapping DPadUpMapping2(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Up",
				Target = InputControlType.DPadUp,
				Source = analog,
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060024B7 RID: 9399 RVA: 0x000DAF1B File Offset: 0x000D911B
		protected static InputControlMapping DPadDownMapping2(InputControlSource analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Down",
				Target = InputControlType.DPadDown,
				Source = analog,
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x04001E5A RID: 7770
		protected string[] JoystickNames;

		// Token: 0x04001E5B RID: 7771
		protected string[] JoystickRegex;

		// Token: 0x04001E5C RID: 7772
		protected string LastResortRegex;

		// Token: 0x04001E5F RID: 7775
		protected static InputControlSource Button0 = UnityInputDeviceProfile.Button(0);

		// Token: 0x04001E60 RID: 7776
		protected static InputControlSource Button1 = UnityInputDeviceProfile.Button(1);

		// Token: 0x04001E61 RID: 7777
		protected static InputControlSource Button2 = UnityInputDeviceProfile.Button(2);

		// Token: 0x04001E62 RID: 7778
		protected static InputControlSource Button3 = UnityInputDeviceProfile.Button(3);

		// Token: 0x04001E63 RID: 7779
		protected static InputControlSource Button4 = UnityInputDeviceProfile.Button(4);

		// Token: 0x04001E64 RID: 7780
		protected static InputControlSource Button5 = UnityInputDeviceProfile.Button(5);

		// Token: 0x04001E65 RID: 7781
		protected static InputControlSource Button6 = UnityInputDeviceProfile.Button(6);

		// Token: 0x04001E66 RID: 7782
		protected static InputControlSource Button7 = UnityInputDeviceProfile.Button(7);

		// Token: 0x04001E67 RID: 7783
		protected static InputControlSource Button8 = UnityInputDeviceProfile.Button(8);

		// Token: 0x04001E68 RID: 7784
		protected static InputControlSource Button9 = UnityInputDeviceProfile.Button(9);

		// Token: 0x04001E69 RID: 7785
		protected static InputControlSource Button10 = UnityInputDeviceProfile.Button(10);

		// Token: 0x04001E6A RID: 7786
		protected static InputControlSource Button11 = UnityInputDeviceProfile.Button(11);

		// Token: 0x04001E6B RID: 7787
		protected static InputControlSource Button12 = UnityInputDeviceProfile.Button(12);

		// Token: 0x04001E6C RID: 7788
		protected static InputControlSource Button13 = UnityInputDeviceProfile.Button(13);

		// Token: 0x04001E6D RID: 7789
		protected static InputControlSource Button14 = UnityInputDeviceProfile.Button(14);

		// Token: 0x04001E6E RID: 7790
		protected static InputControlSource Button15 = UnityInputDeviceProfile.Button(15);

		// Token: 0x04001E6F RID: 7791
		protected static InputControlSource Button16 = UnityInputDeviceProfile.Button(16);

		// Token: 0x04001E70 RID: 7792
		protected static InputControlSource Button17 = UnityInputDeviceProfile.Button(17);

		// Token: 0x04001E71 RID: 7793
		protected static InputControlSource Button18 = UnityInputDeviceProfile.Button(18);

		// Token: 0x04001E72 RID: 7794
		protected static InputControlSource Button19 = UnityInputDeviceProfile.Button(19);

		// Token: 0x04001E73 RID: 7795
		protected static InputControlSource Analog0 = UnityInputDeviceProfile.Analog(0);

		// Token: 0x04001E74 RID: 7796
		protected static InputControlSource Analog1 = UnityInputDeviceProfile.Analog(1);

		// Token: 0x04001E75 RID: 7797
		protected static InputControlSource Analog2 = UnityInputDeviceProfile.Analog(2);

		// Token: 0x04001E76 RID: 7798
		protected static InputControlSource Analog3 = UnityInputDeviceProfile.Analog(3);

		// Token: 0x04001E77 RID: 7799
		protected static InputControlSource Analog4 = UnityInputDeviceProfile.Analog(4);

		// Token: 0x04001E78 RID: 7800
		protected static InputControlSource Analog5 = UnityInputDeviceProfile.Analog(5);

		// Token: 0x04001E79 RID: 7801
		protected static InputControlSource Analog6 = UnityInputDeviceProfile.Analog(6);

		// Token: 0x04001E7A RID: 7802
		protected static InputControlSource Analog7 = UnityInputDeviceProfile.Analog(7);

		// Token: 0x04001E7B RID: 7803
		protected static InputControlSource Analog8 = UnityInputDeviceProfile.Analog(8);

		// Token: 0x04001E7C RID: 7804
		protected static InputControlSource Analog9 = UnityInputDeviceProfile.Analog(9);

		// Token: 0x04001E7D RID: 7805
		protected static InputControlSource Analog10 = UnityInputDeviceProfile.Analog(10);

		// Token: 0x04001E7E RID: 7806
		protected static InputControlSource Analog11 = UnityInputDeviceProfile.Analog(11);

		// Token: 0x04001E7F RID: 7807
		protected static InputControlSource Analog12 = UnityInputDeviceProfile.Analog(12);

		// Token: 0x04001E80 RID: 7808
		protected static InputControlSource Analog13 = UnityInputDeviceProfile.Analog(13);

		// Token: 0x04001E81 RID: 7809
		protected static InputControlSource Analog14 = UnityInputDeviceProfile.Analog(14);

		// Token: 0x04001E82 RID: 7810
		protected static InputControlSource Analog15 = UnityInputDeviceProfile.Analog(15);

		// Token: 0x04001E83 RID: 7811
		protected static InputControlSource Analog16 = UnityInputDeviceProfile.Analog(16);

		// Token: 0x04001E84 RID: 7812
		protected static InputControlSource Analog17 = UnityInputDeviceProfile.Analog(17);

		// Token: 0x04001E85 RID: 7813
		protected static InputControlSource Analog18 = UnityInputDeviceProfile.Analog(18);

		// Token: 0x04001E86 RID: 7814
		protected static InputControlSource Analog19 = UnityInputDeviceProfile.Analog(19);

		// Token: 0x04001E87 RID: 7815
		protected static InputControlSource MenuKey = new UnityKeyCodeSource(new KeyCode[] { KeyCode.Menu });

		// Token: 0x04001E88 RID: 7816
		protected static InputControlSource EscapeKey = new UnityKeyCodeSource(new KeyCode[] { KeyCode.Escape });

		// Token: 0x04001E89 RID: 7817
		protected static InputControlSource MouseButton0 = new UnityMouseButtonSource(0);

		// Token: 0x04001E8A RID: 7818
		protected static InputControlSource MouseButton1 = new UnityMouseButtonSource(1);

		// Token: 0x04001E8B RID: 7819
		protected static InputControlSource MouseButton2 = new UnityMouseButtonSource(2);

		// Token: 0x04001E8C RID: 7820
		protected static InputControlSource MouseXAxis = new UnityMouseAxisSource("x");

		// Token: 0x04001E8D RID: 7821
		protected static InputControlSource MouseYAxis = new UnityMouseAxisSource("y");

		// Token: 0x04001E8E RID: 7822
		protected static InputControlSource MouseScrollWheel = new UnityMouseAxisSource("z");
	}
}
