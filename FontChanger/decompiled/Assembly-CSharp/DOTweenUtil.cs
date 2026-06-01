using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

// Token: 0x0200020C RID: 524
public static class DOTweenUtil
{
	// Token: 0x0600161F RID: 5663 RVA: 0x00077A40 File Offset: 0x00075C40
	public static Tweener DOAudioListenerVolume(float endValue, float duration, Action onComplete = null)
	{
		float volume = AudioListener.volume;
		return DOTween.To(() => volume, delegate(float value)
		{
			volume = value;
		}, endValue, duration).OnUpdate(delegate
		{
			AudioListener.volume = volume;
		}).OnComplete(delegate
		{
			if (onComplete != null)
			{
				onComplete();
			}
		});
	}

	// Token: 0x06001620 RID: 5664 RVA: 0x00077AA8 File Offset: 0x00075CA8
	public static Tweener DOAmbientLightColor(float endValue, float duration, Action onComplete = null)
	{
		float newColor = RenderSettings.ambientIntensity;
		return DOTween.To(() => newColor, delegate(float value)
		{
			newColor = value;
		}, endValue, duration).SetUpdate(UpdateType.Normal).OnUpdate(delegate
		{
			RenderSettings.ambientIntensity = newColor;
		})
			.OnComplete(delegate
			{
				if (onComplete != null)
				{
					onComplete();
				}
			});
	}

	// Token: 0x06001621 RID: 5665 RVA: 0x00077B14 File Offset: 0x00075D14
	public static void KillAll()
	{
		DOTween.KillAll(false);
		DOTween.Clear(false);
	}
}
