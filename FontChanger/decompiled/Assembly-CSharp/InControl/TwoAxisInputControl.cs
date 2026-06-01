using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000307 RID: 775
	public class TwoAxisInputControl : IInputControl
	{
		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x000B80E0 File Offset: 0x000B62E0
		// (set) Token: 0x06002156 RID: 8534 RVA: 0x000B80E8 File Offset: 0x000B62E8
		public float X { get; protected set; }

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x000B80F1 File Offset: 0x000B62F1
		// (set) Token: 0x06002158 RID: 8536 RVA: 0x000B80F9 File Offset: 0x000B62F9
		public float Y { get; protected set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x000B8102 File Offset: 0x000B6302
		// (set) Token: 0x0600215A RID: 8538 RVA: 0x000B810A File Offset: 0x000B630A
		public OneAxisInputControl Left { get; protected set; }

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x0600215B RID: 8539 RVA: 0x000B8113 File Offset: 0x000B6313
		// (set) Token: 0x0600215C RID: 8540 RVA: 0x000B811B File Offset: 0x000B631B
		public OneAxisInputControl Right { get; protected set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600215D RID: 8541 RVA: 0x000B8124 File Offset: 0x000B6324
		// (set) Token: 0x0600215E RID: 8542 RVA: 0x000B812C File Offset: 0x000B632C
		public OneAxisInputControl Up { get; protected set; }

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600215F RID: 8543 RVA: 0x000B8135 File Offset: 0x000B6335
		// (set) Token: 0x06002160 RID: 8544 RVA: 0x000B813D File Offset: 0x000B633D
		public OneAxisInputControl Down { get; protected set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06002161 RID: 8545 RVA: 0x000B8146 File Offset: 0x000B6346
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x000B814E File Offset: 0x000B634E
		public ulong UpdateTick { get; protected set; }

		// Token: 0x06002163 RID: 8547 RVA: 0x000B8158 File Offset: 0x000B6358
		public TwoAxisInputControl()
		{
			this.Left = new OneAxisInputControl();
			this.Right = new OneAxisInputControl();
			this.Up = new OneAxisInputControl();
			this.Down = new OneAxisInputControl();
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x000B81C0 File Offset: 0x000B63C0
		public void ClearInputState()
		{
			this.Left.ClearInputState();
			this.Right.ClearInputState();
			this.Up.ClearInputState();
			this.Down.ClearInputState();
			this.lastState = false;
			this.lastValue = Vector2.zero;
			this.thisState = false;
			this.thisValue = Vector2.zero;
			this.X = 0f;
			this.Y = 0f;
			this.clearInputState = true;
		}

		// Token: 0x06002165 RID: 8549 RVA: 0x000B823A File Offset: 0x000B643A
		public void Filter(TwoAxisInputControl twoAxisInputControl, float deltaTime)
		{
			this.UpdateWithAxes(twoAxisInputControl.X, twoAxisInputControl.Y, InputManager.CurrentTick, deltaTime);
		}

		// Token: 0x06002166 RID: 8550 RVA: 0x000B8254 File Offset: 0x000B6454
		internal void UpdateWithAxes(float x, float y, ulong updateTick, float deltaTime)
		{
			this.lastState = this.thisState;
			this.lastValue = this.thisValue;
			this.thisValue = (this.Raw ? new Vector2(x, y) : this.DeadZoneFunc(x, y, this.LowerDeadZone, this.UpperDeadZone));
			this.X = this.thisValue.x;
			this.Y = this.thisValue.y;
			this.Left.CommitWithValue(Mathf.Max(0f, -this.X), updateTick, deltaTime);
			this.Right.CommitWithValue(Mathf.Max(0f, this.X), updateTick, deltaTime);
			if (InputManager.InvertYAxis)
			{
				this.Up.CommitWithValue(Mathf.Max(0f, -this.Y), updateTick, deltaTime);
				this.Down.CommitWithValue(Mathf.Max(0f, this.Y), updateTick, deltaTime);
			}
			else
			{
				this.Up.CommitWithValue(Mathf.Max(0f, this.Y), updateTick, deltaTime);
				this.Down.CommitWithValue(Mathf.Max(0f, -this.Y), updateTick, deltaTime);
			}
			this.thisState = this.Up.State || this.Down.State || this.Left.State || this.Right.State;
			if (this.clearInputState)
			{
				this.lastState = this.thisState;
				this.lastValue = this.thisValue;
				this.clearInputState = false;
				this.HasChanged = false;
				return;
			}
			if (this.thisValue != this.lastValue)
			{
				this.UpdateTick = updateTick;
				this.HasChanged = true;
				return;
			}
			this.HasChanged = false;
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x000B841E File Offset: 0x000B661E
		// (set) Token: 0x06002168 RID: 8552 RVA: 0x000B8428 File Offset: 0x000B6628
		public float Sensitivity
		{
			get
			{
				return this.sensitivity;
			}
			set
			{
				this.sensitivity = Mathf.Clamp01(value);
				this.Left.Sensitivity = this.sensitivity;
				this.Right.Sensitivity = this.sensitivity;
				this.Up.Sensitivity = this.sensitivity;
				this.Down.Sensitivity = this.sensitivity;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000B8485 File Offset: 0x000B6685
		// (set) Token: 0x0600216A RID: 8554 RVA: 0x000B8490 File Offset: 0x000B6690
		public float StateThreshold
		{
			get
			{
				return this.stateThreshold;
			}
			set
			{
				this.stateThreshold = Mathf.Clamp01(value);
				this.Left.StateThreshold = this.stateThreshold;
				this.Right.StateThreshold = this.stateThreshold;
				this.Up.StateThreshold = this.stateThreshold;
				this.Down.StateThreshold = this.stateThreshold;
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x0600216B RID: 8555 RVA: 0x000B84ED File Offset: 0x000B66ED
		// (set) Token: 0x0600216C RID: 8556 RVA: 0x000B84F8 File Offset: 0x000B66F8
		public float LowerDeadZone
		{
			get
			{
				return this.lowerDeadZone;
			}
			set
			{
				this.lowerDeadZone = Mathf.Clamp01(value);
				this.Left.LowerDeadZone = this.lowerDeadZone;
				this.Right.LowerDeadZone = this.lowerDeadZone;
				this.Up.LowerDeadZone = this.lowerDeadZone;
				this.Down.LowerDeadZone = this.lowerDeadZone;
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x0600216D RID: 8557 RVA: 0x000B8555 File Offset: 0x000B6755
		// (set) Token: 0x0600216E RID: 8558 RVA: 0x000B8560 File Offset: 0x000B6760
		public float UpperDeadZone
		{
			get
			{
				return this.upperDeadZone;
			}
			set
			{
				this.upperDeadZone = Mathf.Clamp01(value);
				this.Left.UpperDeadZone = this.upperDeadZone;
				this.Right.UpperDeadZone = this.upperDeadZone;
				this.Up.UpperDeadZone = this.upperDeadZone;
				this.Down.UpperDeadZone = this.upperDeadZone;
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x000B85BD File Offset: 0x000B67BD
		public bool State
		{
			get
			{
				return this.thisState;
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x000B85C5 File Offset: 0x000B67C5
		public bool LastState
		{
			get
			{
				return this.lastState;
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x000B85CD File Offset: 0x000B67CD
		public Vector2 Value
		{
			get
			{
				return this.thisValue;
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06002172 RID: 8562 RVA: 0x000B85D5 File Offset: 0x000B67D5
		public Vector2 LastValue
		{
			get
			{
				return this.lastValue;
			}
		}

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06002173 RID: 8563 RVA: 0x000B85DD File Offset: 0x000B67DD
		public Vector2 Vector
		{
			get
			{
				return this.thisValue;
			}
		}

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06002174 RID: 8564 RVA: 0x000B85E5 File Offset: 0x000B67E5
		// (set) Token: 0x06002175 RID: 8565 RVA: 0x000B85ED File Offset: 0x000B67ED
		public bool HasChanged { get; protected set; }

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x000B85F6 File Offset: 0x000B67F6
		public bool IsPressed
		{
			get
			{
				return this.thisState;
			}
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06002177 RID: 8567 RVA: 0x000B85FE File Offset: 0x000B67FE
		public bool WasPressed
		{
			get
			{
				return this.thisState && !this.lastState;
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x000B8613 File Offset: 0x000B6813
		public bool WasReleased
		{
			get
			{
				return !this.thisState && this.lastState;
			}
		}

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x06002179 RID: 8569 RVA: 0x000B8625 File Offset: 0x000B6825
		public float Angle
		{
			get
			{
				return Utility.VectorToAngle(this.thisValue);
			}
		}

		// Token: 0x0600217A RID: 8570 RVA: 0x000B8632 File Offset: 0x000B6832
		public static implicit operator bool(TwoAxisInputControl instance)
		{
			return instance.thisState;
		}

		// Token: 0x0600217B RID: 8571 RVA: 0x000B863A File Offset: 0x000B683A
		public static implicit operator Vector2(TwoAxisInputControl instance)
		{
			return instance.thisValue;
		}

		// Token: 0x0600217C RID: 8572 RVA: 0x000B8642 File Offset: 0x000B6842
		public static implicit operator Vector3(TwoAxisInputControl instance)
		{
			return instance.thisValue;
		}

		// Token: 0x04001CA9 RID: 7337
		public static readonly TwoAxisInputControl Null = new TwoAxisInputControl();

		// Token: 0x04001CB1 RID: 7345
		public DeadZoneFunc DeadZoneFunc = new DeadZoneFunc(DeadZone.Circular);

		// Token: 0x04001CB2 RID: 7346
		private float sensitivity = 1f;

		// Token: 0x04001CB3 RID: 7347
		private float lowerDeadZone;

		// Token: 0x04001CB4 RID: 7348
		private float upperDeadZone = 1f;

		// Token: 0x04001CB5 RID: 7349
		private float stateThreshold;

		// Token: 0x04001CB6 RID: 7350
		public bool Raw;

		// Token: 0x04001CB7 RID: 7351
		private bool thisState;

		// Token: 0x04001CB8 RID: 7352
		private bool lastState;

		// Token: 0x04001CB9 RID: 7353
		private Vector2 thisValue;

		// Token: 0x04001CBA RID: 7354
		private Vector2 lastValue;

		// Token: 0x04001CBB RID: 7355
		private bool clearInputState;
	}
}
