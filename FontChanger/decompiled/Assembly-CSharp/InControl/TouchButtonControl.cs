using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000320 RID: 800
	public class TouchButtonControl : TouchControl
	{
		// Token: 0x060022F6 RID: 8950 RVA: 0x000BD697 File Offset: 0x000BB897
		public override void CreateControl()
		{
			this.button.Create("Button", base.transform, 1000);
		}

		// Token: 0x060022F7 RID: 8951 RVA: 0x000BD6B4 File Offset: 0x000BB8B4
		public override void DestroyControl()
		{
			this.button.Delete();
			if (this.currentTouch != null)
			{
				this.TouchEnded(this.currentTouch);
				this.currentTouch = null;
			}
		}

		// Token: 0x060022F8 RID: 8952 RVA: 0x000BD6DC File Offset: 0x000BB8DC
		public override void ConfigureControl()
		{
			base.transform.position = base.OffsetToWorldPosition(this.anchor, this.offset, this.offsetUnitType, this.lockAspectRatio);
			this.button.Update(true);
		}

		// Token: 0x060022F9 RID: 8953 RVA: 0x000BD713 File Offset: 0x000BB913
		public override void DrawGizmos()
		{
			this.button.DrawGizmos(this.ButtonPosition, Color.yellow);
		}

		// Token: 0x060022FA RID: 8954 RVA: 0x000BD72B File Offset: 0x000BB92B
		private void Update()
		{
			if (this.dirty)
			{
				this.ConfigureControl();
				this.dirty = false;
				return;
			}
			this.button.Update();
		}

		// Token: 0x060022FB RID: 8955 RVA: 0x000BD750 File Offset: 0x000BB950
		public override void SubmitControlState(ulong updateTick, float deltaTime)
		{
			if (this.pressureSensitive)
			{
				float num = 0f;
				if (this.currentTouch == null)
				{
					if (this.allowSlideToggle)
					{
						int touchCount = TouchManager.TouchCount;
						for (int i = 0; i < touchCount; i++)
						{
							Touch touch = TouchManager.GetTouch(i);
							if (this.button.Contains(touch))
							{
								num = Utility.Max(num, touch.normalizedPressure);
							}
						}
					}
				}
				else
				{
					num = this.currentTouch.normalizedPressure;
				}
				this.ButtonState = num > 0f;
				base.SubmitButtonValue(this.target, num, updateTick, deltaTime);
				return;
			}
			if (this.currentTouch == null && this.allowSlideToggle)
			{
				this.ButtonState = false;
				int touchCount2 = TouchManager.TouchCount;
				for (int j = 0; j < touchCount2; j++)
				{
					this.ButtonState = this.ButtonState || this.button.Contains(TouchManager.GetTouch(j));
				}
			}
			base.SubmitButtonState(this.target, this.ButtonState, updateTick, deltaTime);
		}

		// Token: 0x060022FC RID: 8956 RVA: 0x000BD841 File Offset: 0x000BBA41
		public override void CommitControlState(ulong updateTick, float deltaTime)
		{
			base.CommitButton(this.target);
		}

		// Token: 0x060022FD RID: 8957 RVA: 0x000BD84F File Offset: 0x000BBA4F
		public override void TouchBegan(Touch touch)
		{
			if (this.currentTouch != null)
			{
				return;
			}
			if (this.button.Contains(touch))
			{
				this.ButtonState = true;
				this.currentTouch = touch;
			}
		}

		// Token: 0x060022FE RID: 8958 RVA: 0x000BD876 File Offset: 0x000BBA76
		public override void TouchMoved(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			if (this.toggleOnLeave && !this.button.Contains(touch))
			{
				this.ButtonState = false;
				this.currentTouch = null;
			}
		}

		// Token: 0x060022FF RID: 8959 RVA: 0x000BD8A6 File Offset: 0x000BBAA6
		public override void TouchEnded(Touch touch)
		{
			if (this.currentTouch != touch)
			{
				return;
			}
			this.ButtonState = false;
			this.currentTouch = null;
		}

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06002300 RID: 8960 RVA: 0x000BD8C0 File Offset: 0x000BBAC0
		// (set) Token: 0x06002301 RID: 8961 RVA: 0x000BD8C8 File Offset: 0x000BBAC8
		private bool ButtonState
		{
			get
			{
				return this.buttonState;
			}
			set
			{
				if (this.buttonState != value)
				{
					this.buttonState = value;
					this.button.State = value;
				}
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x06002302 RID: 8962 RVA: 0x000BD8E6 File Offset: 0x000BBAE6
		// (set) Token: 0x06002303 RID: 8963 RVA: 0x000BD90C File Offset: 0x000BBB0C
		public Vector3 ButtonPosition
		{
			get
			{
				if (!this.button.Ready)
				{
					return base.transform.position;
				}
				return this.button.Position;
			}
			set
			{
				if (this.button.Ready)
				{
					this.button.Position = value;
				}
			}
		}

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06002304 RID: 8964 RVA: 0x000BD927 File Offset: 0x000BBB27
		// (set) Token: 0x06002305 RID: 8965 RVA: 0x000BD92F File Offset: 0x000BBB2F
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

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06002306 RID: 8966 RVA: 0x000BD948 File Offset: 0x000BBB48
		// (set) Token: 0x06002307 RID: 8967 RVA: 0x000BD950 File Offset: 0x000BBB50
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

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06002308 RID: 8968 RVA: 0x000BD96E File Offset: 0x000BBB6E
		// (set) Token: 0x06002309 RID: 8969 RVA: 0x000BD976 File Offset: 0x000BBB76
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

		// Token: 0x04001D98 RID: 7576
		[Header("Position")]
		[SerializeField]
		private TouchControlAnchor anchor = TouchControlAnchor.BottomRight;

		// Token: 0x04001D99 RID: 7577
		[SerializeField]
		private TouchUnitType offsetUnitType;

		// Token: 0x04001D9A RID: 7578
		[SerializeField]
		private Vector2 offset = new Vector2(-10f, 10f);

		// Token: 0x04001D9B RID: 7579
		[SerializeField]
		private bool lockAspectRatio = true;

		// Token: 0x04001D9C RID: 7580
		[Header("Options")]
		public TouchControl.ButtonTarget target = TouchControl.ButtonTarget.Action1;

		// Token: 0x04001D9D RID: 7581
		public bool allowSlideToggle = true;

		// Token: 0x04001D9E RID: 7582
		public bool toggleOnLeave;

		// Token: 0x04001D9F RID: 7583
		public bool pressureSensitive;

		// Token: 0x04001DA0 RID: 7584
		[Header("Sprites")]
		public TouchSprite button = new TouchSprite(15f);

		// Token: 0x04001DA1 RID: 7585
		private bool buttonState;

		// Token: 0x04001DA2 RID: 7586
		private Touch currentTouch;

		// Token: 0x04001DA3 RID: 7587
		private bool dirty;
	}
}
