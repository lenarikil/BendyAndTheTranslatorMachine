using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace S13Audio
{
	// Token: 0x02000263 RID: 611
	public class SoundTest : MonoBehaviour
	{
		// Token: 0x06001A83 RID: 6787 RVA: 0x00088214 File Offset: 0x00086414
		private void Awake()
		{
			try
			{
				this.audioManager = S13AudioManager.Instance;
			}
			catch (Exception ex)
			{
				string text = "No instance of S13AudioManager found in scene: ";
				Exception ex2 = ex;
				Debug.LogError(text + ((ex2 != null) ? ex2.ToString() : null), base.gameObject);
				throw;
			}
			if (this.audioManager == null)
			{
				Debug.LogError(base.name + ": Could not find S13AudioManager component attached to Sound Test.", base.gameObject);
			}
			this.eventDropDown.ClearOptions();
			this.soundDropDown.ClearOptions();
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x000882A4 File Offset: 0x000864A4
		private void Start()
		{
			this.eventDropDown.AddOptions(S13EventList.GetList());
			S13AudioSource[] componentsInChildren = this.audioManager.GetComponentsInChildren<S13AudioSource>();
			List<string> list = new List<string>(componentsInChildren.Length);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				list.Add(componentsInChildren[i].gameObject.name);
			}
			this.soundDropDown.AddOptions(list);
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x00088304 File Offset: 0x00086504
		public void InvokeEvent()
		{
			if (this.eventIDInputField.text != "")
			{
				this.audioManager.InvokeEvent(this.eventIDInputField.text, 0f);
				return;
			}
			this.audioManager.InvokeEvent(this.eventDropDown.captionText.text, 0f);
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x00088364 File Offset: 0x00086564
		public void PlayAudio()
		{
			this.audioManager.PlayAudio(this.soundDropDown.captionText.text);
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x00088381 File Offset: 0x00086581
		public void StopAudio()
		{
			this.audioManager.StopAudio(this.soundDropDown.captionText.text, this.ignoreFadeToggle);
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000883A9 File Offset: 0x000865A9
		public void StopAllAudio()
		{
			Debug.Log("Stopping all audio playback");
			this.audioManager.StopAllAudio(this.ignoreFadeToggle);
		}

		// Token: 0x040016A1 RID: 5793
		public Dropdown eventDropDown;

		// Token: 0x040016A2 RID: 5794
		public Dropdown soundDropDown;

		// Token: 0x040016A3 RID: 5795
		public InputField eventIDInputField;

		// Token: 0x040016A4 RID: 5796
		public Button startEventButton;

		// Token: 0x040016A5 RID: 5797
		public Button stopEventButton;

		// Token: 0x040016A6 RID: 5798
		public Button stopAllAudioButton;

		// Token: 0x040016A7 RID: 5799
		public Toggle ignoreFadeToggle;

		// Token: 0x040016A8 RID: 5800
		[Space]
		[Header("Make sure to drag in the S13AudioManager before use.")]
		public S13AudioManager audioManager;
	}
}
