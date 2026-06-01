using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000261 RID: 609
	public class GUISwitchLoopControl : MonoBehaviour
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x00087F64 File Offset: 0x00086164
		private void Start()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": AudioManager not found.");
			}
			this._loopSwitch = this.loopSwitchSetting.GetComponent<S13ObjectLoopSwitch>();
			this._currentSegment = 0;
			this._numSegments = this._loopSwitch.audioSegments.Length;
			this._isPlaying = this._loopSwitch.playOnAwake;
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x00087FDC File Offset: 0x000861DC
		private void OnGUI()
		{
			GUI.BeginGroup(this.controlRect);
			GUI.Box(new Rect(0f, 0f, this.controlRect.width, this.controlRect.height), "");
			GUI.enabled = !this._isPlaying;
			if (GUI.Button(new Rect(10f, 5f, 160f, 30f), "Play Music"))
			{
				this._loopSwitch.Play();
				this._isPlaying = true;
			}
			GUI.enabled = this._isPlaying;
			if (GUI.Button(new Rect(220f, 5f, 160f, 30f), "Switch to next Track"))
			{
				int num = this._currentSegment + 1;
				this._currentSegment = num;
				this._currentSegment = ((num >= this._numSegments) ? 0 : this._currentSegment);
				this._loopSwitch.TransitionToSegment(this._currentSegment);
			}
			if (GUI.Button(new Rect(430f, 5f, 160f, 30f), "Stop Music"))
			{
				this._loopSwitch.Stop(false);
				this._isPlaying = false;
			}
			GUI.EndGroup();
		}

		// Token: 0x04001696 RID: 5782
		public GameObject loopSwitchSetting;

		// Token: 0x04001697 RID: 5783
		public Rect controlRect = new Rect(300f, 40f, 600f, 40f);

		// Token: 0x04001698 RID: 5784
		private S13AudioManager _audioManager;

		// Token: 0x04001699 RID: 5785
		private S13ObjectLoopSwitch _loopSwitch;

		// Token: 0x0400169A RID: 5786
		private int _currentSegment;

		// Token: 0x0400169B RID: 5787
		private int _numSegments;

		// Token: 0x0400169C RID: 5788
		private bool _isPlaying;
	}
}
