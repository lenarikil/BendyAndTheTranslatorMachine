using System;

namespace InControl
{
	// Token: 0x02000301 RID: 769
	public interface InputControlSource
	{
		// Token: 0x06002120 RID: 8480
		float GetValue(InputDevice inputDevice);

		// Token: 0x06002121 RID: 8481
		bool GetState(InputDevice inputDevice);
	}
}
