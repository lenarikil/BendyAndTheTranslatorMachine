using System;
using System.Collections;
using I2.Loc;
using TMG.Core;
using UnityEngine;

// Token: 0x0200010F RID: 271
public abstract class AbstractChapterController : TMGMonoBehaviour
{
	// Token: 0x06000D08 RID: 3336 RVA: 0x00050C74 File Offset: 0x0004EE74
	protected void StartChapter()
	{
		base.StartCoroutine(this.LoadChapter());
	}

	// Token: 0x06000D09 RID: 3337 RVA: 0x00050C83 File Offset: 0x0004EE83
	private IEnumerator LoadChapter()
	{
		yield return new WaitForSeconds(1f);
		yield return new WaitForEndOfFrame();
		this.SetupSimpleCulling();
		this.InitializeChapter();
		yield break;
	}

	// Token: 0x06000D0A RID: 3338
	public abstract void InitializeChapter();

	// Token: 0x06000D0B RID: 3339 RVA: 0x00050C92 File Offset: 0x0004EE92
	private void SetupSimpleCulling()
	{
		if (this.m_overrideCullingDistance)
		{
			this.SetupCullingOverrideDistance(this.m_cullingDistance);
		}
		if (this.simpleCullSupportPrefab)
		{
			Object.Instantiate<GameObject>(this.simpleCullSupportPrefab);
		}
	}

	// Token: 0x06000D0C RID: 3340 RVA: 0x00050CC4 File Offset: 0x0004EEC4
	public void SetupCullingOverrideDistance(float newDistance)
	{
		SimpleCull simpleCull = Object.FindObjectOfType<SimpleCull>();
		if (simpleCull)
		{
			simpleCull.overrideCullingDistance = true;
			simpleCull.cullingDistance = newDistance;
			return;
		}
		Debug.LogError("[" + base.GetType().ToString() + "] Unable to find SimpleCull instance...", this);
	}

	// Token: 0x06000D0D RID: 3341 RVA: 0x00050D10 File Offset: 0x0004EF10
	public override void Init()
	{
		base.Init();
		if (AbstractChapterController.localizationParamsManager == null)
		{
			AbstractChapterController.localizationParamsManager = new AbstractChapterController.LocalizationSupport();
			if (!LocalizationManager.ParamManagers.Contains(AbstractChapterController.localizationParamsManager))
			{
				Debug.Log("<color=green>-- Adding Localization Support object for Globals replacement --</color>", this);
				LocalizationManager.ParamManagers.Add(AbstractChapterController.localizationParamsManager);
				LocalizationManager.LocalizeAll(true);
			}
		}
	}

	// Token: 0x06000D0E RID: 3342 RVA: 0x00050D65 File Offset: 0x0004EF65
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000B6A RID: 2922
	[Header("< Culling Settings >")]
	[SerializeField]
	private bool m_overrideCullingDistance;

	// Token: 0x04000B6B RID: 2923
	[SerializeField]
	private float m_cullingDistance;

	// Token: 0x04000B6C RID: 2924
	[SerializeField]
	private GameObject simpleCullSupportPrefab;

	// Token: 0x04000B6D RID: 2925
	protected static ILocalizationParamsManager localizationParamsManager;

	// Token: 0x02000563 RID: 1379
	protected class LocalizationSupport : ILocalizationParamsManager
	{
		// Token: 0x06002A9B RID: 10907 RVA: 0x00104995 File Offset: 0x00102B95
		public string GetParameterValue(string Param)
		{
			if (Param == "N")
			{
				return "\n";
			}
			return null;
		}
	}
}
