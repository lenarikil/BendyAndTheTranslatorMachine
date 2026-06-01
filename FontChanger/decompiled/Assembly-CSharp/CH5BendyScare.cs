using System;
using Ai;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000FE RID: 254
public class CH5BendyScare : TMGMonoBehaviour
{
	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000C09 RID: 3081 RVA: 0x0004CC5F File Offset: 0x0004AE5F
	// (set) Token: 0x06000C0A RID: 3082 RVA: 0x0004CC67 File Offset: 0x0004AE67
	public BendyAi Bendy { get; private set; }

	// Token: 0x06000C0B RID: 3083 RVA: 0x0004CC70 File Offset: 0x0004AE70
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_QuietClip = GameManager.Instance.GetAudioClip("Audio/DIA/CH5/AliceA/DIA_CH5_ALICEA_QUIET");
		this.m_BendyMusic = GameManager.Instance.GetAudioClip("Audio/MUS/CH5/MUS_WalkingWithTheDemon");
	}

	// Token: 0x06000C0C RID: 3084 RVA: 0x0004CCA4 File Offset: 0x0004AEA4
	public void SpawnBendy()
	{
		GameManager.Instance.ShowDialogue(DialogueDataVO.Create(this.m_QuietClip, "DIACH5/DIA_CH5_ALLISON_QUIET", false));
		this.m_BendyMusicObject = GameManager.Instance.AudioManager.Play(this.m_BendyMusic, AudioObjectType.MUSIC, 0, false);
		if (this.m_BendyMusicObject)
		{
			this.m_BendyMusicObject.AudioSource.volume = 0f;
			this.m_BendyMusicObject.AudioSource.DOFade(1f, 1f);
		}
		this.Bendy = Object.Instantiate<BendyAi>(this.m_BendyPrefab);
		BendySpawner bendySpawner = this.m_BendySpawners.BendySpawners[0];
		BendySpawner bendySpawner2 = this.m_BendySpawners.BendySpawners[1];
		this.m_BendySpawners.Use();
		this.Bendy.transform.position = bendySpawner.Watpoints[0].transform.position;
		this.Bendy.transform.eulerAngles = bendySpawner.Watpoints[0].transform.eulerAngles;
		this.Bendy.OnWaypointComplete += this.HandleBendyOnWaypointComplete;
		this.Bendy.UpdateWaypointList(bendySpawner2.Watpoints, false);
		this.Bendy.SetPassive(true);
	}

	// Token: 0x06000C0D RID: 3085 RVA: 0x0004CDEC File Offset: 0x0004AFEC
	private void HandleBendyOnWaypointComplete(object sender, EventArgs e)
	{
		this.Bendy.OnWaypointComplete -= this.HandleBendyOnWaypointComplete;
		this.m_BendySpawners.Reset();
		if (this.Bendy)
		{
			this.ClearMusic();
			this.Bendy.Dispose();
			this.Bendy = null;
		}
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x0004CE40 File Offset: 0x0004B040
	private void ClearMusic()
	{
		if (this.m_BendyMusicObject != null)
		{
			this.m_BendyMusicObject.AudioSource.DOFade(0f, 1f).OnComplete(delegate
			{
				this.m_BendyMusicObject.Clear();
				this.m_BendyMusicObject = null;
			});
		}
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x0004CE7C File Offset: 0x0004B07C
	protected override void OnDisposed()
	{
		this.m_QuietClip = null;
		this.m_BendyMusic = null;
		this.m_BendySpawners.Reset();
		if (this.Bendy)
		{
			this.Bendy.Dispose();
			this.Bendy = null;
		}
		if (this.m_BendyMusicObject != null)
		{
			this.m_BendyMusicObject.AudioSource.DOFade(0f, 1f).OnComplete(delegate
			{
				if (this.m_BendyMusicObject != null)
				{
					this.m_BendyMusicObject.Clear();
					this.m_BendyMusicObject = null;
				}
				base.OnDisposed();
			});
		}
	}

	// Token: 0x04000AD4 RID: 2772
	[Header("Bendy")]
	[SerializeField]
	private BendySpawnerList m_BendySpawners;

	// Token: 0x04000AD5 RID: 2773
	[SerializeField]
	private BendyAi m_BendyPrefab;

	// Token: 0x04000AD7 RID: 2775
	private AudioClip m_QuietClip;

	// Token: 0x04000AD8 RID: 2776
	private AudioClip m_BendyMusic;

	// Token: 0x04000AD9 RID: 2777
	private AudioObject m_BendyMusicObject;
}
