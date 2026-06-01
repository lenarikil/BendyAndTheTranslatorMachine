using System;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x0200048E RID: 1166
	[Serializable]
	public class EventCallback
	{
		// Token: 0x06002634 RID: 9780 RVA: 0x000EF45B File Offset: 0x000ED65B
		public void Execute(Object Sender = null)
		{
			if (this.HasCallback() && Application.isPlaying)
			{
				this.Target.gameObject.SendMessage(this.MethodName, Sender, SendMessageOptions.DontRequireReceiver);
			}
		}

		// Token: 0x06002635 RID: 9781 RVA: 0x000EF484 File Offset: 0x000ED684
		public bool HasCallback()
		{
			return this.Target != null && !string.IsNullOrEmpty(this.MethodName);
		}

		// Token: 0x04001ECB RID: 7883
		public MonoBehaviour Target;

		// Token: 0x04001ECC RID: 7884
		public string MethodName = string.Empty;
	}
}
