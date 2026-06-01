using System;

namespace InControl
{
	// Token: 0x020002F7 RID: 759
	public class PlayerTwoAxisAction : TwoAxisInputControl
	{
		// Token: 0x17000328 RID: 808
		// (get) Token: 0x060020C4 RID: 8388 RVA: 0x000B6A8F File Offset: 0x000B4C8F
		// (set) Token: 0x060020C5 RID: 8389 RVA: 0x000B6A97 File Offset: 0x000B4C97
		public bool InvertXAxis { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x060020C6 RID: 8390 RVA: 0x000B6AA0 File Offset: 0x000B4CA0
		// (set) Token: 0x060020C7 RID: 8391 RVA: 0x000B6AA8 File Offset: 0x000B4CA8
		public bool InvertYAxis { get; set; }

		// Token: 0x140000CA RID: 202
		// (add) Token: 0x060020C8 RID: 8392 RVA: 0x000B6AB4 File Offset: 0x000B4CB4
		// (remove) Token: 0x060020C9 RID: 8393 RVA: 0x000B6AEC File Offset: 0x000B4CEC
		public event Action<BindingSourceType> OnLastInputTypeChanged;

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x060020CA RID: 8394 RVA: 0x000B6B21 File Offset: 0x000B4D21
		// (set) Token: 0x060020CB RID: 8395 RVA: 0x000B6B29 File Offset: 0x000B4D29
		public object UserData { get; set; }

		// Token: 0x060020CC RID: 8396 RVA: 0x000B6B32 File Offset: 0x000B4D32
		internal PlayerTwoAxisAction(PlayerAction negativeXAction, PlayerAction positiveXAction, PlayerAction negativeYAction, PlayerAction positiveYAction)
		{
			this.negativeXAction = negativeXAction;
			this.positiveXAction = positiveXAction;
			this.negativeYAction = negativeYAction;
			this.positiveYAction = positiveYAction;
			this.InvertXAxis = false;
			this.InvertYAxis = false;
			this.Raw = true;
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000B6B6C File Offset: 0x000B4D6C
		internal void Update(ulong updateTick, float deltaTime)
		{
			this.ProcessActionUpdate(this.negativeXAction);
			this.ProcessActionUpdate(this.positiveXAction);
			this.ProcessActionUpdate(this.negativeYAction);
			this.ProcessActionUpdate(this.positiveYAction);
			float num = Utility.ValueFromSides(this.negativeXAction, this.positiveXAction, this.InvertXAxis);
			float num2 = Utility.ValueFromSides(this.negativeYAction, this.positiveYAction, InputManager.InvertYAxis || this.InvertYAxis);
			base.UpdateWithAxes(num, num2, updateTick, deltaTime);
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000B6C04 File Offset: 0x000B4E04
		private void ProcessActionUpdate(PlayerAction action)
		{
			BindingSourceType bindingSourceType = this.LastInputType;
			if (action.UpdateTick > base.UpdateTick)
			{
				base.UpdateTick = action.UpdateTick;
				bindingSourceType = action.LastInputType;
			}
			if (this.LastInputType != bindingSourceType)
			{
				this.LastInputType = bindingSourceType;
				if (this.OnLastInputTypeChanged != null)
				{
					this.OnLastInputTypeChanged(bindingSourceType);
				}
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060020CF RID: 8399 RVA: 0x000B6C5D File Offset: 0x000B4E5D
		// (set) Token: 0x060020D0 RID: 8400 RVA: 0x000B6C64 File Offset: 0x000B4E64
		[Obsolete("Please set this property on device controls directly. It does nothing here.")]
		public new float LowerDeadZone
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060020D1 RID: 8401 RVA: 0x000B6C66 File Offset: 0x000B4E66
		// (set) Token: 0x060020D2 RID: 8402 RVA: 0x000B6C6D File Offset: 0x000B4E6D
		[Obsolete("Please set this property on device controls directly. It does nothing here.")]
		public new float UpperDeadZone
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		// Token: 0x04001BCA RID: 7114
		private PlayerAction negativeXAction;

		// Token: 0x04001BCB RID: 7115
		private PlayerAction positiveXAction;

		// Token: 0x04001BCC RID: 7116
		private PlayerAction negativeYAction;

		// Token: 0x04001BCD RID: 7117
		private PlayerAction positiveYAction;

		// Token: 0x04001BD0 RID: 7120
		public BindingSourceType LastInputType;
	}
}
