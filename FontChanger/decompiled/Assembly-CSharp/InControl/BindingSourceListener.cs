using System;

namespace InControl
{
	// Token: 0x020002E7 RID: 743
	public interface BindingSourceListener
	{
		// Token: 0x06001FF6 RID: 8182
		void Reset();

		// Token: 0x06001FF7 RID: 8183
		BindingSource Listen(BindingListenOptions listenOptions, InputDevice device);
	}
}
