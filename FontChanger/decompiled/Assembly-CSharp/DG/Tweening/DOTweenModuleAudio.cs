using System;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Audio;

namespace DG.Tweening
{
	// Token: 0x020004D6 RID: 1238
	public static class DOTweenModuleAudio
	{
		// Token: 0x06002897 RID: 10391 RVA: 0x000FE8CC File Offset: 0x000FCACC
		public static Tweener DOFade(this AudioSource target, float endValue, float duration)
		{
			if (endValue < 0f)
			{
				endValue = 0f;
			}
			else if (endValue > 1f)
			{
				endValue = 1f;
			}
			return DOTween.To(() => target.volume, delegate(float x)
			{
				target.volume = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000FE930 File Offset: 0x000FCB30
		public static Tweener DOPitch(this AudioSource target, float endValue, float duration)
		{
			return DOTween.To(() => target.pitch, delegate(float x)
			{
				target.pitch = x;
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x06002899 RID: 10393 RVA: 0x000FE974 File Offset: 0x000FCB74
		public static Tweener DOSetFloat(this AudioMixer target, string floatName, float endValue, float duration)
		{
			return DOTween.To(delegate
			{
				float num;
				target.GetFloat(floatName, out num);
				return num;
			}, delegate(float x)
			{
				target.SetFloat(floatName, x);
			}, endValue, duration).SetTarget(target);
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000FE9BF File Offset: 0x000FCBBF
		public static int DOComplete(this AudioMixer target, bool withCallbacks = false)
		{
			return DOTween.Complete(target, withCallbacks);
		}

		// Token: 0x0600289B RID: 10395 RVA: 0x000FE9C8 File Offset: 0x000FCBC8
		public static int DOKill(this AudioMixer target, bool complete = false)
		{
			return DOTween.Kill(target, complete);
		}

		// Token: 0x0600289C RID: 10396 RVA: 0x000FE9D1 File Offset: 0x000FCBD1
		public static int DOFlip(this AudioMixer target)
		{
			return DOTween.Flip(target);
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x000FE9D9 File Offset: 0x000FCBD9
		public static int DOGoto(this AudioMixer target, float to, bool andPlay = false)
		{
			return DOTween.Goto(target, to, andPlay);
		}

		// Token: 0x0600289E RID: 10398 RVA: 0x000FE9E3 File Offset: 0x000FCBE3
		public static int DOPause(this AudioMixer target)
		{
			return DOTween.Pause(target);
		}

		// Token: 0x0600289F RID: 10399 RVA: 0x000FE9EB File Offset: 0x000FCBEB
		public static int DOPlay(this AudioMixer target)
		{
			return DOTween.Play(target);
		}

		// Token: 0x060028A0 RID: 10400 RVA: 0x000FE9F3 File Offset: 0x000FCBF3
		public static int DOPlayBackwards(this AudioMixer target)
		{
			return DOTween.PlayBackwards(target);
		}

		// Token: 0x060028A1 RID: 10401 RVA: 0x000FE9FB File Offset: 0x000FCBFB
		public static int DOPlayForward(this AudioMixer target)
		{
			return DOTween.PlayForward(target);
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000FEA03 File Offset: 0x000FCC03
		public static int DORestart(this AudioMixer target)
		{
			return DOTween.Restart(target, true, -1f);
		}

		// Token: 0x060028A3 RID: 10403 RVA: 0x000FEA11 File Offset: 0x000FCC11
		public static int DORewind(this AudioMixer target)
		{
			return DOTween.Rewind(target, true);
		}

		// Token: 0x060028A4 RID: 10404 RVA: 0x000FEA1A File Offset: 0x000FCC1A
		public static int DOSmoothRewind(this AudioMixer target)
		{
			return DOTween.SmoothRewind(target);
		}

		// Token: 0x060028A5 RID: 10405 RVA: 0x000FEA22 File Offset: 0x000FCC22
		public static int DOTogglePause(this AudioMixer target)
		{
			return DOTween.TogglePause(target);
		}
	}
}
