using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200025F RID: 607
	public class S13AudioManagerDebug : MonoBehaviour
	{
		// Token: 0x06001A75 RID: 6773 RVA: 0x00087D6A File Offset: 0x00085F6A
		private void Awake()
		{
			this.controlsArea = new Rect(20f, 20f, 400f, 280f);
		}

		// Token: 0x06001A76 RID: 6774 RVA: 0x00087D8B File Offset: 0x00085F8B
		private void Start()
		{
			this.audioManager = base.GetComponentInParent<S13AudioManager>();
			if (this.audioManager == null)
			{
				Debug.LogError(base.name + ": Could not find AudioManager component on parent game object.");
			}
		}

		// Token: 0x06001A77 RID: 6775 RVA: 0x00087DBC File Offset: 0x00085FBC
		private void OnGUI()
		{
			GUILayout.BeginArea(this.controlsArea, "Audio Manager Debug");
			GUILayout.Space(40f);
			GUILayout.Label("Sound ID or Event name:", Array.Empty<GUILayoutOption>());
			this.soundId = GUILayout.TextField(this.soundId, 128, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			if (GUILayout.Button("Play Audio", Array.Empty<GUILayoutOption>()))
			{
				this.audioManager.PlayAudio(this.soundId);
			}
			if (GUILayout.Button("Stop Audio", Array.Empty<GUILayoutOption>()))
			{
				this.audioManager.StopAudio(this.soundId, false);
			}
			GUILayout.EndHorizontal();
			if (GUILayout.Button("Invoke Event", Array.Empty<GUILayoutOption>()))
			{
				this.audioManager.InvokeEvent(this.soundId, 0f);
			}
			if (GUILayout.Button("Stop All Audio", Array.Empty<GUILayoutOption>()))
			{
				this.audioManager.StopAllAudio(false);
			}
			GUILayout.EndArea();
		}

		// Token: 0x04001690 RID: 5776
		private S13AudioManager audioManager;

		// Token: 0x04001691 RID: 5777
		private string soundId = "";

		// Token: 0x04001692 RID: 5778
		private Rect controlsArea;
	}
}
