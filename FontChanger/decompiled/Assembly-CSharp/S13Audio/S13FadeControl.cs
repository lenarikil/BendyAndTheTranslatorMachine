using System;
using System.Collections;
using UnityEngine;

namespace S13Audio
{
	// Token: 0x0200024B RID: 587
	public class S13FadeControl : MonoBehaviour
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06001864 RID: 6244 RVA: 0x0007F838 File Offset: 0x0007DA38
		public bool IsFadingIn
		{
			get
			{
				return this._isFadingIn;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06001865 RID: 6245 RVA: 0x0007F840 File Offset: 0x0007DA40
		public bool IsFadingOut
		{
			get
			{
				return this._isFadingOut;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06001866 RID: 6246 RVA: 0x0007F848 File Offset: 0x0007DA48
		public bool IsFading
		{
			get
			{
				return this._isFadingIn && this._isFadingOut;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (set) Token: 0x06001867 RID: 6247 RVA: 0x0007F85A File Offset: 0x0007DA5A
		public AnimationCurve Curve
		{
			set
			{
				this.curve = value;
			}
		}

		// Token: 0x06001868 RID: 6248 RVA: 0x0007F864 File Offset: 0x0007DA64
		public void FadeIn(AudioSource audioSource, float startVolume, float endVolume, float fadeTime = 1f, bool ignoreTimeScale = true, S13FadeControl.FadeDelegate completionHandler = null)
		{
			if (this._isFadingIn)
			{
				return;
			}
			if (this._isFadingOut)
			{
				if (this.fadeOutEnumerator == null)
				{
					Debug.LogWarning("Attempting to stop unassigned fade OUT coroutine, operation cancelled.", base.gameObject);
					return;
				}
				base.StopCoroutine(this.fadeOutEnumerator);
				this._isFadingOut = false;
			}
			this._isFadingIn = true;
			this.fadeInEnumerator = this.Fade(audioSource, startVolume, endVolume, fadeTime, ignoreTimeScale, completionHandler, false);
			base.StartCoroutine(this.fadeInEnumerator);
		}

		// Token: 0x06001869 RID: 6249 RVA: 0x0007F8D8 File Offset: 0x0007DAD8
		public void FadeOut(AudioSource audioSource, float startVolume, float fadeTime = 1f, bool ignoreTimeScale = true, S13FadeControl.FadeDelegate completionHandler = null)
		{
			if (this._isFadingOut)
			{
				return;
			}
			if (this._isFadingIn)
			{
				if (this.fadeInEnumerator == null)
				{
					Debug.LogWarning("Attempting to stop unassigned fade IN coroutine, operation cancelled.", base.gameObject);
					return;
				}
				base.StopCoroutine(this.fadeInEnumerator);
				this._isFadingIn = false;
			}
			this._isFadingOut = true;
			this.fadeOutEnumerator = this.Fade(audioSource, startVolume, 0f, fadeTime, ignoreTimeScale, completionHandler, true);
			base.StartCoroutine(this.fadeOutEnumerator);
		}

		// Token: 0x0600186A RID: 6250 RVA: 0x0007F950 File Offset: 0x0007DB50
		private IEnumerator Fade(AudioSource audioSource, float startVolume, float endVolume, float fadeTime, bool ignoreTimeScale, S13FadeControl.FadeDelegate completionHandler = null, bool fadeOut = true)
		{
			float timeElapsed = 0f;
			float lastTime = Time.realtimeSinceStartup;
			while (timeElapsed < fadeTime)
			{
				float num = timeElapsed / fadeTime;
				if (this.curve != null)
				{
					audioSource.volume = Mathf.Lerp(startVolume, endVolume, this.curve.Evaluate(num));
				}
				audioSource.volume = Mathf.Lerp(startVolume, endVolume, num);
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
			if (fadeOut)
			{
				audioSource.volume = 0f;
				this._isFadingOut = false;
			}
			else
			{
				audioSource.volume = endVolume;
				this._isFadingIn = false;
			}
			if (completionHandler != null)
			{
				completionHandler();
			}
			yield break;
		}

		// Token: 0x040015FB RID: 5627
		private AnimationCurve curve;

		// Token: 0x040015FC RID: 5628
		private bool _isFadingIn;

		// Token: 0x040015FD RID: 5629
		private bool _isFadingOut;

		// Token: 0x040015FE RID: 5630
		private IEnumerator fadeInEnumerator;

		// Token: 0x040015FF RID: 5631
		private IEnumerator fadeOutEnumerator;

		// Token: 0x020005C2 RID: 1474
		// (Invoke) Token: 0x06002BB4 RID: 11188
		public delegate void FadeDelegate();
	}
}
