using System;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200023A RID: 570
	[RequireComponent(typeof(Collider))]
	public class S13BehaviorTriggerStrings : MonoBehaviour
	{
		// Token: 0x06001805 RID: 6149 RVA: 0x0007E88D File Offset: 0x0007CA8D
		private void Awake()
		{
			this._audioManager = Object.FindObjectOfType<S13AudioManager>();
			if (this._audioManager == null)
			{
				Debug.LogError(base.name + ": No instance of AudioManager found in scene.", base.gameObject);
			}
		}

		// Token: 0x06001806 RID: 6150 RVA: 0x0007E8C3 File Offset: 0x0007CAC3
		private void OnTriggerEnter(Collider other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.EnterHandler();
		}

		// Token: 0x06001807 RID: 6151 RVA: 0x0007E8DA File Offset: 0x0007CADA
		private void OnTriggerEnter2D(Collider2D other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.EnterHandler();
		}

		// Token: 0x06001808 RID: 6152 RVA: 0x0007E8F1 File Offset: 0x0007CAF1
		private void OnTriggerExit(Collider other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.ExitHandler();
		}

		// Token: 0x06001809 RID: 6153 RVA: 0x0007E908 File Offset: 0x0007CB08
		private void OnTriggerExit2D(Collider2D other)
		{
			if (!this.MatchConditions(other.gameObject))
			{
				return;
			}
			this.ExitHandler();
		}

		// Token: 0x0600180A RID: 6154 RVA: 0x0007E920 File Offset: 0x0007CB20
		private bool MatchConditions(GameObject obj)
		{
			return (this.triggerObjectTag != "" && obj.CompareTag(this.triggerObjectTag)) || (this.triggerObjectName != "" && this.triggerObjectName == obj.name) || obj.layer == LayerMask.NameToLayer(this.triggerObjectLayerName);
		}

		// Token: 0x0600180B RID: 6155 RVA: 0x0007E98C File Offset: 0x0007CB8C
		private void EnterHandler()
		{
			if (!this._audioManager || this.stringIDEnter == "")
			{
				return;
			}
			switch (this.eventType)
			{
			case S13BehaviorTriggerStrings.EventType.InvokeEvent:
				this._audioManager.InvokeEvent(this.stringIDEnter, this.enterTiming);
				return;
			case S13BehaviorTriggerStrings.EventType.MixerSnapshot:
				if (this.mixerName == "")
				{
					Debug.LogWarning("Must enter a mixer name to change a snapshot", base.gameObject);
					return;
				}
				this._audioManager.ToSnapshot(this.mixerName, this.stringIDEnter, this.enterTiming);
				return;
			case S13BehaviorTriggerStrings.EventType.PlayAndStop:
				if (this.enterTiming > 0f)
				{
					this._audioManager.PlayAudioDelayed(this.stringIDEnter, this.enterTiming);
					return;
				}
				this._audioManager.PlayAudio(this.stringIDEnter);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600180C RID: 6156 RVA: 0x0007EA64 File Offset: 0x0007CC64
		private void ExitHandler()
		{
			if (!this._audioManager || this.stringIDExit == "")
			{
				return;
			}
			switch (this.eventType)
			{
			case S13BehaviorTriggerStrings.EventType.InvokeEvent:
				this._audioManager.InvokeEvent(this.stringIDExit, this.exitTiming);
				return;
			case S13BehaviorTriggerStrings.EventType.MixerSnapshot:
				if (this.mixerName == "")
				{
					Debug.LogWarning("Must enter a mixer name to change a snapshot", base.gameObject);
					return;
				}
				this._audioManager.ToSnapshot(this.mixerName, this.stringIDExit, this.exitTiming);
				return;
			case S13BehaviorTriggerStrings.EventType.PlayAndStop:
				if (this.exitTiming > 0f)
				{
					this._audioManager.StopAudioDelayed(this.stringIDExit, this.exitTiming, false);
					return;
				}
				this._audioManager.StopAudio(this.stringIDExit, false);
				return;
			default:
				return;
			}
		}

		// Token: 0x040015B9 RID: 5561
		[SerializeField]
		private S13BehaviorTriggerStrings.EventType eventType;

		// Token: 0x040015BA RID: 5562
		[SerializeField]
		private string stringIDEnter;

		// Token: 0x040015BB RID: 5563
		[AudioSlider("Delay/Transition Time", 0f, 1000f)]
		[SerializeField]
		private float enterTiming;

		// Token: 0x040015BC RID: 5564
		[SerializeField]
		private string stringIDExit;

		// Token: 0x040015BD RID: 5565
		[AudioSlider("Delay/Transition Time", 0f, 1000f)]
		[SerializeField]
		private float exitTiming;

		// Token: 0x040015BE RID: 5566
		[Space]
		[SerializeField]
		private string mixerName;

		// Token: 0x040015BF RID: 5567
		[Header("Trigger Conditions")]
		[SerializeField]
		private string triggerObjectTag;

		// Token: 0x040015C0 RID: 5568
		[SerializeField]
		private string triggerObjectName;

		// Token: 0x040015C1 RID: 5569
		[SerializeField]
		private string triggerObjectLayerName = "Audio";

		// Token: 0x040015C2 RID: 5570
		private S13AudioManager _audioManager;

		// Token: 0x020005BA RID: 1466
		private enum EventType
		{
			// Token: 0x040022CD RID: 8909
			InvokeEvent,
			// Token: 0x040022CE RID: 8910
			MixerSnapshot,
			// Token: 0x040022CF RID: 8911
			PlayAndStop
		}
	}
}
