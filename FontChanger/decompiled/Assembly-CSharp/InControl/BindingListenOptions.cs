using System;

namespace InControl
{
	// Token: 0x020002E5 RID: 741
	public class BindingListenOptions
	{
		// Token: 0x06001FDF RID: 8159 RVA: 0x000B355B File Offset: 0x000B175B
		public bool CallOnBindingFound(PlayerAction playerAction, BindingSource bindingSource)
		{
			return this.OnBindingFound == null || this.OnBindingFound(playerAction, bindingSource);
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000B3574 File Offset: 0x000B1774
		public void CallOnBindingAdded(PlayerAction playerAction, BindingSource bindingSource)
		{
			if (this.OnBindingAdded != null)
			{
				this.OnBindingAdded(playerAction, bindingSource);
			}
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000B358B File Offset: 0x000B178B
		public void CallOnBindingRejected(PlayerAction playerAction, BindingSource bindingSource, BindingSourceRejectionType bindingSourceRejectionType)
		{
			if (this.OnBindingRejected != null)
			{
				this.OnBindingRejected(playerAction, bindingSource, bindingSourceRejectionType);
			}
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000B35A3 File Offset: 0x000B17A3
		public void CallOnBindingEnded(PlayerAction playerAction)
		{
			if (this.OnBindingEnded != null)
			{
				this.OnBindingEnded(playerAction);
			}
		}

		// Token: 0x04001AE6 RID: 6886
		public bool IncludeControllers = true;

		// Token: 0x04001AE7 RID: 6887
		public bool IncludeUnknownControllers;

		// Token: 0x04001AE8 RID: 6888
		public bool IncludeNonStandardControls = true;

		// Token: 0x04001AE9 RID: 6889
		public bool IncludeMouseButtons;

		// Token: 0x04001AEA RID: 6890
		public bool IncludeMouseScrollWheel;

		// Token: 0x04001AEB RID: 6891
		public bool IncludeKeys = true;

		// Token: 0x04001AEC RID: 6892
		public bool IncludeModifiersAsFirstClassKeys;

		// Token: 0x04001AED RID: 6893
		public uint MaxAllowedBindings;

		// Token: 0x04001AEE RID: 6894
		public uint MaxAllowedBindingsPerType;

		// Token: 0x04001AEF RID: 6895
		public bool AllowDuplicateBindingsPerSet;

		// Token: 0x04001AF0 RID: 6896
		public bool UnsetDuplicateBindingsOnSet;

		// Token: 0x04001AF1 RID: 6897
		public bool RejectRedundantBindings;

		// Token: 0x04001AF2 RID: 6898
		public BindingSource ReplaceBinding;

		// Token: 0x04001AF3 RID: 6899
		public Func<PlayerAction, BindingSource, bool> OnBindingFound;

		// Token: 0x04001AF4 RID: 6900
		public Action<PlayerAction, BindingSource> OnBindingAdded;

		// Token: 0x04001AF5 RID: 6901
		public Action<PlayerAction, BindingSource, BindingSourceRejectionType> OnBindingRejected;

		// Token: 0x04001AF6 RID: 6902
		public Action<PlayerAction> OnBindingEnded;
	}
}
