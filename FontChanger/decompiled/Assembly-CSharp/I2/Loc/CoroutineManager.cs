using System;
using System.Collections;
using UnityEngine;

namespace I2.Loc
{
	// Token: 0x020004B9 RID: 1209
	public class CoroutineManager : MonoBehaviour
	{
		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060027D4 RID: 10196 RVA: 0x000FB118 File Offset: 0x000F9318
		private static CoroutineManager pInstance
		{
			get
			{
				if (CoroutineManager.mInstance == null)
				{
					GameObject gameObject = new GameObject("_Coroutiner");
					gameObject.hideFlags = HideFlags.HideAndDontSave;
					CoroutineManager.mInstance = gameObject.AddComponent<CoroutineManager>();
					if (Application.isPlaying)
					{
						Object.DontDestroyOnLoad(gameObject);
					}
				}
				return CoroutineManager.mInstance;
			}
		}

		// Token: 0x060027D5 RID: 10197 RVA: 0x000FB162 File Offset: 0x000F9362
		private void Awake()
		{
			if (Application.isPlaying)
			{
				Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		// Token: 0x060027D6 RID: 10198 RVA: 0x000FB176 File Offset: 0x000F9376
		public static Coroutine Start(IEnumerator coroutine)
		{
			return CoroutineManager.pInstance.StartCoroutine(coroutine);
		}

		// Token: 0x04001F86 RID: 8070
		private static CoroutineManager mInstance;
	}
}
