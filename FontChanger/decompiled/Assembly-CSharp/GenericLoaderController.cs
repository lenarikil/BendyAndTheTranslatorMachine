using System;
using System.Collections;
using DG.Tweening;
using TMG.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x020001E2 RID: 482
public class GenericLoaderController : BaseUIController
{
	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x06001469 RID: 5225 RVA: 0x0006EED8 File Offset: 0x0006D0D8
	// (remove) Token: 0x0600146A RID: 5226 RVA: 0x0006EF10 File Offset: 0x0006D110
	public event EventHandler OnLoaded;

	// Token: 0x0600146B RID: 5227 RVA: 0x0006EF48 File Offset: 0x0006D148
	public override void InitController(object _data)
	{
		base.InitController(_data);
		this.m_DataVO = (GenericLoaderDataVO)_data;
		this.m_Loader.DOFade(0.2f, 0f);
		this.m_Blocker.enabled = false;
		this.m_Loader.enabled = false;
		this.m_ChapterImage.enabled = false;
		this.m_Visuals.gameObject.SetActive(false);
	}

	// Token: 0x0600146C RID: 5228 RVA: 0x0006EFB4 File Offset: 0x0006D1B4
	public void LoadScene(GenericLoaderDataVO data)
	{
		this.m_DataVO = data;
		this.m_SceneName = this.m_DataVO.SceneName;
		if (this.m_DataVO.SceneName == "CH1")
		{
			this.m_ChapterImage.sprite = this.m_ChapterImages[0];
		}
		else if (this.m_DataVO.SceneName == "CH2")
		{
			this.m_ChapterImage.sprite = this.m_ChapterImages[1];
		}
		else if (this.m_DataVO.SceneName == "CH3")
		{
			this.m_ChapterImage.sprite = this.m_ChapterImages[2];
		}
		else if (this.m_DataVO.SceneName == "CH4")
		{
			this.m_ChapterImage.sprite = this.m_ChapterImages[3];
		}
		else if (this.m_DataVO.SceneName == "CH5")
		{
			this.m_ChapterImage.sprite = this.m_ChapterImages[4];
		}
		Color color = this.m_ChapterImage.color;
		color.a = 0f;
		this.m_ChapterImage.color = color;
		this.m_ChapterImage.enabled = true;
		this.m_ChapterImage.DOFade(1f, 0.5f).SetDelay(0.5f).OnComplete(delegate
		{
			base.StartCoroutine(this.LoadAsync());
		});
	}

	// Token: 0x0600146D RID: 5229 RVA: 0x0006F11A File Offset: 0x0006D31A
	private IEnumerator LoadAsync()
	{
		this.m_Async = SceneManager.LoadSceneAsync(this.m_SceneName);
		this.m_Async.allowSceneActivation = false;
		this.m_Blocker.enabled = true;
		this.m_Loader.enabled = true;
		this.m_Visuals.gameObject.SetActive(true);
		this.m_Loader.DOFade(0.4f, 1.5f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad)
			.SetUpdate(UpdateType.Normal);
		while (this.m_Async.progress < 0.9f)
		{
			yield return new WaitForSeconds(0.05f);
			yield return new WaitForEndOfFrame();
		}
		GameManager.Instance.ShowScreenBlocker(0.4f, 0f, null);
		this.m_Loader.DOKill(false);
		this.m_Loader.DOFade(0f, 0.5f).OnComplete(new TweenCallback(this.LaunchLoadedScene));
		yield break;
	}

	// Token: 0x0600146E RID: 5230 RVA: 0x0006F12C File Offset: 0x0006D32C
	public void HideLoader()
	{
		this.m_Async = null;
		this.m_Loader.DOKill(false);
		this.m_Loader.DOFade(0f, 0f);
		this.m_Blocker.enabled = false;
		this.m_Loader.enabled = false;
		this.m_Visuals.gameObject.SetActive(false);
		base.Kill();
	}

	// Token: 0x0600146F RID: 5231 RVA: 0x0006F192 File Offset: 0x0006D392
	private void LaunchLoadedScene()
	{
		this.m_ChapterImage.DOFade(0f, 1f).SetDelay(1f).OnComplete(new TweenCallback(this.ActualLaunchLoadedScene));
	}

	// Token: 0x06001470 RID: 5232 RVA: 0x0006F1C5 File Offset: 0x0006D3C5
	private void ActualLaunchLoadedScene()
	{
		this.m_Async.allowSceneActivation = true;
		this.OnLoaded.Send(this);
	}

	// Token: 0x06001471 RID: 5233 RVA: 0x0006F1DF File Offset: 0x0006D3DF
	protected override void OnDisposed()
	{
		this.m_Async = null;
		this.m_DataVO = null;
		base.OnDisposed();
	}

	// Token: 0x0400130E RID: 4878
	[Header("RectTransforms")]
	[SerializeField]
	private RectTransform m_Visuals;

	// Token: 0x0400130F RID: 4879
	[Header("Images")]
	[SerializeField]
	private Image m_Blocker;

	// Token: 0x04001310 RID: 4880
	[SerializeField]
	private Image m_Loader;

	// Token: 0x04001311 RID: 4881
	[SerializeField]
	private Image m_ChapterImage;

	// Token: 0x04001312 RID: 4882
	[SerializeField]
	private Sprite[] m_ChapterImages;

	// Token: 0x04001313 RID: 4883
	private GenericLoaderDataVO m_DataVO;

	// Token: 0x04001314 RID: 4884
	private AsyncOperation m_Async;

	// Token: 0x04001315 RID: 4885
	private string m_SceneName;
}
