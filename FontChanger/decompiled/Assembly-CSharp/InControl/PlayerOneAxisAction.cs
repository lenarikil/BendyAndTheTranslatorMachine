using System;

namespace InControl
{
	// Token: 0x020002F6 RID: 758
	public class PlayerOneAxisAction : OneAxisInputControl
	{
		// Token: 0x140000C9 RID: 201
		// (add) Token: 0x060020B9 RID: 8377 RVA: 0x000B693C File Offset: 0x000B4B3C
		// (remove) Token: 0x060020BA RID: 8378 RVA: 0x000B6974 File Offset: 0x000B4B74
		public event Action<BindingSourceType> OnLastInputTypeChanged;

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x060020BB RID: 8379 RVA: 0x000B69A9 File Offset: 0x000B4BA9
		// (set) Token: 0x060020BC RID: 8380 RVA: 0x000B69B1 File Offset: 0x000B4BB1
		public object UserData { get; set; }

		// Token: 0x060020BD RID: 8381 RVA: 0x000B69BA File Offset: 0x000B4BBA
		internal PlayerOneAxisAction(PlayerAction negativeAction, PlayerAction positiveAction)
		{
			this.negativeAction = negativeAction;
			this.positiveAction = positiveAction;
			this.Raw = true;
		}

		// Token: 0x060020BE RID: 8382 RVA: 0x000B69D8 File Offset: 0x000B4BD8
		internal void Update(ulong updateTick, float deltaTime)
		{
			this.ProcessActionUpdate(this.negativeAction);
			this.ProcessActionUpdate(this.positiveAction);
			float num = Utility.ValueFromSides(this.negativeAction, this.positiveAction);
			base.CommitWithValue(num, updateTick, deltaTime);
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x000B6A24 File Offset: 0x000B4C24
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

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000B6A7D File Offset: 0x000B4C7D
		// (set) Token: 0x060020C1 RID: 8385 RVA: 0x000B6A84 File Offset: 0x000B4C84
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

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x060020C2 RID: 8386 RVA: 0x000B6A86 File Offset: 0x000B4C86
		// (set) Token: 0x060020C3 RID: 8387 RVA: 0x000B6A8D File Offset: 0x000B4C8D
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

		// Token: 0x04001BC5 RID: 7109
		private PlayerAction negativeAction;

		// Token: 0x04001BC6 RID: 7110
		private PlayerAction positiveAction;

		// Token: 0x04001BC7 RID: 7111
		public BindingSourceType LastInputType;
	}
}
