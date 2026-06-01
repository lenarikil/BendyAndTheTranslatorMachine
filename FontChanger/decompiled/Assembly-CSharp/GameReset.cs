using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening.Core;
using S13Audio;
using TMG.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200020F RID: 527
public class GameReset : TMGMonoBehaviour
{
	// Token: 0x0600162A RID: 5674 RVA: 0x00077E20 File Offset: 0x00076020
	public override void Init()
	{
		base.Init();
		this.m_GameObjects = Object.FindObjectsOfType<GameObject>().ToList<GameObject>();
		this.m_GameObjects.Remove(base.gameObject);
		foreach (GameObject gameObject in this.m_GameObjects)
		{
			if (!gameObject.GetComponent<DOTweenComponent>() && !gameObject.GetComponent<SteamManager>() && !gameObject.GetComponent<SeasonalController>())
			{
				Object.Destroy(gameObject);
			}
		}
		S13AudioManager.Instance.UnloadAllSoundBanks();
		GameManager.Instance.Dispose();
		GameManager.Instance.isGameLoaded = true;
	}

	// Token: 0x0600162B RID: 5675 RVA: 0x00077EE0 File Offset: 0x000760E0
	public override void InitOnComplete()
	{
		base.StartCoroutine(this.GoToMainMenu());
	}

	// Token: 0x0600162C RID: 5676 RVA: 0x00077EEF File Offset: 0x000760EF
	private IEnumerator GoToMainMenu()
	{
		AsyncOperation async = SceneManager.LoadSceneAsync("InitializeGame");
		async.allowSceneActivation = false;
		while (async.progress < 0.9f)
		{
			yield return new WaitForEndOfFrame();
		}
		async.allowSceneActivation = true;
		yield break;
	}

	// Token: 0x0600162D RID: 5677 RVA: 0x00077EF7 File Offset: 0x000760F7
	protected override void OnDisposed()
	{
		if (this.m_GameObjects != null)
		{
			this.m_GameObjects.Clear();
			this.m_GameObjects = null;
		}
		base.OnDisposed();
	}

	// Token: 0x04001485 RID: 5253
	private List<GameObject> m_GameObjects = new List<GameObject>();
}
