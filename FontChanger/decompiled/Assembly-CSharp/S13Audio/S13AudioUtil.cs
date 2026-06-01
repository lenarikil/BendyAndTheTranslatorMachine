using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024A RID: 586
	public static class S13AudioUtil
	{
		// Token: 0x0600185A RID: 6234 RVA: 0x0007F6FE File Offset: 0x0007D8FE
		public static IEnumerator FadeIn(AudioSource audioSource, float fadeInTime, float targetVolume, bool ignoreTimeScale, S13AudioUtil.FadeInOutDelegate completionHandler = null)
		{
			float timeElapsed = 0f;
			float lastTime = Time.realtimeSinceStartup;
			while (timeElapsed < fadeInTime)
			{
				float num = timeElapsed / fadeInTime;
				audioSource.volume = Mathf.Lerp(0f, targetVolume, num);
				if (ignoreTimeScale)
				{
					timeElapsed += Time.realtimeSinceStartup - lastTime;
					lastTime = Time.realtimeSinceStartup;
				}
				else
				{
					timeElapsed += Time.deltaTime;
				}
				yield return null;
			}
			audioSource.volume = targetVolume;
			if (completionHandler != null)
			{
				completionHandler();
			}
			yield break;
		}

		// Token: 0x0600185B RID: 6235 RVA: 0x0007F72A File Offset: 0x0007D92A
		public static IEnumerator FadeOut(AudioSource audioSource, float fadeOutTime, float currentVolume, bool ignoreTimeScale, S13AudioUtil.FadeInOutDelegate completionHandler = null)
		{
			float timeElapsed = 0f;
			float lastTime = Time.realtimeSinceStartup;
			while (timeElapsed < fadeOutTime)
			{
				float num = timeElapsed / fadeOutTime;
				audioSource.volume = Mathf.Lerp(currentVolume, 0f, num);
				if (ignoreTimeScale)
				{
					timeElapsed += Time.realtimeSinceStartup - lastTime;
					lastTime = Time.realtimeSinceStartup;
				}
				else
				{
					timeElapsed += Time.deltaTime;
				}
				yield return null;
			}
			audioSource.volume = 0f;
			if (completionHandler != null)
			{
				completionHandler();
			}
			yield break;
		}

		// Token: 0x0600185C RID: 6236 RVA: 0x0007F756 File Offset: 0x0007D956
		public static IEnumerator WaitForDuration(float timeDuration, bool ignoreTimeScale, S13AudioUtil.WaitForDurationDelegate completionHandler)
		{
			if (completionHandler != null)
			{
				if (ignoreTimeScale)
				{
					IEnumerator waitTime = S13AudioUtil.RealTimeWaitForSeconds(timeDuration);
					while (waitTime.MoveNext())
					{
						object obj = waitTime.Current;
						yield return obj;
					}
					waitTime = null;
				}
				else
				{
					yield return new WaitForSeconds(timeDuration);
				}
				completionHandler();
			}
			else
			{
				Debug.LogError("WaitForDuration: Delegate cannot be null.");
			}
			yield break;
		}

		// Token: 0x0600185D RID: 6237 RVA: 0x0007F773 File Offset: 0x0007D973
		public static IEnumerator RealTimeWaitForSeconds(float duration)
		{
			float finishTime = Time.realtimeSinceStartup + duration;
			while (Time.realtimeSinceStartup < finishTime)
			{
				yield return null;
			}
			yield break;
		}

		// Token: 0x0600185E RID: 6238 RVA: 0x0007F782 File Offset: 0x0007D982
		public static float SemitoneToPitch(float semitone)
		{
			return (float)Math.Pow(S13AudioUtil.PITCH_RATIO, (double)semitone);
		}

		// Token: 0x0600185F RID: 6239 RVA: 0x0007F791 File Offset: 0x0007D991
		public static float PitchToSemitone(float pitch)
		{
			return (float)(Math.Log10((double)pitch) / S13AudioUtil.PITCH_RATIO_LOG10);
		}

		// Token: 0x06001860 RID: 6240 RVA: 0x0007F7A1 File Offset: 0x0007D9A1
		public static float Lin2dB(float lin)
		{
			if (lin > 0f)
			{
				return 20f * Mathf.Log10(lin);
			}
			return -60f;
		}

		// Token: 0x06001861 RID: 6241 RVA: 0x0007F7BD File Offset: 0x0007D9BD
		public static float dB2Lin(float dB)
		{
			return Mathf.Pow(10f, dB / 20f);
		}

		// Token: 0x06001862 RID: 6242 RVA: 0x0007F7D0 File Offset: 0x0007D9D0
		public static void DeinterleaveBuffer(float[] source, out float[][] output, int sourceChannels)
		{
			int num = source.Length / sourceChannels;
			output = new float[sourceChannels][];
			for (int i = 0; i < sourceChannels; i++)
			{
				output[i] = new float[num];
				for (int j = 0; j < num; j++)
				{
					output[i][j] = source[j * sourceChannels + i];
				}
			}
		}

		// Token: 0x040015F9 RID: 5625
		private static double PITCH_RATIO = 1.0594630943592953;

		// Token: 0x040015FA RID: 5626
		private static double PITCH_RATIO_LOG10 = 0.025085832971998432;

		// Token: 0x020005BC RID: 1468
		// (Invoke) Token: 0x06002B94 RID: 11156
		public delegate void FadeInOutDelegate();

		// Token: 0x020005BD RID: 1469
		// (Invoke) Token: 0x06002B98 RID: 11160
		public delegate void WaitForDurationDelegate();
	}
}
