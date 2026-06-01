using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

namespace InControl
{
	// Token: 0x0200030C RID: 780
	public class InputDevice
	{
		// Token: 0x17000367 RID: 871
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x000B8799 File Offset: 0x000B6999
		// (set) Token: 0x06002188 RID: 8584 RVA: 0x000B87A1 File Offset: 0x000B69A1
		public string Name { get; protected set; }

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x000B87AA File Offset: 0x000B69AA
		// (set) Token: 0x0600218A RID: 8586 RVA: 0x000B87B2 File Offset: 0x000B69B2
		public string Meta { get; protected set; }

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x000B87BB File Offset: 0x000B69BB
		// (set) Token: 0x0600218C RID: 8588 RVA: 0x000B87C3 File Offset: 0x000B69C3
		public int SortOrder { get; protected set; }

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x000B87CC File Offset: 0x000B69CC
		// (set) Token: 0x0600218E RID: 8590 RVA: 0x000B87D4 File Offset: 0x000B69D4
		public InputDeviceClass DeviceClass { get; protected set; }

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x000B87DD File Offset: 0x000B69DD
		// (set) Token: 0x06002190 RID: 8592 RVA: 0x000B87E5 File Offset: 0x000B69E5
		public InputDeviceStyle DeviceStyle { get; protected set; }

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x000B87EE File Offset: 0x000B69EE
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x000B87F6 File Offset: 0x000B69F6
		public Guid GUID { get; private set; }

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x000B87FF File Offset: 0x000B69FF
		// (set) Token: 0x06002194 RID: 8596 RVA: 0x000B8807 File Offset: 0x000B6A07
		public ulong LastInputTick { get; private set; }

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x000B8810 File Offset: 0x000B6A10
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x000B8818 File Offset: 0x000B6A18
		public bool IsActive { get; private set; }

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x000B8821 File Offset: 0x000B6A21
		// (set) Token: 0x06002198 RID: 8600 RVA: 0x000B8829 File Offset: 0x000B6A29
		public bool IsAttached { get; private set; }

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x06002199 RID: 8601 RVA: 0x000B8832 File Offset: 0x000B6A32
		// (set) Token: 0x0600219A RID: 8602 RVA: 0x000B883A File Offset: 0x000B6A3A
		private protected bool RawSticks { protected get; private set; }

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x000B8843 File Offset: 0x000B6A43
		// (set) Token: 0x0600219C RID: 8604 RVA: 0x000B884B File Offset: 0x000B6A4B
		public ReadOnlyCollection<InputControl> Controls { get; protected set; }

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x000B8854 File Offset: 0x000B6A54
		// (set) Token: 0x0600219E RID: 8606 RVA: 0x000B885C File Offset: 0x000B6A5C
		private protected InputControl[] ControlsByTarget { protected get; private set; }

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x000B8865 File Offset: 0x000B6A65
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x000B886D File Offset: 0x000B6A6D
		public TwoAxisInputControl LeftStick { get; private set; }

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x000B8876 File Offset: 0x000B6A76
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x000B887E File Offset: 0x000B6A7E
		public TwoAxisInputControl RightStick { get; private set; }

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x000B8887 File Offset: 0x000B6A87
		// (set) Token: 0x060021A4 RID: 8612 RVA: 0x000B888F File Offset: 0x000B6A8F
		public TwoAxisInputControl DPad { get; private set; }

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000B8898 File Offset: 0x000B6A98
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x000B88A0 File Offset: 0x000B6AA0
		protected InputDevice.AnalogSnapshotEntry[] AnalogSnapshot { get; set; }

		// Token: 0x060021A7 RID: 8615 RVA: 0x000B88A9 File Offset: 0x000B6AA9
		public InputDevice()
			: this("")
		{
		}

		// Token: 0x060021A8 RID: 8616 RVA: 0x000B88B6 File Offset: 0x000B6AB6
		public InputDevice(string name)
			: this(name, false)
		{
		}

		// Token: 0x060021A9 RID: 8617 RVA: 0x000B88C0 File Offset: 0x000B6AC0
		public InputDevice(string name, bool rawSticks)
		{
			this.Name = name;
			this.RawSticks = rawSticks;
			this.Meta = "";
			this.GUID = Guid.NewGuid();
			this.LastInputTick = 0UL;
			this.SortOrder = int.MaxValue;
			this.DeviceClass = InputDeviceClass.Unknown;
			this.DeviceStyle = InputDeviceStyle.Unknown;
			this.Passive = false;
			this.ControlsByTarget = new InputControl[521];
			this.controls = new List<InputControl>(32);
			this.Controls = new ReadOnlyCollection<InputControl>(this.controls);
			this.RemoveAliasControls();
		}

		// Token: 0x060021AA RID: 8618 RVA: 0x000B8953 File Offset: 0x000B6B53
		internal void OnAttached()
		{
			this.IsAttached = true;
			this.AddAliasControls();
		}

		// Token: 0x060021AB RID: 8619 RVA: 0x000B8962 File Offset: 0x000B6B62
		internal void OnDetached()
		{
			this.IsAttached = false;
			this.StopVibration();
			this.RemoveAliasControls();
		}

		// Token: 0x060021AC RID: 8620 RVA: 0x000B8978 File Offset: 0x000B6B78
		private void AddAliasControls()
		{
			this.RemoveAliasControls();
			if (this.IsKnown)
			{
				this.LeftStick = new TwoAxisInputControl();
				this.RightStick = new TwoAxisInputControl();
				this.DPad = new TwoAxisInputControl();
				this.DPad.DeadZoneFunc = new DeadZoneFunc(DeadZone.Separate);
				this.AddControl(InputControlType.LeftStickX, "Left Stick X");
				this.AddControl(InputControlType.LeftStickY, "Left Stick Y");
				this.AddControl(InputControlType.RightStickX, "Right Stick X");
				this.AddControl(InputControlType.RightStickY, "Right Stick Y");
				this.AddControl(InputControlType.DPadX, "DPad X");
				this.AddControl(InputControlType.DPadY, "DPad Y");
				this.AddControl(InputControlType.Command, "Command");
				this.ExpireControlCache();
			}
		}

		// Token: 0x060021AD RID: 8621 RVA: 0x000B8A4C File Offset: 0x000B6C4C
		private void RemoveAliasControls()
		{
			this.LeftStick = TwoAxisInputControl.Null;
			this.RightStick = TwoAxisInputControl.Null;
			this.DPad = TwoAxisInputControl.Null;
			this.RemoveControl(InputControlType.LeftStickX);
			this.RemoveControl(InputControlType.LeftStickY);
			this.RemoveControl(InputControlType.RightStickX);
			this.RemoveControl(InputControlType.RightStickY);
			this.RemoveControl(InputControlType.DPadX);
			this.RemoveControl(InputControlType.DPadY);
			this.RemoveControl(InputControlType.Command);
			this.ExpireControlCache();
		}

		// Token: 0x060021AE RID: 8622 RVA: 0x000B8ACD File Offset: 0x000B6CCD
		protected void ClearControls()
		{
			Array.Clear(this.ControlsByTarget, 0, this.ControlsByTarget.Length);
			this.controls.Clear();
			this.ExpireControlCache();
		}

		// Token: 0x060021AF RID: 8623 RVA: 0x000B8AF4 File Offset: 0x000B6CF4
		public bool HasControl(InputControlType controlType)
		{
			return this.ControlsByTarget[(int)controlType] != null;
		}

		// Token: 0x060021B0 RID: 8624 RVA: 0x000B8B01 File Offset: 0x000B6D01
		public InputControl GetControl(InputControlType controlType)
		{
			return this.ControlsByTarget[(int)controlType] ?? InputControl.Null;
		}

		// Token: 0x17000377 RID: 887
		public InputControl this[InputControlType controlType]
		{
			get
			{
				return this.GetControl(controlType);
			}
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000B8B1D File Offset: 0x000B6D1D
		public static InputControlType GetInputControlTypeByName(string inputControlName)
		{
			return (InputControlType)Enum.Parse(typeof(InputControlType), inputControlName);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000B8B34 File Offset: 0x000B6D34
		public InputControl GetControlByName(string controlName)
		{
			InputControlType inputControlTypeByName = InputDevice.GetInputControlTypeByName(controlName);
			return this.GetControl(inputControlTypeByName);
		}

		// Token: 0x060021B4 RID: 8628 RVA: 0x000B8B50 File Offset: 0x000B6D50
		public InputControl AddControl(InputControlType controlType, string handle)
		{
			InputControl inputControl = this.ControlsByTarget[(int)controlType];
			if (inputControl == null)
			{
				inputControl = new InputControl(handle, controlType);
				this.ControlsByTarget[(int)controlType] = inputControl;
				this.controls.Add(inputControl);
				this.ExpireControlCache();
			}
			return inputControl;
		}

		// Token: 0x060021B5 RID: 8629 RVA: 0x000B8B8D File Offset: 0x000B6D8D
		public InputControl AddControl(InputControlType controlType, string handle, float lowerDeadZone, float upperDeadZone)
		{
			InputControl inputControl = this.AddControl(controlType, handle);
			inputControl.LowerDeadZone = lowerDeadZone;
			inputControl.UpperDeadZone = upperDeadZone;
			return inputControl;
		}

		// Token: 0x060021B6 RID: 8630 RVA: 0x000B8BA8 File Offset: 0x000B6DA8
		private void RemoveControl(InputControlType controlType)
		{
			InputControl inputControl = this.ControlsByTarget[(int)controlType];
			if (inputControl != null)
			{
				this.ControlsByTarget[(int)controlType] = null;
				this.controls.Remove(inputControl);
				this.ExpireControlCache();
			}
		}

		// Token: 0x060021B7 RID: 8631 RVA: 0x000B8BE0 File Offset: 0x000B6DE0
		public void ClearInputState()
		{
			this.LeftStick.ClearInputState();
			this.RightStick.ClearInputState();
			this.DPad.ClearInputState();
			int count = this.Controls.Count;
			for (int i = 0; i < count; i++)
			{
				InputControl inputControl = this.Controls[i];
				if (inputControl != null)
				{
					inputControl.ClearInputState();
				}
			}
		}

		// Token: 0x060021B8 RID: 8632 RVA: 0x000B8C3C File Offset: 0x000B6E3C
		protected void UpdateWithState(InputControlType controlType, bool state, ulong updateTick, float deltaTime)
		{
			this.GetControl(controlType).UpdateWithState(state, updateTick, deltaTime);
		}

		// Token: 0x060021B9 RID: 8633 RVA: 0x000B8C4F File Offset: 0x000B6E4F
		protected void UpdateWithValue(InputControlType controlType, float value, ulong updateTick, float deltaTime)
		{
			this.GetControl(controlType).UpdateWithValue(value, updateTick, deltaTime);
		}

		// Token: 0x060021BA RID: 8634 RVA: 0x000B8C64 File Offset: 0x000B6E64
		internal void UpdateLeftStickWithValue(Vector2 value, ulong updateTick, float deltaTime)
		{
			this.LeftStickLeft.UpdateWithValue(Mathf.Max(0f, -value.x), updateTick, deltaTime);
			this.LeftStickRight.UpdateWithValue(Mathf.Max(0f, value.x), updateTick, deltaTime);
			if (InputManager.InvertYAxis)
			{
				this.LeftStickUp.UpdateWithValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
				this.LeftStickDown.UpdateWithValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
				return;
			}
			this.LeftStickUp.UpdateWithValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
			this.LeftStickDown.UpdateWithValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000B8D30 File Offset: 0x000B6F30
		internal void UpdateLeftStickWithRawValue(Vector2 value, ulong updateTick, float deltaTime)
		{
			this.LeftStickLeft.UpdateWithRawValue(Mathf.Max(0f, -value.x), updateTick, deltaTime);
			this.LeftStickRight.UpdateWithRawValue(Mathf.Max(0f, value.x), updateTick, deltaTime);
			if (InputManager.InvertYAxis)
			{
				this.LeftStickUp.UpdateWithRawValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
				this.LeftStickDown.UpdateWithRawValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
				return;
			}
			this.LeftStickUp.UpdateWithRawValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
			this.LeftStickDown.UpdateWithRawValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
		}

		// Token: 0x060021BC RID: 8636 RVA: 0x000B8DFC File Offset: 0x000B6FFC
		internal void CommitLeftStick()
		{
			this.LeftStickUp.Commit();
			this.LeftStickDown.Commit();
			this.LeftStickLeft.Commit();
			this.LeftStickRight.Commit();
		}

		// Token: 0x060021BD RID: 8637 RVA: 0x000B8E2C File Offset: 0x000B702C
		internal void UpdateRightStickWithValue(Vector2 value, ulong updateTick, float deltaTime)
		{
			this.RightStickLeft.UpdateWithValue(Mathf.Max(0f, -value.x), updateTick, deltaTime);
			this.RightStickRight.UpdateWithValue(Mathf.Max(0f, value.x), updateTick, deltaTime);
			if (InputManager.InvertYAxis)
			{
				this.RightStickUp.UpdateWithValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
				this.RightStickDown.UpdateWithValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
				return;
			}
			this.RightStickUp.UpdateWithValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
			this.RightStickDown.UpdateWithValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
		}

		// Token: 0x060021BE RID: 8638 RVA: 0x000B8EF8 File Offset: 0x000B70F8
		internal void UpdateRightStickWithRawValue(Vector2 value, ulong updateTick, float deltaTime)
		{
			this.RightStickLeft.UpdateWithRawValue(Mathf.Max(0f, -value.x), updateTick, deltaTime);
			this.RightStickRight.UpdateWithRawValue(Mathf.Max(0f, value.x), updateTick, deltaTime);
			if (InputManager.InvertYAxis)
			{
				this.RightStickUp.UpdateWithRawValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
				this.RightStickDown.UpdateWithRawValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
				return;
			}
			this.RightStickUp.UpdateWithRawValue(Mathf.Max(0f, value.y), updateTick, deltaTime);
			this.RightStickDown.UpdateWithRawValue(Mathf.Max(0f, -value.y), updateTick, deltaTime);
		}

		// Token: 0x060021BF RID: 8639 RVA: 0x000B8FC4 File Offset: 0x000B71C4
		internal void CommitRightStick()
		{
			this.RightStickUp.Commit();
			this.RightStickDown.Commit();
			this.RightStickLeft.Commit();
			this.RightStickRight.Commit();
		}

		// Token: 0x060021C0 RID: 8640 RVA: 0x000B8FF2 File Offset: 0x000B71F2
		public virtual void Update(ulong updateTick, float deltaTime)
		{
		}

		// Token: 0x060021C1 RID: 8641 RVA: 0x000B8FF4 File Offset: 0x000B71F4
		private void ProcessLeftStick(ulong updateTick, float deltaTime)
		{
			float num = Utility.ValueFromSides(this.LeftStickLeft.NextRawValue, this.LeftStickRight.NextRawValue);
			float num2 = Utility.ValueFromSides(this.LeftStickDown.NextRawValue, this.LeftStickUp.NextRawValue, InputManager.InvertYAxis);
			Vector2 vector;
			if (this.RawSticks || this.LeftStickLeft.Raw || this.LeftStickRight.Raw || this.LeftStickUp.Raw || this.LeftStickDown.Raw)
			{
				vector = new Vector2(num, num2);
			}
			else
			{
				float num3 = Utility.Max(this.LeftStickLeft.LowerDeadZone, this.LeftStickRight.LowerDeadZone, this.LeftStickUp.LowerDeadZone, this.LeftStickDown.LowerDeadZone);
				float num4 = Utility.Min(this.LeftStickLeft.UpperDeadZone, this.LeftStickRight.UpperDeadZone, this.LeftStickUp.UpperDeadZone, this.LeftStickDown.UpperDeadZone);
				vector = this.LeftStick.DeadZoneFunc(num, num2, num3, num4);
			}
			this.LeftStick.Raw = true;
			this.LeftStick.UpdateWithAxes(vector.x, vector.y, updateTick, deltaTime);
			this.LeftStickX.Raw = true;
			this.LeftStickX.CommitWithValue(vector.x, updateTick, deltaTime);
			this.LeftStickY.Raw = true;
			this.LeftStickY.CommitWithValue(vector.y, updateTick, deltaTime);
			this.LeftStickLeft.SetValue(this.LeftStick.Left.Value, updateTick);
			this.LeftStickRight.SetValue(this.LeftStick.Right.Value, updateTick);
			this.LeftStickUp.SetValue(this.LeftStick.Up.Value, updateTick);
			this.LeftStickDown.SetValue(this.LeftStick.Down.Value, updateTick);
		}

		// Token: 0x060021C2 RID: 8642 RVA: 0x000B91D4 File Offset: 0x000B73D4
		private void ProcessRightStick(ulong updateTick, float deltaTime)
		{
			float num = Utility.ValueFromSides(this.RightStickLeft.NextRawValue, this.RightStickRight.NextRawValue);
			float num2 = Utility.ValueFromSides(this.RightStickDown.NextRawValue, this.RightStickUp.NextRawValue, InputManager.InvertYAxis);
			Vector2 vector;
			if (this.RawSticks || this.RightStickLeft.Raw || this.RightStickRight.Raw || this.RightStickUp.Raw || this.RightStickDown.Raw)
			{
				vector = new Vector2(num, num2);
			}
			else
			{
				float num3 = Utility.Max(this.RightStickLeft.LowerDeadZone, this.RightStickRight.LowerDeadZone, this.RightStickUp.LowerDeadZone, this.RightStickDown.LowerDeadZone);
				float num4 = Utility.Min(this.RightStickLeft.UpperDeadZone, this.RightStickRight.UpperDeadZone, this.RightStickUp.UpperDeadZone, this.RightStickDown.UpperDeadZone);
				vector = this.RightStick.DeadZoneFunc(num, num2, num3, num4);
			}
			this.RightStick.Raw = true;
			this.RightStick.UpdateWithAxes(vector.x, vector.y, updateTick, deltaTime);
			this.RightStickX.Raw = true;
			this.RightStickX.CommitWithValue(vector.x, updateTick, deltaTime);
			this.RightStickY.Raw = true;
			this.RightStickY.CommitWithValue(vector.y, updateTick, deltaTime);
			this.RightStickLeft.SetValue(this.RightStick.Left.Value, updateTick);
			this.RightStickRight.SetValue(this.RightStick.Right.Value, updateTick);
			this.RightStickUp.SetValue(this.RightStick.Up.Value, updateTick);
			this.RightStickDown.SetValue(this.RightStick.Down.Value, updateTick);
		}

		// Token: 0x060021C3 RID: 8643 RVA: 0x000B93B4 File Offset: 0x000B75B4
		private void ProcessDPad(ulong updateTick, float deltaTime)
		{
			float num = Utility.ValueFromSides(this.DPadLeft.NextRawValue, this.DPadRight.NextRawValue);
			float num2 = Utility.ValueFromSides(this.DPadDown.NextRawValue, this.DPadUp.NextRawValue, InputManager.InvertYAxis);
			Vector2 vector;
			if (this.RawSticks || this.DPadLeft.Raw || this.DPadRight.Raw || this.DPadUp.Raw || this.DPadDown.Raw)
			{
				vector = new Vector2(num, num2);
			}
			else
			{
				float num3 = Utility.Max(this.DPadLeft.LowerDeadZone, this.DPadRight.LowerDeadZone, this.DPadUp.LowerDeadZone, this.DPadDown.LowerDeadZone);
				float num4 = Utility.Min(this.DPadLeft.UpperDeadZone, this.DPadRight.UpperDeadZone, this.DPadUp.UpperDeadZone, this.DPadDown.UpperDeadZone);
				vector = this.DPad.DeadZoneFunc(num, num2, num3, num4);
			}
			this.DPad.Raw = true;
			this.DPad.UpdateWithAxes(vector.x, vector.y, updateTick, deltaTime);
			this.DPadX.Raw = true;
			this.DPadX.CommitWithValue(vector.x, updateTick, deltaTime);
			this.DPadY.Raw = true;
			this.DPadY.CommitWithValue(vector.y, updateTick, deltaTime);
			this.DPadLeft.SetValue(this.DPad.Left.Value, updateTick);
			this.DPadRight.SetValue(this.DPad.Right.Value, updateTick);
			this.DPadUp.SetValue(this.DPad.Up.Value, updateTick);
			this.DPadDown.SetValue(this.DPad.Down.Value, updateTick);
		}

		// Token: 0x060021C4 RID: 8644 RVA: 0x000B9594 File Offset: 0x000B7794
		public void Commit(ulong updateTick, float deltaTime)
		{
			if (this.IsKnown)
			{
				this.ProcessLeftStick(updateTick, deltaTime);
				this.ProcessRightStick(updateTick, deltaTime);
				this.ProcessDPad(updateTick, deltaTime);
			}
			int count = this.Controls.Count;
			for (int i = 0; i < count; i++)
			{
				InputControl inputControl = this.Controls[i];
				if (inputControl != null)
				{
					inputControl.Commit();
				}
			}
			if (this.IsKnown)
			{
				bool flag = true;
				bool flag2 = false;
				for (int j = 100; j <= 113; j++)
				{
					InputControl inputControl2 = this.ControlsByTarget[j];
					if (inputControl2 != null && inputControl2.IsPressed)
					{
						flag2 = true;
						if (!inputControl2.Passive)
						{
							flag = false;
						}
					}
				}
				this.Command.Passive = flag;
				this.Command.CommitWithState(flag2, updateTick, deltaTime);
			}
			this.IsActive = false;
			for (int k = 0; k < count; k++)
			{
				InputControl inputControl3 = this.Controls[k];
				if (inputControl3 != null && inputControl3.HasInput && !inputControl3.Passive)
				{
					this.LastInputTick = updateTick;
					this.IsActive = true;
				}
			}
		}

		// Token: 0x060021C5 RID: 8645 RVA: 0x000B9699 File Offset: 0x000B7899
		public bool LastInputAfter(InputDevice device)
		{
			return device == null || this.LastInputTick > device.LastInputTick;
		}

		// Token: 0x060021C6 RID: 8646 RVA: 0x000B96AE File Offset: 0x000B78AE
		internal void RequestActivation()
		{
			this.LastInputTick = InputManager.CurrentTick;
			this.IsActive = true;
		}

		// Token: 0x060021C7 RID: 8647 RVA: 0x000B96C2 File Offset: 0x000B78C2
		public virtual void Vibrate(float leftMotor, float rightMotor)
		{
		}

		// Token: 0x060021C8 RID: 8648 RVA: 0x000B96C4 File Offset: 0x000B78C4
		public void Vibrate(float intensity)
		{
			this.Vibrate(intensity, intensity);
		}

		// Token: 0x060021C9 RID: 8649 RVA: 0x000B96CE File Offset: 0x000B78CE
		public void StopVibration()
		{
			this.Vibrate(0f);
		}

		// Token: 0x060021CA RID: 8650 RVA: 0x000B96DB File Offset: 0x000B78DB
		public virtual void SetLightColor(float red, float green, float blue)
		{
		}

		// Token: 0x060021CB RID: 8651 RVA: 0x000B96DD File Offset: 0x000B78DD
		public void SetLightColor(Color color)
		{
			this.SetLightColor(color.r * color.a, color.g * color.a, color.b * color.a);
		}

		// Token: 0x060021CC RID: 8652 RVA: 0x000B970C File Offset: 0x000B790C
		public virtual void SetLightFlash(float flashOnDuration, float flashOffDuration)
		{
		}

		// Token: 0x060021CD RID: 8653 RVA: 0x000B970E File Offset: 0x000B790E
		public void StopLightFlash()
		{
			this.SetLightFlash(1f, 0f);
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x060021CE RID: 8654 RVA: 0x000B9720 File Offset: 0x000B7920
		public virtual bool IsSupportedOnThisPlatform
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x060021CF RID: 8655 RVA: 0x000B9723 File Offset: 0x000B7923
		public virtual bool IsKnown
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x060021D0 RID: 8656 RVA: 0x000B9726 File Offset: 0x000B7926
		public bool IsUnknown
		{
			get
			{
				return !this.IsKnown;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060021D1 RID: 8657 RVA: 0x000B9731 File Offset: 0x000B7931
		[Obsolete("Use InputDevice.CommandIsPressed instead.", false)]
		public bool MenuIsPressed
		{
			get
			{
				return this.IsKnown && this.Command.IsPressed;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060021D2 RID: 8658 RVA: 0x000B9748 File Offset: 0x000B7948
		[Obsolete("Use InputDevice.CommandWasPressed instead.", false)]
		public bool MenuWasPressed
		{
			get
			{
				return this.IsKnown && this.Command.WasPressed;
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060021D3 RID: 8659 RVA: 0x000B975F File Offset: 0x000B795F
		[Obsolete("Use InputDevice.CommandWasReleased instead.", false)]
		public bool MenuWasReleased
		{
			get
			{
				return this.IsKnown && this.Command.WasReleased;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060021D4 RID: 8660 RVA: 0x000B9776 File Offset: 0x000B7976
		public bool CommandIsPressed
		{
			get
			{
				return this.IsKnown && this.Command.IsPressed;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060021D5 RID: 8661 RVA: 0x000B978D File Offset: 0x000B798D
		public bool CommandWasPressed
		{
			get
			{
				return this.IsKnown && this.Command.WasPressed;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060021D6 RID: 8662 RVA: 0x000B97A4 File Offset: 0x000B79A4
		public bool CommandWasReleased
		{
			get
			{
				return this.IsKnown && this.Command.WasReleased;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060021D7 RID: 8663 RVA: 0x000B97BC File Offset: 0x000B79BC
		public InputControl AnyButton
		{
			get
			{
				int count = this.Controls.Count;
				for (int i = 0; i < count; i++)
				{
					InputControl inputControl = this.Controls[i];
					if (inputControl != null && inputControl.IsButton && inputControl.IsPressed)
					{
						return inputControl;
					}
				}
				return InputControl.Null;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060021D8 RID: 8664 RVA: 0x000B9808 File Offset: 0x000B7A08
		public bool AnyButtonIsPressed
		{
			get
			{
				int count = this.Controls.Count;
				for (int i = 0; i < count; i++)
				{
					InputControl inputControl = this.Controls[i];
					if (inputControl != null && inputControl.IsButton && inputControl.IsPressed)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060021D9 RID: 8665 RVA: 0x000B9850 File Offset: 0x000B7A50
		public bool AnyButtonWasPressed
		{
			get
			{
				int count = this.Controls.Count;
				for (int i = 0; i < count; i++)
				{
					InputControl inputControl = this.Controls[i];
					if (inputControl != null && inputControl.IsButton && inputControl.WasPressed)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060021DA RID: 8666 RVA: 0x000B9898 File Offset: 0x000B7A98
		public bool AnyButtonWasReleased
		{
			get
			{
				int count = this.Controls.Count;
				for (int i = 0; i < count; i++)
				{
					InputControl inputControl = this.Controls[i];
					if (inputControl != null && inputControl.IsButton && inputControl.WasReleased)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060021DB RID: 8667 RVA: 0x000B98E0 File Offset: 0x000B7AE0
		public TwoAxisInputControl Direction
		{
			get
			{
				if (this.DPad.UpdateTick <= this.LeftStick.UpdateTick)
				{
					return this.LeftStick;
				}
				return this.DPad;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060021DC RID: 8668 RVA: 0x000B9908 File Offset: 0x000B7B08
		public InputControl LeftStickUp
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickUp) == null)
				{
					inputControl = (this.cachedLeftStickUp = this.GetControl(InputControlType.LeftStickUp));
				}
				return inputControl;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060021DD RID: 8669 RVA: 0x000B9930 File Offset: 0x000B7B30
		public InputControl LeftStickDown
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickDown) == null)
				{
					inputControl = (this.cachedLeftStickDown = this.GetControl(InputControlType.LeftStickDown));
				}
				return inputControl;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x060021DE RID: 8670 RVA: 0x000B9958 File Offset: 0x000B7B58
		public InputControl LeftStickLeft
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickLeft) == null)
				{
					inputControl = (this.cachedLeftStickLeft = this.GetControl(InputControlType.LeftStickLeft));
				}
				return inputControl;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x060021DF RID: 8671 RVA: 0x000B9980 File Offset: 0x000B7B80
		public InputControl LeftStickRight
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickRight) == null)
				{
					inputControl = (this.cachedLeftStickRight = this.GetControl(InputControlType.LeftStickRight));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x060021E0 RID: 8672 RVA: 0x000B99A8 File Offset: 0x000B7BA8
		public InputControl RightStickUp
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickUp) == null)
				{
					inputControl = (this.cachedRightStickUp = this.GetControl(InputControlType.RightStickUp));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x060021E1 RID: 8673 RVA: 0x000B99D0 File Offset: 0x000B7BD0
		public InputControl RightStickDown
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickDown) == null)
				{
					inputControl = (this.cachedRightStickDown = this.GetControl(InputControlType.RightStickDown));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x060021E2 RID: 8674 RVA: 0x000B99F8 File Offset: 0x000B7BF8
		public InputControl RightStickLeft
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickLeft) == null)
				{
					inputControl = (this.cachedRightStickLeft = this.GetControl(InputControlType.RightStickLeft));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x000B9A20 File Offset: 0x000B7C20
		public InputControl RightStickRight
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickRight) == null)
				{
					inputControl = (this.cachedRightStickRight = this.GetControl(InputControlType.RightStickRight));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x060021E4 RID: 8676 RVA: 0x000B9A48 File Offset: 0x000B7C48
		public InputControl DPadUp
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadUp) == null)
				{
					inputControl = (this.cachedDPadUp = this.GetControl(InputControlType.DPadUp));
				}
				return inputControl;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x060021E5 RID: 8677 RVA: 0x000B9A70 File Offset: 0x000B7C70
		public InputControl DPadDown
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadDown) == null)
				{
					inputControl = (this.cachedDPadDown = this.GetControl(InputControlType.DPadDown));
				}
				return inputControl;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x060021E6 RID: 8678 RVA: 0x000B9A98 File Offset: 0x000B7C98
		public InputControl DPadLeft
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadLeft) == null)
				{
					inputControl = (this.cachedDPadLeft = this.GetControl(InputControlType.DPadLeft));
				}
				return inputControl;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x060021E7 RID: 8679 RVA: 0x000B9AC0 File Offset: 0x000B7CC0
		public InputControl DPadRight
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadRight) == null)
				{
					inputControl = (this.cachedDPadRight = this.GetControl(InputControlType.DPadRight));
				}
				return inputControl;
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x060021E8 RID: 8680 RVA: 0x000B9AE8 File Offset: 0x000B7CE8
		public InputControl Action1
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedAction1) == null)
				{
					inputControl = (this.cachedAction1 = this.GetControl(InputControlType.Action1));
				}
				return inputControl;
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x060021E9 RID: 8681 RVA: 0x000B9B10 File Offset: 0x000B7D10
		public InputControl Action2
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedAction2) == null)
				{
					inputControl = (this.cachedAction2 = this.GetControl(InputControlType.Action2));
				}
				return inputControl;
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x060021EA RID: 8682 RVA: 0x000B9B38 File Offset: 0x000B7D38
		public InputControl Action3
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedAction3) == null)
				{
					inputControl = (this.cachedAction3 = this.GetControl(InputControlType.Action3));
				}
				return inputControl;
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x060021EB RID: 8683 RVA: 0x000B9B60 File Offset: 0x000B7D60
		public InputControl Action4
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedAction4) == null)
				{
					inputControl = (this.cachedAction4 = this.GetControl(InputControlType.Action4));
				}
				return inputControl;
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x060021EC RID: 8684 RVA: 0x000B9B88 File Offset: 0x000B7D88
		public InputControl LeftTrigger
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftTrigger) == null)
				{
					inputControl = (this.cachedLeftTrigger = this.GetControl(InputControlType.LeftTrigger));
				}
				return inputControl;
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x060021ED RID: 8685 RVA: 0x000B9BB0 File Offset: 0x000B7DB0
		public InputControl RightTrigger
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightTrigger) == null)
				{
					inputControl = (this.cachedRightTrigger = this.GetControl(InputControlType.RightTrigger));
				}
				return inputControl;
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x060021EE RID: 8686 RVA: 0x000B9BD8 File Offset: 0x000B7DD8
		public InputControl LeftBumper
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftBumper) == null)
				{
					inputControl = (this.cachedLeftBumper = this.GetControl(InputControlType.LeftBumper));
				}
				return inputControl;
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x060021EF RID: 8687 RVA: 0x000B9C00 File Offset: 0x000B7E00
		public InputControl RightBumper
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightBumper) == null)
				{
					inputControl = (this.cachedRightBumper = this.GetControl(InputControlType.RightBumper));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x060021F0 RID: 8688 RVA: 0x000B9C28 File Offset: 0x000B7E28
		public InputControl LeftStickButton
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickButton) == null)
				{
					inputControl = (this.cachedLeftStickButton = this.GetControl(InputControlType.LeftStickButton));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x060021F1 RID: 8689 RVA: 0x000B9C50 File Offset: 0x000B7E50
		public InputControl RightStickButton
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickButton) == null)
				{
					inputControl = (this.cachedRightStickButton = this.GetControl(InputControlType.RightStickButton));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000B9C78 File Offset: 0x000B7E78
		public InputControl LeftStickX
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickX) == null)
				{
					inputControl = (this.cachedLeftStickX = this.GetControl(InputControlType.LeftStickX));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000B9CA4 File Offset: 0x000B7EA4
		public InputControl LeftStickY
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedLeftStickY) == null)
				{
					inputControl = (this.cachedLeftStickY = this.GetControl(InputControlType.LeftStickY));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x060021F4 RID: 8692 RVA: 0x000B9CD0 File Offset: 0x000B7ED0
		public InputControl RightStickX
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickX) == null)
				{
					inputControl = (this.cachedRightStickX = this.GetControl(InputControlType.RightStickX));
				}
				return inputControl;
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x060021F5 RID: 8693 RVA: 0x000B9CFC File Offset: 0x000B7EFC
		public InputControl RightStickY
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedRightStickY) == null)
				{
					inputControl = (this.cachedRightStickY = this.GetControl(InputControlType.RightStickY));
				}
				return inputControl;
			}
		}

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x060021F6 RID: 8694 RVA: 0x000B9D28 File Offset: 0x000B7F28
		public InputControl DPadX
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadX) == null)
				{
					inputControl = (this.cachedDPadX = this.GetControl(InputControlType.DPadX));
				}
				return inputControl;
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x060021F7 RID: 8695 RVA: 0x000B9D54 File Offset: 0x000B7F54
		public InputControl DPadY
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedDPadY) == null)
				{
					inputControl = (this.cachedDPadY = this.GetControl(InputControlType.DPadY));
				}
				return inputControl;
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x060021F8 RID: 8696 RVA: 0x000B9D80 File Offset: 0x000B7F80
		public InputControl Command
		{
			get
			{
				InputControl inputControl;
				if ((inputControl = this.cachedCommand) == null)
				{
					inputControl = (this.cachedCommand = this.GetControl(InputControlType.Command));
				}
				return inputControl;
			}
		}

		// Token: 0x060021F9 RID: 8697 RVA: 0x000B9DAC File Offset: 0x000B7FAC
		private void ExpireControlCache()
		{
			this.cachedLeftStickUp = null;
			this.cachedLeftStickDown = null;
			this.cachedLeftStickLeft = null;
			this.cachedLeftStickRight = null;
			this.cachedRightStickUp = null;
			this.cachedRightStickDown = null;
			this.cachedRightStickLeft = null;
			this.cachedRightStickRight = null;
			this.cachedDPadUp = null;
			this.cachedDPadDown = null;
			this.cachedDPadLeft = null;
			this.cachedDPadRight = null;
			this.cachedAction1 = null;
			this.cachedAction2 = null;
			this.cachedAction3 = null;
			this.cachedAction4 = null;
			this.cachedLeftTrigger = null;
			this.cachedRightTrigger = null;
			this.cachedLeftBumper = null;
			this.cachedRightBumper = null;
			this.cachedLeftStickButton = null;
			this.cachedRightStickButton = null;
			this.cachedLeftStickX = null;
			this.cachedLeftStickY = null;
			this.cachedRightStickX = null;
			this.cachedRightStickY = null;
			this.cachedDPadX = null;
			this.cachedDPadY = null;
			this.cachedCommand = null;
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x060021FA RID: 8698 RVA: 0x000B9E84 File Offset: 0x000B8084
		internal virtual int NumUnknownAnalogs
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x000B9E87 File Offset: 0x000B8087
		internal virtual int NumUnknownButtons
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060021FC RID: 8700 RVA: 0x000B9E8A File Offset: 0x000B808A
		internal virtual bool ReadRawButtonState(int index)
		{
			return false;
		}

		// Token: 0x060021FD RID: 8701 RVA: 0x000B9E8D File Offset: 0x000B808D
		internal virtual float ReadRawAnalogValue(int index)
		{
			return 0f;
		}

		// Token: 0x060021FE RID: 8702 RVA: 0x000B9E94 File Offset: 0x000B8094
		internal void TakeSnapshot()
		{
			if (this.AnalogSnapshot == null)
			{
				this.AnalogSnapshot = new InputDevice.AnalogSnapshotEntry[this.NumUnknownAnalogs];
			}
			for (int i = 0; i < this.NumUnknownAnalogs; i++)
			{
				float num = Utility.ApplySnapping(this.ReadRawAnalogValue(i), 0.5f);
				this.AnalogSnapshot[i].value = num;
			}
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000B9EF0 File Offset: 0x000B80F0
		internal UnknownDeviceControl GetFirstPressedAnalog()
		{
			if (this.AnalogSnapshot != null)
			{
				for (int i = 0; i < this.NumUnknownAnalogs; i++)
				{
					InputControlType inputControlType = InputControlType.Analog0 + i;
					float num = Utility.ApplySnapping(this.ReadRawAnalogValue(i), 0.5f);
					float num2 = num - this.AnalogSnapshot[i].value;
					this.AnalogSnapshot[i].TrackMinMaxValue(num);
					if (num2 > 0.1f)
					{
						num2 = this.AnalogSnapshot[i].maxValue - this.AnalogSnapshot[i].value;
					}
					if (num2 < -0.1f)
					{
						num2 = this.AnalogSnapshot[i].minValue - this.AnalogSnapshot[i].value;
					}
					if (num2 > 1.9f)
					{
						return new UnknownDeviceControl(inputControlType, InputRangeType.MinusOneToOne);
					}
					if (num2 < -0.9f)
					{
						return new UnknownDeviceControl(inputControlType, InputRangeType.ZeroToMinusOne);
					}
					if (num2 > 0.9f)
					{
						return new UnknownDeviceControl(inputControlType, InputRangeType.ZeroToOne);
					}
				}
			}
			return UnknownDeviceControl.None;
		}

		// Token: 0x06002200 RID: 8704 RVA: 0x000B9FEC File Offset: 0x000B81EC
		internal UnknownDeviceControl GetFirstPressedButton()
		{
			for (int i = 0; i < this.NumUnknownButtons; i++)
			{
				if (this.ReadRawButtonState(i))
				{
					return new UnknownDeviceControl(InputControlType.Button0 + i, InputRangeType.ZeroToOne);
				}
			}
			return UnknownDeviceControl.None;
		}

		// Token: 0x04001CC4 RID: 7364
		public static readonly InputDevice Null = new InputDevice("None");

		// Token: 0x04001CCF RID: 7375
		private readonly List<InputControl> controls;

		// Token: 0x04001CD5 RID: 7381
		public bool Passive;

		// Token: 0x04001CD7 RID: 7383
		private InputControl cachedLeftStickUp;

		// Token: 0x04001CD8 RID: 7384
		private InputControl cachedLeftStickDown;

		// Token: 0x04001CD9 RID: 7385
		private InputControl cachedLeftStickLeft;

		// Token: 0x04001CDA RID: 7386
		private InputControl cachedLeftStickRight;

		// Token: 0x04001CDB RID: 7387
		private InputControl cachedRightStickUp;

		// Token: 0x04001CDC RID: 7388
		private InputControl cachedRightStickDown;

		// Token: 0x04001CDD RID: 7389
		private InputControl cachedRightStickLeft;

		// Token: 0x04001CDE RID: 7390
		private InputControl cachedRightStickRight;

		// Token: 0x04001CDF RID: 7391
		private InputControl cachedDPadUp;

		// Token: 0x04001CE0 RID: 7392
		private InputControl cachedDPadDown;

		// Token: 0x04001CE1 RID: 7393
		private InputControl cachedDPadLeft;

		// Token: 0x04001CE2 RID: 7394
		private InputControl cachedDPadRight;

		// Token: 0x04001CE3 RID: 7395
		private InputControl cachedAction1;

		// Token: 0x04001CE4 RID: 7396
		private InputControl cachedAction2;

		// Token: 0x04001CE5 RID: 7397
		private InputControl cachedAction3;

		// Token: 0x04001CE6 RID: 7398
		private InputControl cachedAction4;

		// Token: 0x04001CE7 RID: 7399
		private InputControl cachedLeftTrigger;

		// Token: 0x04001CE8 RID: 7400
		private InputControl cachedRightTrigger;

		// Token: 0x04001CE9 RID: 7401
		private InputControl cachedLeftBumper;

		// Token: 0x04001CEA RID: 7402
		private InputControl cachedRightBumper;

		// Token: 0x04001CEB RID: 7403
		private InputControl cachedLeftStickButton;

		// Token: 0x04001CEC RID: 7404
		private InputControl cachedRightStickButton;

		// Token: 0x04001CED RID: 7405
		private InputControl cachedLeftStickX;

		// Token: 0x04001CEE RID: 7406
		private InputControl cachedLeftStickY;

		// Token: 0x04001CEF RID: 7407
		private InputControl cachedRightStickX;

		// Token: 0x04001CF0 RID: 7408
		private InputControl cachedRightStickY;

		// Token: 0x04001CF1 RID: 7409
		private InputControl cachedDPadX;

		// Token: 0x04001CF2 RID: 7410
		private InputControl cachedDPadY;

		// Token: 0x04001CF3 RID: 7411
		private InputControl cachedCommand;

		// Token: 0x02000619 RID: 1561
		protected struct AnalogSnapshotEntry
		{
			// Token: 0x06002C8C RID: 11404 RVA: 0x0010889F File Offset: 0x00106A9F
			public void TrackMinMaxValue(float currentValue)
			{
				this.maxValue = Mathf.Max(this.maxValue, currentValue);
				this.minValue = Mathf.Min(this.minValue, currentValue);
			}

			// Token: 0x04003143 RID: 12611
			public float value;

			// Token: 0x04003144 RID: 12612
			public float maxValue;

			// Token: 0x04003145 RID: 12613
			public float minValue;
		}
	}
}
