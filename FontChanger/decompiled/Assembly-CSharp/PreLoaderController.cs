using System;
using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using TMG.AssetBundles;
using TMG.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020001E3 RID: 483
public class PreLoaderController : BaseUIController
{
	// Token: 0x06001474 RID: 5236 RVA: 0x0006F20C File Offset: 0x0006D40C
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_Visuals.localScale = AspectRatioUtil.GetFullScale();
		this.m_LoadingBar.fillAmount = 0f;
		GameManager.Instance.HideScreenBlocker(0.5f, 0f, null);
	}

	// Token: 0x06001475 RID: 5237 RVA: 0x0006F24A File Offset: 0x0006D44A
	public override void PlayInComplete()
	{
		GameManager.Instance.AssetBundleManager = new AssetBundleManager();
		base.StartCoroutine(this.RunPreLoader());
	}

	// Token: 0x06001476 RID: 5238 RVA: 0x0006F268 File Offset: 0x0006D468
	private void ProgressUpdate()
	{
		this.m_CurrentLoadingIndex++;
		this.m_Loader.sprite = this.m_LoaderSprites[this.m_CurrentLoadingIndex];
		this.m_LoadingBar.fillAmount = (float)this.m_CurrentLoadingIndex / (float)this.m_MaxLoadingIndex;
	}

	// Token: 0x06001477 RID: 5239 RVA: 0x0006F2B6 File Offset: 0x0006D4B6
	private IEnumerator RunPreLoader()
	{
		yield return this.CheckData(LocalizationManager.GetTranslation("LOADING/LOADING", true, 0, true, false, null, null), null);
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForEndOfFrame();
		yield return this.CheckData(LocalizationManager.GetTranslation("LOADING/SAVE_DATA", true, 0, true, false, null, null), this.LoadSaveData());
		yield return new WaitForSeconds(0.5f);
		yield return new WaitForEndOfFrame();
		yield return this.CheckData(LocalizationManager.GetTranslation("LOADING/INK_MACHINE", true, 0, true, false, null, null), null);
		this.m_Loader.sprite = this.m_LoaderSprites[this.m_LoaderSprites.Length - 1];
		yield return new WaitForSeconds(1f);
		yield return new WaitForEndOfFrame();
		this.PlayOut();
		yield break;
	}

	// Token: 0x06001478 RID: 5240 RVA: 0x0006F2C5 File Offset: 0x0006D4C5
	public override void PlayOut()
	{
		GameManager.Instance.ShowScreenBlocker(0.5f, 0f, new Action(this.PlayOutComplete));
	}

	// Token: 0x06001479 RID: 5241 RVA: 0x0006F2E8 File Offset: 0x0006D4E8
	private IEnumerator CheckData(string label, IEnumerator coroutine)
	{
		this.m_LoadingMessageLbl.text = label;
		yield return new WaitForEndOfFrame();
		if (coroutine != null)
		{
			yield return base.StartCoroutine(coroutine);
		}
		yield return new WaitForEndOfFrame();
		this.ProgressUpdate();
		yield break;
	}

	// Token: 0x0600147A RID: 5242 RVA: 0x0006F305 File Offset: 0x0006D505
	private IEnumerator LoadSaveData()
	{
		GameManager.Instance.GameDataManager = new GameDataManager();
		GameManager.Instance.GameDataManager.Load();
		yield return null;
		yield break;
	}

	// Token: 0x0600147B RID: 5243 RVA: 0x0006F30D File Offset: 0x0006D50D
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04001316 RID: 4886
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x04001317 RID: 4887
	[Header("Images")]
	[SerializeField]
	private List<Image> m_BackgroundImages;

	// Token: 0x04001318 RID: 4888
	[SerializeField]
	private Image m_Blocker;

	// Token: 0x04001319 RID: 4889
	[SerializeField]
	private Image m_Loader;

	// Token: 0x0400131A RID: 4890
	[SerializeField]
	private Image m_LoadingBar;

	// Token: 0x0400131B RID: 4891
	[SerializeField]
	private Sprite[] m_LoaderSprites;

	// Token: 0x0400131C RID: 4892
	[Header("Text")]
	[SerializeField]
	private TextMeshProUGUI m_LoadingMessageLbl;

	// Token: 0x0400131D RID: 4893
	private AsyncOperation m_Async;

	// Token: 0x0400131E RID: 4894
	private int m_CurrentLoadingIndex;

	// Token: 0x0400131F RID: 4895
	private int m_MaxLoadingIndex = 3;
}
