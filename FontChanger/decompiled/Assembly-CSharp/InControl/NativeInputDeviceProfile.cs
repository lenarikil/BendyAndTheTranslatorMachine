using System;

namespace InControl
{
	// Token: 0x0200031C RID: 796
	public abstract class NativeInputDeviceProfile : InputDeviceProfile
	{
		// Token: 0x060022DA RID: 8922 RVA: 0x000BCAAB File Offset: 0x000BACAB
		public NativeInputDeviceProfile()
		{
			base.Sensitivity = 1f;
			base.LowerDeadZone = 0.2f;
			base.UpperDeadZone = 0.9f;
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x000BCAD4 File Offset: 0x000BACD4
		internal bool Matches(NativeDeviceInfo deviceInfo)
		{
			return this.Matches(deviceInfo, this.Matchers);
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000BCAE3 File Offset: 0x000BACE3
		internal bool LastResortMatches(NativeDeviceInfo deviceInfo)
		{
			return this.Matches(deviceInfo, this.LastResortMatchers);
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000BCAF4 File Offset: 0x000BACF4
		private bool Matches(NativeDeviceInfo deviceInfo, NativeInputDeviceMatcher[] matchers)
		{
			if (this.Matchers != null)
			{
				int num = this.Matchers.Length;
				for (int i = 0; i < num; i++)
				{
					if (this.Matchers[i].Matches(deviceInfo))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000BCB31 File Offset: 0x000BAD31
		protected static InputControlSource Button(int index)
		{
			return new NativeButtonSource(index);
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000BCB39 File Offset: 0x000BAD39
		protected static InputControlSource Analog(int index)
		{
			return new NativeAnalogSource(index);
		}

		// Token: 0x060022E0 RID: 8928 RVA: 0x000BCB41 File Offset: 0x000BAD41
		protected static InputControlMapping LeftStickLeftMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Left",
				Target = InputControlType.LeftStickLeft,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E1 RID: 8929 RVA: 0x000BCB7C File Offset: 0x000BAD7C
		protected static InputControlMapping LeftStickRightMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Right",
				Target = InputControlType.LeftStickRight,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E2 RID: 8930 RVA: 0x000BCBB7 File Offset: 0x000BADB7
		protected static InputControlMapping LeftStickUpMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Up",
				Target = InputControlType.LeftStickUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E3 RID: 8931 RVA: 0x000BCBF2 File Offset: 0x000BADF2
		protected static InputControlMapping LeftStickDownMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Down",
				Target = InputControlType.LeftStickDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E4 RID: 8932 RVA: 0x000BCC2D File Offset: 0x000BAE2D
		protected static InputControlMapping LeftStickUpMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Up",
				Target = InputControlType.LeftStickUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E5 RID: 8933 RVA: 0x000BCC68 File Offset: 0x000BAE68
		protected static InputControlMapping LeftStickDownMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Stick Down",
				Target = InputControlType.LeftStickDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E6 RID: 8934 RVA: 0x000BCCA3 File Offset: 0x000BAEA3
		protected static InputControlMapping RightStickLeftMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Left",
				Target = InputControlType.RightStickLeft,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E7 RID: 8935 RVA: 0x000BCCDE File Offset: 0x000BAEDE
		protected static InputControlMapping RightStickRightMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Right",
				Target = InputControlType.RightStickRight,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E8 RID: 8936 RVA: 0x000BCD1A File Offset: 0x000BAF1A
		protected static InputControlMapping RightStickUpMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Up",
				Target = InputControlType.RightStickUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022E9 RID: 8937 RVA: 0x000BCD55 File Offset: 0x000BAF55
		protected static InputControlMapping RightStickDownMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Down",
				Target = InputControlType.RightStickDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022EA RID: 8938 RVA: 0x000BCD90 File Offset: 0x000BAF90
		protected static InputControlMapping RightStickUpMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Up",
				Target = InputControlType.RightStickUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022EB RID: 8939 RVA: 0x000BCDCB File Offset: 0x000BAFCB
		protected static InputControlMapping RightStickDownMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Stick Down",
				Target = InputControlType.RightStickDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022EC RID: 8940 RVA: 0x000BCE08 File Offset: 0x000BB008
		protected static InputControlMapping LeftTriggerMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Left Trigger",
				Target = InputControlType.LeftTrigger,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.MinusOneToOne,
				TargetRange = InputRange.ZeroToOne,
				IgnoreInitialZeroValue = true
			};
		}

		// Token: 0x060022ED RID: 8941 RVA: 0x000BCE58 File Offset: 0x000BB058
		protected static InputControlMapping RightTriggerMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "Right Trigger",
				Target = InputControlType.RightTrigger,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.MinusOneToOne,
				TargetRange = InputRange.ZeroToOne,
				IgnoreInitialZeroValue = true
			};
		}

		// Token: 0x060022EE RID: 8942 RVA: 0x000BCEA6 File Offset: 0x000BB0A6
		protected static InputControlMapping DPadLeftMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Left",
				Target = InputControlType.DPadLeft,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022EF RID: 8943 RVA: 0x000BCEE2 File Offset: 0x000BB0E2
		protected static InputControlMapping DPadRightMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Right",
				Target = InputControlType.DPadRight,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022F0 RID: 8944 RVA: 0x000BCF1E File Offset: 0x000BB11E
		protected static InputControlMapping DPadUpMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Up",
				Target = InputControlType.DPadUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022F1 RID: 8945 RVA: 0x000BCF5A File Offset: 0x000BB15A
		protected static InputControlMapping DPadDownMapping(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Down",
				Target = InputControlType.DPadDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022F2 RID: 8946 RVA: 0x000BCF96 File Offset: 0x000BB196
		protected static InputControlMapping DPadUpMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Up",
				Target = InputControlType.DPadUp,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x060022F3 RID: 8947 RVA: 0x000BCFD2 File Offset: 0x000BB1D2
		protected static InputControlMapping DPadDownMapping2(int analog)
		{
			return new InputControlMapping
			{
				Handle = "DPad Down",
				Target = InputControlType.DPadDown,
				Source = NativeInputDeviceProfile.Analog(analog),
				SourceRange = InputRange.ZeroToMinusOne,
				TargetRange = InputRange.ZeroToOne
			};
		}

		// Token: 0x04001D8E RID: 7566
		public NativeInputDeviceMatcher[] Matchers;

		// Token: 0x04001D8F RID: 7567
		public NativeInputDeviceMatcher[] LastResortMatchers;
	}
}
