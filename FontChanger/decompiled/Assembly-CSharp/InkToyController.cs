using System;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x02000092 RID: 146
public class InkToyController : TMGMonoBehaviour
{
	// Token: 0x170000BE RID: 190
	// (get) Token: 0x0600068A RID: 1674 RVA: 0x0002A465 File Offset: 0x00028665
	public int ToyIndex
	{
		get
		{
			return this.m_CurrentToyIndex;
		}
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0002A46D File Offset: 0x0002866D
	public override void Init()
	{
		base.Init();
		this.m_ToyInteractable.OnInteracted += this.HandleToyOnInteracted;
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x0002A48C File Offset: 0x0002868C
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		for (int i = 0; i < this.m_ToyMeshes.Length; i++)
		{
			this.m_ToyMeshes[i].SetActive(i == GameManager.Instance.GameData.CurrentSaveFile.CH3Data.Toy);
		}
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x0002A4DB File Offset: 0x000286DB
	private void HandleToyOnInteracted(object sender, EventArgs e)
	{
		this.m_ToyInteractable.OnInteracted -= this.HandleToyOnInteracted;
		this.DOAnimation().OnComplete(new TweenCallback(this.OnAnimationComplete));
	}

	// Token: 0x0600068E RID: 1678 RVA: 0x0002A50C File Offset: 0x0002870C
	private Sequence DOAnimation()
	{
		Sequence sequence = DOTween.Sequence();
		float num = 0f;
		float num2 = 0.15f;
		float num3 = num2 * 2f;
		sequence.Insert(num, this.m_Content.DOScale(new Vector3(2.15f, 0.7f, 2.15f), num2).SetEase(Ease.Linear));
		num += num2;
		sequence.InsertCallback(num, new TweenCallback(this.ChangeToBlob));
		sequence.Insert(num, this.m_Content.DOScale(new Vector3(0.45f, 1.65f, 0.45f), num2).SetEase(Ease.Linear));
		sequence.Insert(num, this.m_Content.DOLocalMoveY(1f, num3, false).SetEase(Ease.OutQuad));
		sequence.Insert(num + num3, this.m_Content.DOLocalMoveY(0f, num3, false).SetEase(Ease.InQuad));
		num += num2;
		sequence.Insert(num, this.m_Content.DOScale(Vector3.one, num2).SetEase(Ease.Linear));
		num += num2;
		sequence.Insert(num, this.m_Content.DOScale(new Vector3(0.7f, 1.2f, 0.7f), num2).SetEase(Ease.Linear));
		num += num2;
		sequence.Insert(num, this.m_Content.DOScale(Vector3.one, num2 / 2f).SetEase(Ease.Linear));
		num += num2 / 2f;
		sequence.Insert(num, this.m_Content.DOScale(new Vector3(1.5f, 0.35f, 1.5f), num2 / 2f).SetEase(Ease.Linear));
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play("Audio/SFX/CH3/SFX_CH3_inktoy", AudioObjectType.SOUND_EFFECT, 0, false);
		});
		num += num2;
		sequence.InsertCallback(num - 0.05f, new TweenCallback(this.ChangeToObject));
		sequence.Insert(num, this.m_Content.DOScale(Vector3.one, 0.25f).SetEase(Ease.Linear));
		return sequence;
	}

	// Token: 0x0600068F RID: 1679 RVA: 0x0002A70C File Offset: 0x0002890C
	private void OnAnimationComplete()
	{
		this.m_ToyInteractable.OnInteracted += this.HandleToyOnInteracted;
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x0002A728 File Offset: 0x00028928
	public void ChangeToBlob()
	{
		for (int i = 0; i < this.m_ToyMeshes.Length; i++)
		{
			this.m_ToyMeshes[i].SetActive(false);
		}
		this.m_Blobs[(Random.value <= 0.1f) ? 1 : 0].SetActive(true);
		this.m_Particles.Emit(10);
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x0002A780 File Offset: 0x00028980
	public void ChangeToObject()
	{
		this.IncreaseIndex();
		this.ActivateToyObject();
		this.m_Particles.Emit(10);
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x0002A79C File Offset: 0x0002899C
	private void IncreaseIndex()
	{
		this.m_CurrentToyIndex++;
		if (this.m_CurrentToyIndex == this.m_ToyMeshes.Length)
		{
			this.m_CurrentToyIndex = 0;
		}
		GameManager.Instance.GameData.CurrentSaveFile.CH3Data.Toy = this.m_CurrentToyIndex;
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x0002A7F0 File Offset: 0x000289F0
	private void ActivateToyObject()
	{
		for (int i = 0; i < this.m_ToyMeshes.Length; i++)
		{
			this.m_ToyMeshes[i].SetActive(i == this.m_CurrentToyIndex);
		}
		for (int j = 0; j < this.m_Blobs.Length; j++)
		{
			this.m_Blobs[j].SetActive(false);
		}
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x0002A847 File Offset: 0x00028A47
	protected override void OnDisposed()
	{
		this.m_ToyInteractable.OnInteracted -= this.HandleToyOnInteracted;
		base.OnDisposed();
	}

	// Token: 0x040005F8 RID: 1528
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Content;

	// Token: 0x040005F9 RID: 1529
	[Header("GameObjects")]
	[SerializeField]
	private GameObject[] m_ToyMeshes;

	// Token: 0x040005FA RID: 1530
	[SerializeField]
	private GameObject[] m_Blobs;

	// Token: 0x040005FB RID: 1531
	[Header("Interactable")]
	[SerializeField]
	private Interactable m_ToyInteractable;

	// Token: 0x040005FC RID: 1532
	[Header("Effects")]
	[SerializeField]
	private ParticleSystem m_Particles;

	// Token: 0x040005FD RID: 1533
	private int m_CurrentToyIndex;
}
