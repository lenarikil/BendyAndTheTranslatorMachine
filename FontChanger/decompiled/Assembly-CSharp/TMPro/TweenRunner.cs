using System;
using System.Collections;
using UnityEngine;

namespace TMPro
{
	// Token: 0x0200029B RID: 667
	internal class TweenRunner<T> where T : struct, ITweenValue
	{
		// Token: 0x06001C1E RID: 7198 RVA: 0x0009D4D9 File Offset: 0x0009B6D9
		private static IEnumerator Start(T tweenInfo)
		{
			if (!tweenInfo.ValidTarget())
			{
				yield break;
			}
			float elapsedTime = 0f;
			while (elapsedTime < tweenInfo.duration)
			{
				elapsedTime += (tweenInfo.ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime);
				float num = Mathf.Clamp01(elapsedTime / tweenInfo.duration);
				tweenInfo.TweenValue(num);
				yield return null;
			}
			tweenInfo.TweenValue(1f);
			yield break;
		}

		// Token: 0x06001C1F RID: 7199 RVA: 0x0009D4E8 File Offset: 0x0009B6E8
		public void Init(MonoBehaviour coroutineContainer)
		{
			this.m_CoroutineContainer = coroutineContainer;
		}

		// Token: 0x06001C20 RID: 7200 RVA: 0x0009D4F4 File Offset: 0x0009B6F4
		public void StartTween(T info)
		{
			if (this.m_CoroutineContainer == null)
			{
				Debug.LogWarning("Coroutine container not configured... did you forget to call Init?");
				return;
			}
			this.StopTween();
			if (!this.m_CoroutineContainer.gameObject.activeInHierarchy)
			{
				info.TweenValue(1f);
				return;
			}
			this.m_Tween = TweenRunner<T>.Start(info);
			this.m_CoroutineContainer.StartCoroutine(this.m_Tween);
		}

		// Token: 0x06001C21 RID: 7201 RVA: 0x0009D563 File Offset: 0x0009B763
		public void StopTween()
		{
			if (this.m_Tween != null)
			{
				this.m_CoroutineContainer.StopCoroutine(this.m_Tween);
				this.m_Tween = null;
			}
		}

		// Token: 0x0400184D RID: 6221
		protected MonoBehaviour m_CoroutineContainer;

		// Token: 0x0400184E RID: 6222
		protected IEnumerator m_Tween;
	}
}
