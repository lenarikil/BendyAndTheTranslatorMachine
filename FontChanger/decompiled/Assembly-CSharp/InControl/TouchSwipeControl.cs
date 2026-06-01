using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000324 RID: 804
	public class TouchSwipeControl : TouchControl
	{
		// Token: 0x06002326 RID: 8998 RVA: 0x000BE242 File Offset: 0x000BC442
		public override void CreateControl()
		{
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x000BE244 File Offset: 0x000BC444
		public override void DestroyControl()
		{
			if (this.currentTouch != null)
			{
				this.TouchEnded(this.currentTouch);
				this.currentTouch = null;
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x000BE261 File Offset: 0x000BC461
		public override void ConfigureControl()
		{
			this.worldActiveArea = TouchManager.ConvertToWorld(this.activeArea, this.areaUnitType);
		}

		// Token: 0x06002329 RID: 9001 RVA: 0x000BE27A File Offset: 0x000BC47A
		public override void DrawGizmos()
		{
			Utility.DrawRectGizmo(this.worldActiveArea, Color.yellow);
		}

		// Token: 0x0600232A RID: 9002 RVA: 0x000BE28C File Offset: 0x000BC48C
		private void Update()
		{
			if (this.dirty)
			{
				this.ConfigureControl();
				this.dirty = false;
			}
		}

		// Token: 0x0600232B RID: 9003 RVA: 0x000BE2A4 File Offset: 0x000BC4A4
		public override void SubmitControlState(ulong updateTick, float deltaTime)
		{
			Vector3 vector = TouchControl.SnapTo(this.currentVector, this.snapAngles);
			base.SubmitAnalogValue(this.target, vector, 0f, 1f, updateTick, deltaTime);
			base.SubmitButtonState(this.upTarget, this.fireButtonTarget && this.nextButtonTarget == this.upTarget, updateTick, deltaTime);
			base.SubmitButtonState(this.downTarget, this.fireButtonTarget && this.nextButtonTarget == this.downTarget, updateTick, deltaTime);
			base.SubmitButtonState(this.leftTarget, this.fireButtonTarget && this.nextButtonTarget == this.leftTarget, updateTick, deltaTime);
			base.SubmitButtonState(this.rightTarget, this.fireButtonTarget && this.nextButtonTarget == this.rightTarget, updateTick, deltaTime);
			base.SubmitButtonState(this.tapTarget, this.fireButtonTarget && this.nextButtonTarget == this.tapTarget, updateTick, deltaTime);
			if (this.fireButtonTarget && this.nextButtonTarget != TouchControl.ButtonTarget.None)
			{
				this.fireButtonTarget = !this.oneSwipePerTouch;
				this.lastButtonTarget = this.nextButtonTarget;
				this.nextButtonTarget = TouchControl.ButtonTarget.None;
			}
		}

		// Token: 0x0600232C RID: 9004 RVA: 0x000BE3DC File Offset: 0x000BC5DC
		public override void CommitControlState(ulong updateTick, float deltaTime)
		{
			base.CommitAnalog(this.target);
			base.CommitButton(this.upTarget);
			base.CommitButton(this.downTarget);
			base.CommitButton(this.leftTarget);
			base.CommitButton(this.rightTarget);
			base.CommitButton(this.tapTarget);
		}

		// Token: 0x0600232D RID: 9005 RVA: 0x000BE434 File Offset: 0x000BC634
		public override void TouchBegan(Touch touch)
		{
			if (this.currentTouch != null)
			{
				return;
			}
			this.beganPosition = TouchManager.ScreenToWorldPoint(touch.position);
			if (this.worldActiveArea.Contains(this.beganPosition))
			{
				this.lastPosition = this.beganPosition;
				this.currentTouch = touch;
				this.currentVector = Vector2.zero;
				this.currentVectorIsSet = false;
				this.fireButtonTarget = true;
				this.nextButtonTarget = TouchControl.ButtonTarget.None;
				this.lastButtonTarget = TouchControl.ButtonTarget.None;
			}
		}

		// Token: 0x0600232E RID: 9006 RVA: 0x000BE4B0 File Offset: 0x000BC6B0
		public override void TouchMoved(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			Vector3 vector = TouchManager.ScreenToWorldPoint(touch.position);
			Vector3 vector2 = vector - this.lastPosition;
			if (vector2.magnitude >= this.sensitivity)
			{
				this.lastPosition = vector;
				if (!this.oneSwipePerTouch || !this.currentVectorIsSet)
				{
					this.currentVector = vector2.normalized;
					this.currentVectorIsSet = true;
				}
				if (this.fireButtonTarget)
				{
					TouchControl.ButtonTarget buttonTargetForVector = this.GetButtonTargetForVector(this.currentVector);
					if (buttonTargetForVector != this.lastButtonTarget)
					{
						this.nextButtonTarget = buttonTargetForVector;
					}
				}
			}
		}

		// Token: 0x0600232F RID: 9007 RVA: 0x000BE544 File Offset: 0x000BC744
		public override void TouchEnded(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			this.currentTouch = null;
			this.currentVector = Vector2.zero;
			this.currentVectorIsSet = false;
			Vector3 vector = TouchManager.ScreenToWorldPoint(touch.position);
			if ((this.beganPosition - vector).magnitude < this.sensitivity)
			{
				this.fireButtonTarget = true;
				this.nextButtonTarget = this.tapTarget;
				this.lastButtonTarget = TouchControl.ButtonTarget.None;
				return;
			}
			this.fireButtonTarget = false;
			this.nextButtonTarget = TouchControl.ButtonTarget.None;
			this.lastButtonTarget = TouchControl.ButtonTarget.None;
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x000BE5D4 File Offset: 0x000BC7D4
		private TouchControl.ButtonTarget GetButtonTargetForVector(Vector2 vector)
		{
			Vector2 vector2 = TouchControl.SnapTo(vector, TouchControl.SnapAngles.Four);
			if (vector2 == Vector2.up)
			{
				return this.upTarget;
			}
			if (vector2 == Vector2.right)
			{
				return this.rightTarget;
			}
			if (vector2 == -Vector2.up)
			{
				return this.downTarget;
			}
			if (vector2 == -Vector2.right)
			{
				return this.leftTarget;
			}
			return TouchControl.ButtonTarget.None;
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x06002331 RID: 9009 RVA: 0x000BE649 File Offset: 0x000BC849
		// (set) Token: 0x06002332 RID: 9010 RVA: 0x000BE651 File Offset: 0x000BC851
		public Rect ActiveArea
		{
			get
			{
				return this.activeArea;
			}
			set
			{
				if (this.activeArea != value)
				{
					this.activeArea = value;
					this.dirty = true;
				}
			}
		}

		// Token: 0x170003EE RID: 1006
		// (get) Token: 0x06002333 RID: 9011 RVA: 0x000BE66F File Offset: 0x000BC86F
		// (set) Token: 0x06002334 RID: 9012 RVA: 0x000BE677 File Offset: 0x000BC877
		public TouchUnitType AreaUnitType
		{
			get
			{
				return this.areaUnitType;
			}
			set
			{
				if (this.areaUnitType != value)
				{
					this.areaUnitType = value;
					this.dirty = true;
				}
			}
		}

		// Token: 0x04001DC9 RID: 7625
		[Header("Position")]
		[SerializeField]
		private TouchUnitType areaUnitType;

		// Token: 0x04001DCA RID: 7626
		[SerializeField]
		private Rect activeArea = new Rect(25f, 25f, 50f, 50f);

		// Token: 0x04001DCB RID: 7627
		[Header("Options")]
		[Range(0f, 1f)]
		public float sensitivity = 0.1f;

		// Token: 0x04001DCC RID: 7628
		public bool oneSwipePerTouch;

		// Token: 0x04001DCD RID: 7629
		[Header("Analog Target")]
		public TouchControl.AnalogTarget target;

		// Token: 0x04001DCE RID: 7630
		public TouchControl.SnapAngles snapAngles;

		// Token: 0x04001DCF RID: 7631
		[Header("Button Targets")]
		public TouchControl.ButtonTarget upTarget;

		// Token: 0x04001DD0 RID: 7632
		public TouchControl.ButtonTarget downTarget;

		// Token: 0x04001DD1 RID: 7633
		public TouchControl.ButtonTarget leftTarget;

		// Token: 0x04001DD2 RID: 7634
		public TouchControl.ButtonTarget rightTarget;

		// Token: 0x04001DD3 RID: 7635
		public TouchControl.ButtonTarget tapTarget;

		// Token: 0x04001DD4 RID: 7636
		private Rect worldActiveArea;

		// Token: 0x04001DD5 RID: 7637
		private Vector3 currentVector;

		// Token: 0x04001DD6 RID: 7638
		private bool currentVectorIsSet;

		// Token: 0x04001DD7 RID: 7639
		private Vector3 beganPosition;

		// Token: 0x04001DD8 RID: 7640
		private Vector3 lastPosition;

		// Token: 0x04001DD9 RID: 7641
		private Touch currentTouch;

		// Token: 0x04001DDA RID: 7642
		private bool fireButtonTarget;

		// Token: 0x04001DDB RID: 7643
		private TouchControl.ButtonTarget nextButtonTarget;

		// Token: 0x04001DDC RID: 7644
		private TouchControl.ButtonTarget lastButtonTarget;

		// Token: 0x04001DDD RID: 7645
		private bool dirty;
	}
}
