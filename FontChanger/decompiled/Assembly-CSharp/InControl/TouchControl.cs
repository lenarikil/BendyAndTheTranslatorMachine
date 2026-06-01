using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000327 RID: 807
	public abstract class TouchControl : MonoBehaviour
	{
		// Token: 0x0600234C RID: 9036
		public abstract void CreateControl();

		// Token: 0x0600234D RID: 9037
		public abstract void DestroyControl();

		// Token: 0x0600234E RID: 9038
		public abstract void ConfigureControl();

		// Token: 0x0600234F RID: 9039
		public abstract void SubmitControlState(ulong updateTick, float deltaTime);

		// Token: 0x06002350 RID: 9040
		public abstract void CommitControlState(ulong updateTick, float deltaTime);

		// Token: 0x06002351 RID: 9041
		public abstract void TouchBegan(Touch touch);

		// Token: 0x06002352 RID: 9042
		public abstract void TouchMoved(Touch touch);

		// Token: 0x06002353 RID: 9043
		public abstract void TouchEnded(Touch touch);

		// Token: 0x06002354 RID: 9044
		public abstract void DrawGizmos();

		// Token: 0x06002355 RID: 9045 RVA: 0x000BECDC File Offset: 0x000BCEDC
		private void OnEnable()
		{
			TouchManager.OnSetup += this.Setup;
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x000BECEF File Offset: 0x000BCEEF
		private void OnDisable()
		{
			this.DestroyControl();
			Resources.UnloadUnusedAssets();
		}

		// Token: 0x06002357 RID: 9047 RVA: 0x000BECFD File Offset: 0x000BCEFD
		private void Setup()
		{
			if (!base.enabled)
			{
				return;
			}
			this.CreateControl();
			this.ConfigureControl();
		}

		// Token: 0x06002358 RID: 9048 RVA: 0x000BED14 File Offset: 0x000BCF14
		protected Vector3 OffsetToWorldPosition(TouchControlAnchor anchor, Vector2 offset, TouchUnitType offsetUnitType, bool lockAspectRatio)
		{
			Vector3 vector;
			if (offsetUnitType == TouchUnitType.Pixels)
			{
				vector = TouchUtility.RoundVector(offset) * TouchManager.PixelToWorld;
			}
			else if (lockAspectRatio)
			{
				vector = offset * TouchManager.PercentToWorld;
			}
			else
			{
				vector = Vector3.Scale(offset, TouchManager.ViewSize);
			}
			return TouchManager.ViewToWorldPoint(TouchUtility.AnchorToViewPoint(anchor)) + vector;
		}

		// Token: 0x06002359 RID: 9049 RVA: 0x000BED78 File Offset: 0x000BCF78
		protected void SubmitButtonState(TouchControl.ButtonTarget target, bool state, ulong updateTick, float deltaTime)
		{
			if (TouchManager.Device == null || target == TouchControl.ButtonTarget.None)
			{
				return;
			}
			InputControl control = TouchManager.Device.GetControl((InputControlType)target);
			if (control != null && control != InputControl.Null)
			{
				control.UpdateWithState(state, updateTick, deltaTime);
			}
		}

		// Token: 0x0600235A RID: 9050 RVA: 0x000BEDB4 File Offset: 0x000BCFB4
		protected void SubmitButtonValue(TouchControl.ButtonTarget target, float value, ulong updateTick, float deltaTime)
		{
			if (TouchManager.Device == null || target == TouchControl.ButtonTarget.None)
			{
				return;
			}
			InputControl control = TouchManager.Device.GetControl((InputControlType)target);
			if (control != null && control != InputControl.Null)
			{
				control.UpdateWithValue(value, updateTick, deltaTime);
			}
		}

		// Token: 0x0600235B RID: 9051 RVA: 0x000BEDF0 File Offset: 0x000BCFF0
		protected void CommitButton(TouchControl.ButtonTarget target)
		{
			if (TouchManager.Device == null || target == TouchControl.ButtonTarget.None)
			{
				return;
			}
			InputControl control = TouchManager.Device.GetControl((InputControlType)target);
			if (control != null && control != InputControl.Null)
			{
				control.Commit();
			}
		}

		// Token: 0x0600235C RID: 9052 RVA: 0x000BEE28 File Offset: 0x000BD028
		protected void SubmitAnalogValue(TouchControl.AnalogTarget target, Vector2 value, float lowerDeadZone, float upperDeadZone, ulong updateTick, float deltaTime)
		{
			if (TouchManager.Device == null || target == TouchControl.AnalogTarget.None)
			{
				return;
			}
			Vector2 vector = DeadZone.Circular(value.x, value.y, lowerDeadZone, upperDeadZone);
			if (target == TouchControl.AnalogTarget.LeftStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.UpdateLeftStickWithValue(vector, updateTick, deltaTime);
			}
			if (target == TouchControl.AnalogTarget.RightStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.UpdateRightStickWithValue(vector, updateTick, deltaTime);
			}
		}

		// Token: 0x0600235D RID: 9053 RVA: 0x000BEE83 File Offset: 0x000BD083
		protected void CommitAnalog(TouchControl.AnalogTarget target)
		{
			if (TouchManager.Device == null || target == TouchControl.AnalogTarget.None)
			{
				return;
			}
			if (target == TouchControl.AnalogTarget.LeftStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.CommitLeftStick();
			}
			if (target == TouchControl.AnalogTarget.RightStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.CommitRightStick();
			}
		}

		// Token: 0x0600235E RID: 9054 RVA: 0x000BEEB4 File Offset: 0x000BD0B4
		protected void SubmitRawAnalogValue(TouchControl.AnalogTarget target, Vector2 rawValue, ulong updateTick, float deltaTime)
		{
			if (TouchManager.Device == null || target == TouchControl.AnalogTarget.None)
			{
				return;
			}
			if (target == TouchControl.AnalogTarget.LeftStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.UpdateLeftStickWithRawValue(rawValue, updateTick, deltaTime);
			}
			if (target == TouchControl.AnalogTarget.RightStick || target == TouchControl.AnalogTarget.Both)
			{
				TouchManager.Device.UpdateRightStickWithRawValue(rawValue, updateTick, deltaTime);
			}
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000BEEF0 File Offset: 0x000BD0F0
		protected static Vector3 SnapTo(Vector2 vector, TouchControl.SnapAngles snapAngles)
		{
			if (snapAngles == TouchControl.SnapAngles.None)
			{
				return vector;
			}
			float num = 360f / (float)snapAngles;
			return TouchControl.SnapTo(vector, num);
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000BEF18 File Offset: 0x000BD118
		protected static Vector3 SnapTo(Vector2 vector, float snapAngle)
		{
			float num = Vector2.Angle(vector, Vector2.up);
			if (num < snapAngle / 2f)
			{
				return Vector2.up * vector.magnitude;
			}
			if (num > 180f - snapAngle / 2f)
			{
				return -Vector2.up * vector.magnitude;
			}
			float num2 = Mathf.Round(num / snapAngle) * snapAngle - num;
			Vector3 vector2 = Vector3.Cross(Vector2.up, vector);
			return Quaternion.AngleAxis(num2, vector2) * vector;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000BEFB1 File Offset: 0x000BD1B1
		private void OnDrawGizmosSelected()
		{
			if (!base.enabled)
			{
				return;
			}
			if (TouchManager.ControlsShowGizmos != TouchManager.GizmoShowOption.WhenSelected)
			{
				return;
			}
			if (Utility.GameObjectIsCulledOnCurrentCamera(base.gameObject))
			{
				return;
			}
			if (!Application.isPlaying)
			{
				this.ConfigureControl();
			}
			this.DrawGizmos();
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000BEFE8 File Offset: 0x000BD1E8
		private void OnDrawGizmos()
		{
			if (!base.enabled)
			{
				return;
			}
			if (TouchManager.ControlsShowGizmos == TouchManager.GizmoShowOption.UnlessPlaying)
			{
				if (Application.isPlaying)
				{
					return;
				}
			}
			else if (TouchManager.ControlsShowGizmos != TouchManager.GizmoShowOption.Always)
			{
				return;
			}
			if (Utility.GameObjectIsCulledOnCurrentCamera(base.gameObject))
			{
				return;
			}
			if (!Application.isPlaying)
			{
				this.ConfigureControl();
			}
			this.DrawGizmos();
		}

		// Token: 0x0200061D RID: 1565
		public enum ButtonTarget
		{
			// Token: 0x0400314F RID: 12623
			None,
			// Token: 0x04003150 RID: 12624
			DPadDown = 12,
			// Token: 0x04003151 RID: 12625
			DPadLeft,
			// Token: 0x04003152 RID: 12626
			DPadRight,
			// Token: 0x04003153 RID: 12627
			DPadUp = 11,
			// Token: 0x04003154 RID: 12628
			LeftTrigger = 15,
			// Token: 0x04003155 RID: 12629
			RightTrigger,
			// Token: 0x04003156 RID: 12630
			LeftBumper,
			// Token: 0x04003157 RID: 12631
			RightBumper,
			// Token: 0x04003158 RID: 12632
			Action1,
			// Token: 0x04003159 RID: 12633
			Action2,
			// Token: 0x0400315A RID: 12634
			Action3,
			// Token: 0x0400315B RID: 12635
			Action4,
			// Token: 0x0400315C RID: 12636
			Action5,
			// Token: 0x0400315D RID: 12637
			Action6,
			// Token: 0x0400315E RID: 12638
			Action7,
			// Token: 0x0400315F RID: 12639
			Action8,
			// Token: 0x04003160 RID: 12640
			Action9,
			// Token: 0x04003161 RID: 12641
			Action10,
			// Token: 0x04003162 RID: 12642
			Action11,
			// Token: 0x04003163 RID: 12643
			Action12,
			// Token: 0x04003164 RID: 12644
			Menu = 106,
			// Token: 0x04003165 RID: 12645
			Button0 = 500,
			// Token: 0x04003166 RID: 12646
			Button1,
			// Token: 0x04003167 RID: 12647
			Button2,
			// Token: 0x04003168 RID: 12648
			Button3,
			// Token: 0x04003169 RID: 12649
			Button4,
			// Token: 0x0400316A RID: 12650
			Button5,
			// Token: 0x0400316B RID: 12651
			Button6,
			// Token: 0x0400316C RID: 12652
			Button7,
			// Token: 0x0400316D RID: 12653
			Button8,
			// Token: 0x0400316E RID: 12654
			Button9,
			// Token: 0x0400316F RID: 12655
			Button10,
			// Token: 0x04003170 RID: 12656
			Button11,
			// Token: 0x04003171 RID: 12657
			Button12,
			// Token: 0x04003172 RID: 12658
			Button13,
			// Token: 0x04003173 RID: 12659
			Button14,
			// Token: 0x04003174 RID: 12660
			Button15,
			// Token: 0x04003175 RID: 12661
			Button16,
			// Token: 0x04003176 RID: 12662
			Button17,
			// Token: 0x04003177 RID: 12663
			Button18,
			// Token: 0x04003178 RID: 12664
			Button19
		}

		// Token: 0x0200061E RID: 1566
		public enum AnalogTarget
		{
			// Token: 0x0400317A RID: 12666
			None,
			// Token: 0x0400317B RID: 12667
			LeftStick,
			// Token: 0x0400317C RID: 12668
			RightStick,
			// Token: 0x0400317D RID: 12669
			Both
		}

		// Token: 0x0200061F RID: 1567
		public enum SnapAngles
		{
			// Token: 0x0400317F RID: 12671
			None,
			// Token: 0x04003180 RID: 12672
			Four = 4,
			// Token: 0x04003181 RID: 12673
			Eight = 8,
			// Token: 0x04003182 RID: 12674
			Sixteen = 16
		}
	}
}
