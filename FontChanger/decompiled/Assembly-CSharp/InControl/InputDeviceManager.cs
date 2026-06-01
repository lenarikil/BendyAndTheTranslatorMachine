using System;
using System.Collections.Generic;

namespace InControl
{
	// Token: 0x0200030E RID: 782
	public abstract class InputDeviceManager
	{
		// Token: 0x06002202 RID: 8706
		public abstract void Update(ulong updateTick, float deltaTime);

		// Token: 0x06002203 RID: 8707 RVA: 0x000BA037 File Offset: 0x000B8237
		public virtual void Destroy()
		{
		}

		// Token: 0x04001CFB RID: 7419
		protected List<InputDevice> devices = new List<InputDevice>();
	}
}
