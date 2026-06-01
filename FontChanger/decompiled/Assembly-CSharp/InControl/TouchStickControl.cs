using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000323 RID: 803
	public class TouchStickControl : TouchControl
	{
		// Token: 0x0600230B RID: 8971 RVA: 0x000BD9E5 File Offset: 0x000BBBE5
		public override void CreateControl()
		{
			this.ring.Create("Ring", base.transform, 1000);
			this.knob.Create("Knob", base.transform, 1001);
		}

		// Token: 0x0600230C RID: 8972 RVA: 0x000BDA1D File Offset: 0x000BBC1D
		public override void DestroyControl()
		{
			this.ring.Delete();
			this.knob.Delete();
			if (this.currentTouch != null)
			{
				this.TouchEnded(this.currentTouch);
				this.currentTouch = null;
			}
		}

		// Token: 0x0600230D RID: 8973 RVA: 0x000BDA50 File Offset: 0x000BBC50
		public override void ConfigureControl()
		{
			this.resetPosition = base.OffsetToWorldPosition(this.anchor, this.offset, this.offsetUnitType, true);
			base.transform.position = this.resetPosition;
			this.ring.Update(true);
			this.knob.Update(true);
			this.worldActiveArea = TouchManager.ConvertToWorld(this.activeArea, this.areaUnitType);
			this.worldKnobRange = TouchManager.ConvertToWorld(this.knobRange, this.knob.SizeUnitType);
		}

		// Token: 0x0600230E RID: 8974 RVA: 0x000BDAD8 File Offset: 0x000BBCD8
		public override void DrawGizmos()
		{
			this.ring.DrawGizmos(this.RingPosition, Color.yellow);
			this.knob.DrawGizmos(this.KnobPosition, Color.yellow);
			Utility.DrawCircleGizmo(this.RingPosition, this.worldKnobRange, Color.red);
			Utility.DrawRectGizmo(this.worldActiveArea, Color.green);
		}

		// Token: 0x0600230F RID: 8975 RVA: 0x000BDB3C File Offset: 0x000BBD3C
		private void Update()
		{
			if (this.dirty)
			{
				this.ConfigureControl();
				this.dirty = false;
			}
			else
			{
				this.ring.Update();
				this.knob.Update();
			}
			if (this.IsNotActive)
			{
				if (this.resetWhenDone && this.KnobPosition != this.resetPosition)
				{
					Vector3 vector = this.KnobPosition - this.RingPosition;
					this.RingPosition = Vector3.MoveTowards(this.RingPosition, this.resetPosition, this.ringResetSpeed * Time.deltaTime);
					this.KnobPosition = this.RingPosition + vector;
				}
				if (this.KnobPosition != this.RingPosition)
				{
					this.KnobPosition = Vector3.MoveTowards(this.KnobPosition, this.RingPosition, this.knobResetSpeed * Time.deltaTime);
				}
			}
		}

		// Token: 0x06002310 RID: 8976 RVA: 0x000BDC19 File Offset: 0x000BBE19
		public override void SubmitControlState(ulong updateTick, float deltaTime)
		{
			base.SubmitAnalogValue(this.target, this.value, this.lowerDeadZone, this.upperDeadZone, updateTick, deltaTime);
		}

		// Token: 0x06002311 RID: 8977 RVA: 0x000BDC40 File Offset: 0x000BBE40
		public override void CommitControlState(ulong updateTick, float deltaTime)
		{
			base.CommitAnalog(this.target);
		}

		// Token: 0x06002312 RID: 8978 RVA: 0x000BDC50 File Offset: 0x000BBE50
		public override void TouchBegan(Touch touch)
		{
			if (this.IsActive)
			{
				return;
			}
			this.beganPosition = TouchManager.ScreenToWorldPoint(touch.position);
			bool flag = this.worldActiveArea.Contains(this.beganPosition);
			bool flag2 = this.ring.Contains(this.beganPosition);
			if (this.snapToInitialTouch && (flag || flag2))
			{
				this.RingPosition = this.beganPosition;
				this.KnobPosition = this.beganPosition;
				this.currentTouch = touch;
			}
			else if (flag2)
			{
				this.KnobPosition = this.beganPosition;
				this.beganPosition = this.RingPosition;
				this.currentTouch = touch;
			}
			if (this.IsActive)
			{
				this.TouchMoved(touch);
				this.ring.State = true;
				this.knob.State = true;
			}
		}

		// Token: 0x06002313 RID: 8979 RVA: 0x000BDD18 File Offset: 0x000BBF18
		public override void TouchMoved(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			this.movedPosition = TouchManager.ScreenToWorldPoint(touch.position);
			if (this.lockToAxis == LockAxis.Horizontal && this.allowDraggingAxis == DragAxis.Horizontal)
			{
				this.movedPosition.y = this.beganPosition.y;
			}
			else if (this.lockToAxis == LockAxis.Vertical && this.allowDraggingAxis == DragAxis.Vertical)
			{
				this.movedPosition.x = this.beganPosition.x;
			}
			Vector3 vector = this.movedPosition - this.beganPosition;
			Vector3 normalized = vector.normalized;
			float magnitude = vector.magnitude;
			if (this.allowDragging)
			{
				float num = magnitude - this.worldKnobRange;
				if (num < 0f)
				{
					num = 0f;
				}
				Vector3 vector2 = num * normalized;
				if (this.allowDraggingAxis == DragAxis.Horizontal)
				{
					vector2.y = 0f;
				}
				else if (this.allowDraggingAxis == DragAxis.Vertical)
				{
					vector2.x = 0f;
				}
				this.beganPosition += vector2;
				this.RingPosition = this.beganPosition;
			}
			this.movedPosition = this.beganPosition + Mathf.Clamp(magnitude, 0f, this.worldKnobRange) * normalized;
			if (this.lockToAxis == LockAxis.Horizontal)
			{
				this.movedPosition.y = this.beganPosition.y;
			}
			else if (this.lockToAxis == LockAxis.Vertical)
			{
				this.movedPosition.x = this.beganPosition.x;
			}
			if (this.snapAngles != TouchControl.SnapAngles.None)
			{
				this.movedPosition = TouchControl.SnapTo(this.movedPosition - this.beganPosition, this.snapAngles) + this.beganPosition;
			}
			this.RingPosition = this.beganPosition;
			this.KnobPosition = this.movedPosition;
			this.value = (this.movedPosition - this.beganPosition) / this.worldKnobRange;
			this.value.x = this.inputCurve.Evaluate(Utility.Abs(this.value.x)) * Mathf.Sign(this.value.x);
			this.value.y = this.inputCurve.Evaluate(Utility.Abs(this.value.y)) * Mathf.Sign(this.value.y);
		}

		// Token: 0x06002314 RID: 8980 RVA: 0x000BDF74 File Offset: 0x000BC174
		public override void TouchEnded(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			this.value = Vector3.zero;
			float magnitude = (this.resetPosition - this.RingPosition).magnitude;
			this.ringResetSpeed = (Utility.IsZero(this.resetDuration) ? magnitude : (magnitude / this.resetDuration));
			float magnitude2 = (this.RingPosition - this.KnobPosition).magnitude;
			this.knobResetSpeed = (Utility.IsZero(this.resetDuration) ? this.knobRange : (magnitude2 / this.resetDuration));
			this.currentTouch = null;
			this.ring.State = false;
			this.knob.State = false;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06002315 RID: 8981 RVA: 0x000BE02A File Offset: 0x000BC22A
		public bool IsActive
		{
			get
			{
				return this.currentTouch != null;
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06002316 RID: 8982 RVA: 0x000BE035 File Offset: 0x000BC235
		public bool IsNotActive
		{
			get
			{
				return this.currentTouch == null;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06002317 RID: 8983 RVA: 0x000BE040 File Offset: 0x000BC240
		// (set) Token: 0x06002318 RID: 8984 RVA: 0x000BE066 File Offset: 0x000BC266
		public Vector3 RingPosition
		{
			get
			{
				if (!this.ring.Ready)
				{
					return base.transform.position;
				}
				return this.ring.Position;
			}
			set
			{
				if (this.ring.Ready)
				{
					this.ring.Position = value;
				}
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06002319 RID: 8985 RVA: 0x000BE081 File Offset: 0x000BC281
		// (set) Token: 0x0600231A RID: 8986 RVA: 0x000BE0A7 File Offset: 0x000BC2A7
		public Vector3 KnobPosition
		{
			get
			{
				if (!this.knob.Ready)
				{
					return base.transform.position;
				}
				return this.knob.Position;
			}
			set
			{
				if (this.knob.Ready)
				{
					this.knob.Position = value;
				}
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x0600231B RID: 8987 RVA: 0x000BE0C2 File Offset: 0x000BC2C2
		// (set) Token: 0x0600231C RID: 8988 RVA: 0x000BE0CA File Offset: 0x000BC2CA
		public TouchControlAnchor Anchor
		{
			get
			{
				return this.anchor;
			}
			set
			{
				if (this.anchor != value)
				{
					this.anchor = value;
					this.dirty = true;
				}
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x0600231D RID: 8989 RVA: 0x000BE0E3 File Offset: 0x000BC2E3
		// (set) Token: 0x0600231E RID: 8990 RVA: 0x000BE0EB File Offset: 0x000BC2EB
		public Vector2 Offset
		{
			get
			{
				return this.offset;
			}
			set
			{
				if (this.offset != value)
				{
					this.offset = value;
					this.dirty = true;
				}
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x0600231F RID: 8991 RVA: 0x000BE109 File Offset: 0x000BC309
		// (set) Token: 0x06002320 RID: 8992 RVA: 0x000BE111 File Offset: 0x000BC311
		public TouchUnitType OffsetUnitType
		{
			get
			{
				return this.offsetUnitType;
			}
			set
			{
				if (this.offsetUnitType != value)
				{
					this.offsetUnitType = value;
					this.dirty = true;
				}
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06002321 RID: 8993 RVA: 0x000BE12A File Offset: 0x000BC32A
		// (set) Token: 0x06002322 RID: 8994 RVA: 0x000BE132 File Offset: 0x000BC332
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

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x06002323 RID: 8995 RVA: 0x000BE150 File Offset: 0x000BC350
		// (set) Token: 0x06002324 RID: 8996 RVA: 0x000BE158 File Offset: 0x000BC358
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

		// Token: 0x04001DAC RID: 7596
		[Header("Position")]
		[SerializeField]
		private TouchControlAnchor anchor = TouchControlAnchor.BottomLeft;

		// Token: 0x04001DAD RID: 7597
		[SerializeField]
		private TouchUnitType offsetUnitType;

		// Token: 0x04001DAE RID: 7598
		[SerializeField]
		private Vector2 offset = new Vector2(20f, 20f);

		// Token: 0x04001DAF RID: 7599
		[SerializeField]
		private TouchUnitType areaUnitType;

		// Token: 0x04001DB0 RID: 7600
		[SerializeField]
		private Rect activeArea = new Rect(0f, 0f, 50f, 100f);

		// Token: 0x04001DB1 RID: 7601
		[Header("Options")]
		public TouchControl.AnalogTarget target = TouchControl.AnalogTarget.LeftStick;

		// Token: 0x04001DB2 RID: 7602
		public TouchControl.SnapAngles snapAngles;

		// Token: 0x04001DB3 RID: 7603
		public LockAxis lockToAxis;

		// Token: 0x04001DB4 RID: 7604
		[Range(0f, 1f)]
		public float lowerDeadZone = 0.1f;

		// Token: 0x04001DB5 RID: 7605
		[Range(0f, 1f)]
		public float upperDeadZone = 0.9f;

		// Token: 0x04001DB6 RID: 7606
		public AnimationCurve inputCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

		// Token: 0x04001DB7 RID: 7607
		public bool allowDragging;

		// Token: 0x04001DB8 RID: 7608
		public DragAxis allowDraggingAxis;

		// Token: 0x04001DB9 RID: 7609
		public bool snapToInitialTouch = true;

		// Token: 0x04001DBA RID: 7610
		public bool resetWhenDone = true;

		// Token: 0x04001DBB RID: 7611
		public float resetDuration = 0.1f;

		// Token: 0x04001DBC RID: 7612
		[Header("Sprites")]
		public TouchSprite ring = new TouchSprite(20f);

		// Token: 0x04001DBD RID: 7613
		public TouchSprite knob = new TouchSprite(10f);

		// Token: 0x04001DBE RID: 7614
		public float knobRange = 7.5f;

		// Token: 0x04001DBF RID: 7615
		private Vector3 resetPosition;

		// Token: 0x04001DC0 RID: 7616
		private Vector3 beganPosition;

		// Token: 0x04001DC1 RID: 7617
		private Vector3 movedPosition;

		// Token: 0x04001DC2 RID: 7618
		private float ringResetSpeed;

		// Token: 0x04001DC3 RID: 7619
		private float knobResetSpeed;

		// Token: 0x04001DC4 RID: 7620
		private Rect worldActiveArea;

		// Token: 0x04001DC5 RID: 7621
		private float worldKnobRange;

		// Token: 0x04001DC6 RID: 7622
		private Vector3 value;

		// Token: 0x04001DC7 RID: 7623
		private Touch currentTouch;

		// Token: 0x04001DC8 RID: 7624
		private bool dirty;
	}
}
