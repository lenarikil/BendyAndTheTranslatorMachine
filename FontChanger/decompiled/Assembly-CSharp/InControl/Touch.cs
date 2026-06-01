using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000326 RID: 806
	public class Touch
	{
		// Token: 0x06002346 RID: 9030 RVA: 0x000BE982 File Offset: 0x000BCB82
		internal Touch()
		{
			this.fingerId = Touch.FingerID_None;
			this.phase = TouchPhase.Ended;
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000BE99C File Offset: 0x000BCB9C
		internal void Reset()
		{
			this.fingerId = Touch.FingerID_None;
			this.phase = TouchPhase.Ended;
			this.tapCount = 0;
			this.position = Vector2.zero;
			this.deltaPosition = Vector2.zero;
			this.lastPosition = Vector2.zero;
			this.deltaTime = 0f;
			this.updateTick = 0UL;
			this.type = TouchType.Direct;
			this.altitudeAngle = 0f;
			this.azimuthAngle = 0f;
			this.maximumPossiblePressure = 1f;
			this.pressure = 0f;
			this.radius = 0f;
			this.radiusVariance = 0f;
		}

		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x06002348 RID: 9032 RVA: 0x000BEA3F File Offset: 0x000BCC3F
		public float normalizedPressure
		{
			get
			{
				return Mathf.Clamp(this.pressure / this.maximumPossiblePressure, 0.001f, 1f);
			}
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000BEA60 File Offset: 0x000BCC60
		internal void SetWithTouchData(Touch touch, ulong updateTick, float deltaTime)
		{
			this.phase = touch.phase;
			this.tapCount = touch.tapCount;
			this.altitudeAngle = touch.altitudeAngle;
			this.azimuthAngle = touch.azimuthAngle;
			this.maximumPossiblePressure = touch.maximumPossiblePressure;
			this.pressure = touch.pressure;
			this.radius = touch.radius;
			this.radiusVariance = touch.radiusVariance;
			Vector2 vector = touch.position;
			if (vector.x < 0f)
			{
				vector.x = (float)Screen.width + vector.x;
			}
			if (this.phase == TouchPhase.Began)
			{
				this.deltaPosition = Vector2.zero;
				this.lastPosition = vector;
				this.position = vector;
			}
			else
			{
				if (this.phase == TouchPhase.Stationary)
				{
					this.phase = TouchPhase.Moved;
				}
				this.deltaPosition = vector - this.lastPosition;
				this.lastPosition = this.position;
				this.position = vector;
			}
			this.deltaTime = deltaTime;
			this.updateTick = updateTick;
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000BEB64 File Offset: 0x000BCD64
		internal bool SetWithMouseData(ulong updateTick, float deltaTime)
		{
			if (Input.touchCount > 0)
			{
				return false;
			}
			Vector2 vector = new Vector2(Mathf.Round(Input.mousePosition.x), Mathf.Round(Input.mousePosition.y));
			if (Input.GetMouseButtonDown(0))
			{
				this.phase = TouchPhase.Began;
				this.pressure = 1f;
				this.maximumPossiblePressure = 1f;
				this.tapCount = 1;
				this.type = TouchType.Mouse;
				this.deltaPosition = Vector2.zero;
				this.lastPosition = vector;
				this.position = vector;
				this.deltaTime = deltaTime;
				this.updateTick = updateTick;
				return true;
			}
			if (Input.GetMouseButtonUp(0))
			{
				this.phase = TouchPhase.Ended;
				this.pressure = 0f;
				this.maximumPossiblePressure = 1f;
				this.tapCount = 1;
				this.type = TouchType.Mouse;
				this.deltaPosition = vector - this.lastPosition;
				this.lastPosition = this.position;
				this.position = vector;
				this.deltaTime = deltaTime;
				this.updateTick = updateTick;
				return true;
			}
			if (Input.GetMouseButton(0))
			{
				this.phase = TouchPhase.Moved;
				this.pressure = 1f;
				this.maximumPossiblePressure = 1f;
				this.tapCount = 1;
				this.type = TouchType.Mouse;
				this.deltaPosition = vector - this.lastPosition;
				this.lastPosition = this.position;
				this.position = vector;
				this.deltaTime = deltaTime;
				this.updateTick = updateTick;
				return true;
			}
			return false;
		}

		// Token: 0x04001DED RID: 7661
		public static readonly int FingerID_None = -1;

		// Token: 0x04001DEE RID: 7662
		public static readonly int FingerID_Mouse = -2;

		// Token: 0x04001DEF RID: 7663
		public int fingerId;

		// Token: 0x04001DF0 RID: 7664
		public TouchPhase phase;

		// Token: 0x04001DF1 RID: 7665
		public int tapCount;

		// Token: 0x04001DF2 RID: 7666
		public Vector2 position;

		// Token: 0x04001DF3 RID: 7667
		public Vector2 deltaPosition;

		// Token: 0x04001DF4 RID: 7668
		public Vector2 lastPosition;

		// Token: 0x04001DF5 RID: 7669
		public float deltaTime;

		// Token: 0x04001DF6 RID: 7670
		public ulong updateTick;

		// Token: 0x04001DF7 RID: 7671
		public TouchType type;

		// Token: 0x04001DF8 RID: 7672
		public float altitudeAngle;

		// Token: 0x04001DF9 RID: 7673
		public float azimuthAngle;

		// Token: 0x04001DFA RID: 7674
		public float maximumPossiblePressure;

		// Token: 0x04001DFB RID: 7675
		public float pressure;

		// Token: 0x04001DFC RID: 7676
		public float radius;

		// Token: 0x04001DFD RID: 7677
		public float radiusVariance;
	}
}
