using System;
using System.Collections.Generic;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x02000265 RID: 613
	public class S13AnimationSwitch : MonoBehaviour
	{
		// Token: 0x06001A8D RID: 6797 RVA: 0x00088424 File Offset: 0x00086624
		private void Start()
		{
			this.animator = base.GetComponentInParent<Animator>();
			if (this.animator == null)
			{
				this.Log("parent object of S13AnimationSwitch does not contain an Animator", base.gameObject, true, false);
				base.gameObject.SetActive(false);
			}
			this.Refresh();
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x00088470 File Offset: 0x00086670
		private void AddAnimationEvent(ref Animator animator, string clipName, ContainerFunction functionType, int frame, string id)
		{
			if (animator == null)
			{
				this.Log("Animator not found, AddAnimationEvent Cancelled", base.gameObject, false, false);
			}
			if (clipName == "" || id == "")
			{
				this.Log("Clip name and id cannot be blank, AddAnimationEvent Cancelled", base.gameObject, false, false);
			}
			AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
			for (int i = 0; i < animationClips.Length; i++)
			{
				if (animationClips[i] != null && animationClips[i].name == clipName)
				{
					AnimationEvent animationEvent = new AnimationEvent();
					AnimationEvent[] events = animationClips[i].events;
					animationEvent.time = (float)frame / 30f;
					animationEvent.stringParameter = id;
					animationEvent.functionName = functionType.ToString();
					for (int j = 0; j < animationClips[i].events.Length; j++)
					{
						if (events[j].functionName.ToUpper() == functionType.ToString() && events[j].time == animationEvent.time)
						{
							this.Log("This event already exists on the clip.", base.gameObject, false, false);
							return;
						}
					}
					animationClips[i].AddEvent(animationEvent);
					return;
				}
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000885B0 File Offset: 0x000867B0
		private void ClearAnimationEvents(string clipName)
		{
			AnimationClip[] animationClips = this.animator.runtimeAnimatorController.animationClips;
			for (int i = 0; i < animationClips.Length; i++)
			{
				if (animationClips[i] != null && animationClips[i].name == clipName)
				{
					this.Log("Clearing events from " + clipName, base.gameObject, false, false);
					animationClips[i].events = new AnimationEvent[0];
					return;
				}
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0008861F File Offset: 0x0008681F
		private void Log(string message, GameObject gameObject, bool raiseWarning = false, bool raiseError = false)
		{
			if (this.debug)
			{
				if (raiseWarning)
				{
					Debug.LogWarning(message, gameObject);
					return;
				}
				if (raiseError)
				{
					Debug.LogError(message, gameObject);
					return;
				}
				Debug.Log(message, gameObject);
			}
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00088647 File Offset: 0x00086847
		public bool Contains(string id)
		{
			return this.sources != null && this.sources.ContainsKey(id);
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00088660 File Offset: 0x00086860
		public void Clear()
		{
			for (int i = 0; i < this.audioContainers.Length; i++)
			{
				this.ClearAnimationEvents(this.audioContainers[i].animationClipName);
			}
			this.sources.Clear();
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000886A4 File Offset: 0x000868A4
		public void Refresh()
		{
			S13AnimationAudioContainer[] array = this.audioContainers;
			int i = 0;
			while (i < array.Length)
			{
				S13AnimationAudioContainer s13AnimationAudioContainer = array[i];
				if (s13AnimationAudioContainer.functionType != ContainerFunction.PlaySwitch && s13AnimationAudioContainer.functionType != ContainerFunction.StopSwitch)
				{
					goto IL_00BA;
				}
				if (s13AnimationAudioContainer.audioSourceObject == null)
				{
					this.Log("Audio Container " + s13AnimationAudioContainer.id + " is missing an audioObject reference.", base.gameObject, true, false);
				}
				else
				{
					S13AudioSource component = s13AnimationAudioContainer.audioSourceObject.GetComponent<S13AudioSource>();
					if (!(component == null))
					{
						this.sources.Add(s13AnimationAudioContainer.id, component);
						this.Log("Adding " + s13AnimationAudioContainer.id, component.gameObject, false, false);
						goto IL_00BA;
					}
					this.Log("object assigned to S13Switch does not contain a S13AudioSource", s13AnimationAudioContainer.audioSourceObject, true, false);
				}
				IL_00F8:
				i++;
				continue;
				IL_00BA:
				for (int j = 0; j < s13AnimationAudioContainer.frame.Length; j++)
				{
					this.AddAnimationEvent(ref this.animator, s13AnimationAudioContainer.animationClipName, s13AnimationAudioContainer.functionType, s13AnimationAudioContainer.frame[j], s13AnimationAudioContainer.id);
				}
				goto IL_00F8;
			}
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x000887B8 File Offset: 0x000869B8
		public void PlaySwitch(string id)
		{
			if (this.sources == null)
			{
				return;
			}
			if (this.sources.ContainsKey(id))
			{
				this.Log("ID FOUND, " + base.gameObject.name + " is playing " + id, base.gameObject, false, false);
				this.sources[id].Play();
				return;
			}
			this.Log("Audio Source with ID: " + id + ", not Found on " + base.gameObject.name, base.gameObject, false, false);
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x00088840 File Offset: 0x00086A40
		public void StopSwitch(string id)
		{
			if (this.sources == null)
			{
				return;
			}
			if (this.sources.ContainsKey(id))
			{
				this.sources[id].Stop(false);
			}
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0008886B File Offset: 0x00086A6B
		public void PlayLoadedSound(string id)
		{
			S13AudioManager.Instance.PlayAudio(id);
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x00088878 File Offset: 0x00086A78
		public void StopLoadedSound(string id)
		{
			S13AudioManager.Instance.StopAudio(id, false);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00088886 File Offset: 0x00086A86
		public void TriggerAudioEvent(string id)
		{
			S13AudioManager.Instance.InvokeEvent(id, 0f);
		}

		// Token: 0x040016AA RID: 5802
		public S13AnimationAudioContainer[] audioContainers;

		// Token: 0x040016AB RID: 5803
		private Animator animator;

		// Token: 0x040016AC RID: 5804
		private Dictionary<string, S13AudioSource> sources = new Dictionary<string, S13AudioSource>();

		// Token: 0x040016AD RID: 5805
		[SerializeField]
		private bool debug;
	}
}
