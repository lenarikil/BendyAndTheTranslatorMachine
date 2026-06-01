using System;
using UnityEngine;

// Token: 0x02000209 RID: 521
public static class AnimationEventUtil
{
	// Token: 0x06001613 RID: 5651 RVA: 0x00077794 File Offset: 0x00075994
	public static void AddAnimationEvent(ref Animator animator, string clipName, string functionName, int frame)
	{
		AnimationClip animationClip = null;
		for (int i = 0; i < animator.runtimeAnimatorController.animationClips.Length; i++)
		{
			if (animator.runtimeAnimatorController.animationClips[i].name == clipName)
			{
				animationClip = animator.runtimeAnimatorController.animationClips[i];
				break;
			}
		}
		if (animationClip != null)
		{
			float num = (float)frame / 30f;
			AnimationEvent animationEvent = AnimationEventUtil.AddEvent(functionName, num);
			AnimationEvent[] events = animationClip.events;
			bool flag = true;
			foreach (AnimationEvent animationEvent2 in events)
			{
				if (animationEvent2.functionName == functionName && animationEvent2.time == num)
				{
					return;
				}
			}
			if (flag)
			{
				animationClip.AddEvent(animationEvent);
			}
		}
	}

	// Token: 0x06001614 RID: 5652 RVA: 0x0007784F File Offset: 0x00075A4F
	private static AnimationEvent AddEvent(string functionName, float time)
	{
		return new AnimationEvent
		{
			functionName = functionName,
			time = time
		};
	}

	// Token: 0x06001615 RID: 5653 RVA: 0x00077864 File Offset: 0x00075A64
	public static AnimationEventController AddEventController(ref Animator animator)
	{
		AnimationEventController animationEventController = animator.gameObject.GetComponent<AnimationEventController>();
		if (animationEventController == null)
		{
			animationEventController = animator.gameObject.AddComponent<AnimationEventController>();
		}
		return animationEventController;
	}
}
