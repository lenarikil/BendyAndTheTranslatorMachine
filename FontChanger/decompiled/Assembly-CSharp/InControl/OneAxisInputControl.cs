using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000306 RID: 774
	public class OneAxisInputControl : IInputControl
	{
		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06002131 RID: 8497 RVA: 0x000B7B5D File Offset: 0x000B5D5D
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x000B7B65 File Offset: 0x000B5D65
		public ulong UpdateTick { get; protected set; }

		// Token: 0x06002133 RID: 8499 RVA: 0x000B7B70 File Offset: 0x000B5D70
		private void PrepareForUpdate(ulong updateTick)
		{
			if (this.isNullControl)
			{
				return;
			}
			if (updateTick < this.pendingTick)
			{
				throw new InvalidOperationException("Cannot be updated with an earlier tick.");
			}
			if (this.pendingCommit && updateTick != this.pendingTick)
			{
				throw new InvalidOperationException("Cannot be updated for a new tick until pending tick is committed.");
			}
			if (updateTick > this.pendingTick)
			{
				this.lastState = this.thisState;
				this.nextState.Reset();
				this.pendingTick = updateTick;
				this.pendingCommit = true;
			}
		}

		// Token: 0x06002134 RID: 8500 RVA: 0x000B7BE4 File Offset: 0x000B5DE4
		public bool UpdateWithState(bool state, ulong updateTick, float deltaTime)
		{
			if (this.isNullControl)
			{
				return false;
			}
			this.PrepareForUpdate(updateTick);
			this.nextState.Set(state || this.nextState.State);
			return state;
		}

		// Token: 0x06002135 RID: 8501 RVA: 0x000B7C14 File Offset: 0x000B5E14
		public bool UpdateWithValue(float value, ulong updateTick, float deltaTime)
		{
			if (this.isNullControl)
			{
				return false;
			}
			this.PrepareForUpdate(updateTick);
			if (Utility.Abs(value) > Utility.Abs(this.nextState.RawValue))
			{
				this.nextState.RawValue = value;
				if (!this.Raw)
				{
					value = Utility.ApplyDeadZone(value, this.lowerDeadZone, this.upperDeadZone);
				}
				this.nextState.Set(value, this.stateThreshold);
				return true;
			}
			return false;
		}

		// Token: 0x06002136 RID: 8502 RVA: 0x000B7C88 File Offset: 0x000B5E88
		internal bool UpdateWithRawValue(float value, ulong updateTick, float deltaTime)
		{
			if (this.isNullControl)
			{
				return false;
			}
			this.Raw = true;
			this.PrepareForUpdate(updateTick);
			if (Utility.Abs(value) > Utility.Abs(this.nextState.RawValue))
			{
				this.nextState.RawValue = value;
				this.nextState.Set(value, this.stateThreshold);
				return true;
			}
			return false;
		}

		// Token: 0x06002137 RID: 8503 RVA: 0x000B7CE8 File Offset: 0x000B5EE8
		internal void SetValue(float value, ulong updateTick)
		{
			if (this.isNullControl)
			{
				return;
			}
			if (updateTick > this.pendingTick)
			{
				this.lastState = this.thisState;
				this.nextState.Reset();
				this.pendingTick = updateTick;
				this.pendingCommit = true;
			}
			this.nextState.RawValue = value;
			this.nextState.Set(value, this.StateThreshold);
		}

		// Token: 0x06002138 RID: 8504 RVA: 0x000B7D4A File Offset: 0x000B5F4A
		public void ClearInputState()
		{
			this.lastState.Reset();
			this.thisState.Reset();
			this.nextState.Reset();
			this.wasRepeated = false;
			this.clearInputState = true;
		}

		// Token: 0x06002139 RID: 8505 RVA: 0x000B7D7C File Offset: 0x000B5F7C
		public void Commit()
		{
			if (this.isNullControl)
			{
				return;
			}
			this.pendingCommit = false;
			this.thisState = this.nextState;
			if (this.clearInputState)
			{
				this.lastState = this.nextState;
				this.UpdateTick = this.pendingTick;
				this.clearInputState = false;
				return;
			}
			bool state = this.lastState.State;
			bool state2 = this.thisState.State;
			this.wasRepeated = false;
			if (state && !state2)
			{
				this.nextRepeatTime = 0f;
			}
			else if (state2)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (state != state2)
				{
					this.nextRepeatTime = realtimeSinceStartup + this.FirstRepeatDelay;
				}
				else if (realtimeSinceStartup >= this.nextRepeatTime)
				{
					this.wasRepeated = true;
					this.nextRepeatTime = realtimeSinceStartup + this.RepeatDelay;
				}
			}
			if (this.thisState != this.lastState)
			{
				this.UpdateTick = this.pendingTick;
			}
		}

		// Token: 0x0600213A RID: 8506 RVA: 0x000B7E59 File Offset: 0x000B6059
		public void CommitWithState(bool state, ulong updateTick, float deltaTime)
		{
			this.UpdateWithState(state, updateTick, deltaTime);
			this.Commit();
		}

		// Token: 0x0600213B RID: 8507 RVA: 0x000B7E6B File Offset: 0x000B606B
		public void CommitWithValue(float value, ulong updateTick, float deltaTime)
		{
			this.UpdateWithValue(value, updateTick, deltaTime);
			this.Commit();
		}

		// Token: 0x0600213C RID: 8508 RVA: 0x000B7E80 File Offset: 0x000B6080
		internal void CommitWithSides(InputControl negativeSide, InputControl positiveSide, ulong updateTick, float deltaTime)
		{
			this.LowerDeadZone = Mathf.Max(negativeSide.LowerDeadZone, positiveSide.LowerDeadZone);
			this.UpperDeadZone = Mathf.Min(negativeSide.UpperDeadZone, positiveSide.UpperDeadZone);
			this.Raw = negativeSide.Raw || positiveSide.Raw;
			float num = Utility.ValueFromSides(negativeSide.RawValue, positiveSide.RawValue);
			this.CommitWithValue(num, updateTick, deltaTime);
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x0600213D RID: 8509 RVA: 0x000B7EEE File Offset: 0x000B60EE
		public bool State
		{
			get
			{
				return this.Enabled && this.thisState.State;
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x0600213E RID: 8510 RVA: 0x000B7F05 File Offset: 0x000B6105
		public bool LastState
		{
			get
			{
				return this.Enabled && this.lastState.State;
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x0600213F RID: 8511 RVA: 0x000B7F1C File Offset: 0x000B611C
		public float Value
		{
			get
			{
				if (!this.Enabled)
				{
					return 0f;
				}
				return this.thisState.Value;
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x000B7F37 File Offset: 0x000B6137
		public float LastValue
		{
			get
			{
				if (!this.Enabled)
				{
					return 0f;
				}
				return this.lastState.Value;
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06002141 RID: 8513 RVA: 0x000B7F52 File Offset: 0x000B6152
		public float RawValue
		{
			get
			{
				if (!this.Enabled)
				{
					return 0f;
				}
				return this.thisState.RawValue;
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x000B7F6D File Offset: 0x000B616D
		internal float NextRawValue
		{
			get
			{
				if (!this.Enabled)
				{
					return 0f;
				}
				return this.nextState.RawValue;
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06002143 RID: 8515 RVA: 0x000B7F88 File Offset: 0x000B6188
		internal bool HasInput
		{
			get
			{
				return this.Enabled && Utility.IsNotZero(this.thisState.Value);
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x000B7FA4 File Offset: 0x000B61A4
		public bool HasChanged
		{
			get
			{
				return this.Enabled && this.thisState != this.lastState;
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06002145 RID: 8517 RVA: 0x000B7FC1 File Offset: 0x000B61C1
		public bool IsPressed
		{
			get
			{
				return this.Enabled && this.thisState.State;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x000B7FD8 File Offset: 0x000B61D8
		public bool WasPressed
		{
			get
			{
				return this.Enabled && this.thisState && !this.lastState;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06002147 RID: 8519 RVA: 0x000B7FFF File Offset: 0x000B61FF
		public bool WasReleased
		{
			get
			{
				return this.Enabled && !this.thisState && this.lastState;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x000B8023 File Offset: 0x000B6223
		public bool WasRepeated
		{
			get
			{
				return this.Enabled && this.wasRepeated;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x000B8035 File Offset: 0x000B6235
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x000B803D File Offset: 0x000B623D
		public float Sensitivity
		{
			get
			{
				return this.sensitivity;
			}
			set
			{
				this.sensitivity = Mathf.Clamp01(value);
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600214B RID: 8523 RVA: 0x000B804B File Offset: 0x000B624B
		// (set) Token: 0x0600214C RID: 8524 RVA: 0x000B8053 File Offset: 0x000B6253
		public float LowerDeadZone
		{
			get
			{
				return this.lowerDeadZone;
			}
			set
			{
				this.lowerDeadZone = Mathf.Clamp01(value);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600214D RID: 8525 RVA: 0x000B8061 File Offset: 0x000B6261
		// (set) Token: 0x0600214E RID: 8526 RVA: 0x000B8069 File Offset: 0x000B6269
		public float UpperDeadZone
		{
			get
			{
				return this.upperDeadZone;
			}
			set
			{
				this.upperDeadZone = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600214F RID: 8527 RVA: 0x000B8077 File Offset: 0x000B6277
		// (set) Token: 0x06002150 RID: 8528 RVA: 0x000B807F File Offset: 0x000B627F
		public float StateThreshold
		{
			get
			{
				return this.stateThreshold;
			}
			set
			{
				this.stateThreshold = Mathf.Clamp01(value);
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06002151 RID: 8529 RVA: 0x000B808D File Offset: 0x000B628D
		public bool IsNullControl
		{
			get
			{
				return this.isNullControl;
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x000B8095 File Offset: 0x000B6295
		public static implicit operator bool(OneAxisInputControl instance)
		{
			return instance.State;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x000B809D File Offset: 0x000B629D
		public static implicit operator float(OneAxisInputControl instance)
		{
			return instance.Value;
		}

		// Token: 0x04001C97 RID: 7319
		private float sensitivity = 1f;

		// Token: 0x04001C98 RID: 7320
		private float lowerDeadZone;

		// Token: 0x04001C99 RID: 7321
		private float upperDeadZone = 1f;

		// Token: 0x04001C9A RID: 7322
		private float stateThreshold;

		// Token: 0x04001C9B RID: 7323
		protected bool isNullControl;

		// Token: 0x04001C9C RID: 7324
		public float FirstRepeatDelay = 0.8f;

		// Token: 0x04001C9D RID: 7325
		public float RepeatDelay = 0.1f;

		// Token: 0x04001C9E RID: 7326
		public bool Raw;

		// Token: 0x04001C9F RID: 7327
		internal bool Enabled = true;

		// Token: 0x04001CA0 RID: 7328
		private ulong pendingTick;

		// Token: 0x04001CA1 RID: 7329
		private bool pendingCommit;

		// Token: 0x04001CA2 RID: 7330
		private float nextRepeatTime;

		// Token: 0x04001CA3 RID: 7331
		private float lastPressedTime;

		// Token: 0x04001CA4 RID: 7332
		private bool wasRepeated;

		// Token: 0x04001CA5 RID: 7333
		private bool clearInputState;

		// Token: 0x04001CA6 RID: 7334
		private InputControlState lastState;

		// Token: 0x04001CA7 RID: 7335
		private InputControlState nextState;

		// Token: 0x04001CA8 RID: 7336
		private InputControlState thisState;
	}
}
