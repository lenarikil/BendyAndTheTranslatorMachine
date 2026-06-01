using System;

namespace System.ComponentModel.Design
{
	// Token: 0x02000456 RID: 1110
	public interface IComponentChangeService
	{
		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060023FC RID: 9212
		// (remove) Token: 0x060023FD RID: 9213
		event ComponentEventHandler ComponentAdded;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060023FE RID: 9214
		// (remove) Token: 0x060023FF RID: 9215
		event ComponentEventHandler ComponentAdding;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x06002400 RID: 9216
		// (remove) Token: 0x06002401 RID: 9217
		event ComponentChangedEventHandler ComponentChanged;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x06002402 RID: 9218
		// (remove) Token: 0x06002403 RID: 9219
		event ComponentChangingEventHandler ComponentChanging;

		// Token: 0x14000037 RID: 55
		// (add) Token: 0x06002404 RID: 9220
		// (remove) Token: 0x06002405 RID: 9221
		event ComponentEventHandler ComponentRemoved;

		// Token: 0x14000038 RID: 56
		// (add) Token: 0x06002406 RID: 9222
		// (remove) Token: 0x06002407 RID: 9223
		event ComponentEventHandler ComponentRemoving;

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002408 RID: 9224
		// (remove) Token: 0x06002409 RID: 9225
		event ComponentRenameEventHandler ComponentRename;

		// Token: 0x0600240A RID: 9226
		void OnComponentChanged(object component, MemberDescriptor member, object oldValue, object newValue);

		// Token: 0x0600240B RID: 9227
		void OnComponentChanging(object component, MemberDescriptor member);
	}
}
