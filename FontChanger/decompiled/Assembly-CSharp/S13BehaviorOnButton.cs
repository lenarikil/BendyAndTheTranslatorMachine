using System;
using S13Audio;
using UnityEngine;

// Token: 0x02000043 RID: 67
public class S13BehaviorOnButton : MonoBehaviour
{
	// Token: 0x06000295 RID: 661 RVA: 0x0000EE26 File Offset: 0x0000D026
	public void InvokeEvent(string eventName)
	{
		if (this.am == null)
		{
			this.am = Object.FindObjectOfType<S13AudioManager>();
		}
		this.am.InvokeEvent(eventName, 0f);
	}

	// Token: 0x06000296 RID: 662 RVA: 0x0000EE52 File Offset: 0x0000D052
	public void PlayAudio(string objectName)
	{
		if (this.am == null)
		{
			this.am = Object.FindObjectOfType<S13AudioManager>();
		}
		this.am.PlayAudio(objectName);
	}

	// Token: 0x040001E1 RID: 481
	private S13AudioManager am;
}
