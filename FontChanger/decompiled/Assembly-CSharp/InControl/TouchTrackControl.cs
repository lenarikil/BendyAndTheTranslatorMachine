using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000325 RID: 805
	public class TouchTrackControl : TouchControl
	{
		// Token: 0x06002336 RID: 9014 RVA: 0x000BE6C2 File Offset: 0x000BC8C2
		public override void CreateControl()
		{
			this.ConfigureControl();
		}

		// Token: 0x06002337 RID: 9015 RVA: 0x000BE6CA File Offset: 0x000BC8CA
		public override void DestroyControl()
		{
			if (this.currentTouch != null)
			{
				this.TouchEnded(this.currentTouch);
				this.currentTouch = null;
			}
		}

		// Token: 0x06002338 RID: 9016 RVA: 0x000BE6E7 File Offset: 0x000BC8E7
		public override void ConfigureControl()
		{
			this.worldActiveArea = TouchManager.ConvertToWorld(this.activeArea, this.areaUnitType);
		}

		// Token: 0x06002339 RID: 9017 RVA: 0x000BE700 File Offset: 0x000BC900
		public override void DrawGizmos()
		{
			Utility.DrawRectGizmo(this.worldActiveArea, Color.yellow);
		}

		// Token: 0x0600233A RID: 9018 RVA: 0x000BE712 File Offset: 0x000BC912
		private void OnValidate()
		{
			if (this.maxTapDuration < 0f)
			{
				this.maxTapDuration = 0f;
			}
		}

		// Token: 0x0600233B RID: 9019 RVA: 0x000BE72C File Offset: 0x000BC92C
		private void Update()
		{
			if (this.dirty)
			{
				this.ConfigureControl();
				this.dirty = false;
			}
		}

		// Token: 0x0600233C RID: 9020 RVA: 0x000BE744 File Offset: 0x000BC944
		public override void SubmitControlState(ulong updateTick, float deltaTime)
		{
			Vector3 vector = this.thisPosition - this.lastPosition;
			base.SubmitRawAnalogValue(this.target, vector * this.scale, updateTick, deltaTime);
			this.lastPosition = this.thisPosition;
			base.SubmitButtonState(this.tapTarget, this.fireButtonTarget, updateTick, deltaTime);
			this.fireButtonTarget = false;
		}

		// Token: 0x0600233D RID: 9021 RVA: 0x000BE7A9 File Offset: 0x000BC9A9
		public override void CommitControlState(ulong updateTick, float deltaTime)
		{
			base.CommitAnalog(this.target);
			base.CommitButton(this.tapTarget);
		}

		// Token: 0x0600233E RID: 9022 RVA: 0x000BE7C4 File Offset: 0x000BC9C4
		public override void TouchBegan(Touch touch)
		{
			if (this.currentTouch != null)
			{
				return;
			}
			this.beganPosition = TouchManager.ScreenToWorldPoint(touch.position);
			if (this.worldActiveArea.Contains(this.beganPosition))
			{
				this.thisPosition = TouchManager.ScreenToViewPoint(touch.position * 100f);
				this.lastPosition = this.thisPosition;
				this.currentTouch = touch;
				this.beganTime = Time.realtimeSinceStartup;
			}
		}

		// Token: 0x0600233F RID: 9023 RVA: 0x000BE837 File Offset: 0x000BCA37
		public override void TouchMoved(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			this.thisPosition = TouchManager.ScreenToViewPoint(touch.position * 100f);
		}

		// Token: 0x06002340 RID: 9024 RVA: 0x000BE860 File Offset: 0x000BCA60
		public override void TouchEnded(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			Vector3 vector = TouchManager.ScreenToWorldPoint(touch.position) - this.beganPosition;
			float num = Time.realtimeSinceStartup - this.beganTime;
			if (vector.magnitude <= this.maxTapMovement && num <= this.maxTapDuration && this.tapTarget != TouchControl.ButtonTarget.None)
			{
				this.fireButtonTarget = true;
			}
			this.thisPosition = Vector3.zero;
			this.lastPosition = Vector3.zero;
			this.currentTouch = null;
		}

		// Token: 0x170003EF RID: 1007
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000BE8DF File Offset: 0x000BCADF
		// (set) Token: 0x06002342 RID: 9026 RVA: 0x000BE8E7 File Offset: 0x000BCAE7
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

		// Token: 0x170003F0 RID: 1008
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000BE905 File Offset: 0x000BCB05
		// (set) Token: 0x06002344 RID: 9028 RVA: 0x000BE90D File Offset: 0x000BCB0D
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

		// Token: 0x04001DDE RID: 7646
		[Header("Dimensions")]
		[SerializeField]
		private TouchUnitType areaUnitType;

		// Token: 0x04001DDF RID: 7647
		[SerializeField]
		private Rect activeArea = new Rect(25f, 25f, 50f, 50f);

		// Token: 0x04001DE0 RID: 7648
		[Header("Analog Target")]
		public TouchControl.AnalogTarget target = TouchControl.AnalogTarget.LeftStick;

		// Token: 0x04001DE1 RID: 7649
		public float scale = 1f;

		// Token: 0x04001DE2 RID: 7650
		[Header("Button Target")]
		public TouchControl.ButtonTarget tapTarget;

		// Token: 0x04001DE3 RID: 7651
		public float maxTapDuration = 0.5f;

		// Token: 0x04001DE4 RID: 7652
		public float maxTapMovement = 1f;

		// Token: 0x04001DE5 RID: 7653
		private Rect worldActiveArea;

		// Token: 0x04001DE6 RID: 7654
		private Vector3 lastPosition;

		// Token: 0x04001DE7 RID: 7655
		private Vector3 thisPosition;

		// Token: 0x04001DE8 RID: 7656
		private Touch currentTouch;

		// Token: 0x04001DE9 RID: 7657
		private bool dirty;

		// Token: 0x04001DEA RID: 7658
		private bool fireButtonTarget;

		// Token: 0x04001DEB RID: 7659
		private float beganTime;

		// Token: 0x04001DEC RID: 7660
		private Vector3 beganPosition;
	}
}
