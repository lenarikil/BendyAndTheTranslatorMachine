using System;
using System.Collections.Generic;
using Ai;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A8 RID: 168
public class CH3InkPressurePuzzle : TMGMonoBehaviour
{
	// Token: 0x14000017 RID: 23
	// (add) Token: 0x060007A9 RID: 1961 RVA: 0x000319A0 File Offset: 0x0002FBA0
	// (remove) Token: 0x060007AA RID: 1962 RVA: 0x000319D8 File Offset: 0x0002FBD8
	public event EventHandler OnComplete;

	// Token: 0x060007AB RID: 1963 RVA: 0x00031A10 File Offset: 0x0002FC10
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ValveClips = GameManager.Instance.GetAudioClips("Audio/SFX/CH3/Valves/");
		this.m_PuzzlePanelClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepaneldooropen");
		this.m_PowerCorePickupClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepanelcorepickup");
		this.m_PuzzleSolvedClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepuzzle_allinkvalvesaligned");
		this.m_PuzzleInkRiseClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_valvepuzzle_inkrisinginpipes");
		this.m_Door.SetActive(false);
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			this.m_InkValves[i].Valve.SetActive(false);
			this.m_InkValves[i].Direction = ((Random.value < 0.5f) ? (-1) : 1);
		}
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x00031AE8 File Offset: 0x0002FCE8
	public void Deactivate()
	{
		this.m_Light.enabled = false;
		this.m_Collectable.gameObject.SetActive(false);
		this.m_Door.transform.localEulerAngles += new Vector3(0f, 50f, 0f);
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			this.m_InkValves[i].Ink.localScale = new Vector3(1f, 0.5f, 1f);
		}
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00031B84 File Offset: 0x0002FD84
	public void Activate()
	{
		this.m_Light.enabled = true;
		this.m_Collectable.gameObject.SetActive(true);
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			int num = Random.Range(0, this.m_InkPositions.Length);
			this.m_InkValves[i].Index = num;
			this.m_InkValves[i].Ink.localScale = new Vector3(1f, this.m_InkPositions[num], 1f);
		}
	}

	// Token: 0x060007AE RID: 1966 RVA: 0x00031C14 File Offset: 0x0002FE14
	public void ActivateInteraction()
	{
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			CH3InkPressurePuzzle.InkValve inkValve = this.m_InkValves[i];
			if (inkValve.Index <= 0)
			{
				inkValve.Direction = 1;
			}
			else if (inkValve.Index >= this.m_InkPositions.Length - 1)
			{
				inkValve.Direction = -1;
			}
			inkValve.Valve.SetActive(true);
			inkValve.Valve.OnInteracted += this.HandleValveOnInteracted;
		}
	}

	// Token: 0x060007AF RID: 1967 RVA: 0x00031C94 File Offset: 0x0002FE94
	private void DisableInteraction()
	{
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			CH3InkPressurePuzzle.InkValve inkValve = this.m_InkValves[i];
			inkValve.Valve.SetActive(false);
			inkValve.Valve.OnInteracted -= this.HandleValveOnInteracted;
		}
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x00031CE8 File Offset: 0x0002FEE8
	private void HandleValveOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		if (!this.m_HasSearcher && Random.value < 0.2f)
		{
			this.m_HasSearcher = true;
			TMGMonoBehaviour tmgmonoBehaviour = GameManager.Instance.AssetManager.CreateAsset<SearcherAi>("GamePlay/Characters/Ai_Searcher");
			Vector3 vector = GameManager.Instance.Player.transform.position;
			vector += GameManager.Instance.Player.transform.forward * -5f;
			vector.y -= GameManager.Instance.Player.CharacterController.bounds.extents.y;
			tmgmonoBehaviour.transform.position = vector;
		}
		this.PlayAudio(ref this.m_ValveClips, false);
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			CH3InkPressurePuzzle.InkValve inkValve = this.m_InkValves[i];
			if (inkValve.Valve.Equals(interactable))
			{
				inkValve.Valve.SetActive(false);
				inkValve.Valve.OnInteracted -= this.HandleValveOnInteracted;
				this.RotateValve(inkValve);
				return;
			}
		}
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x00031E14 File Offset: 0x00030014
	private void RotateValve(CH3InkPressurePuzzle.InkValve inkValve)
	{
		float num = 0f;
		float num2 = 1f;
		float num3 = ((inkValve.Direction < 0) ? 180f : (-180f));
		inkValve.Index += inkValve.Direction;
		float endValue = this.m_InkPositions[inkValve.Index];
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(num, inkValve.Valve.transform.DOLocalRotate(new Vector3(num3, 0f, 0f), num2, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		num += num2 / 2f;
		sequence.InsertCallback(num, delegate
		{
			GameManager.Instance.AudioManager.Play(this.m_PuzzleInkRiseClip, AudioObjectType.SOUND_EFFECT, 0, false);
		});
		sequence.Insert(num, inkValve.Ink.DOScaleY(endValue, num2).SetEase(Ease.OutQuad));
		sequence.OnComplete(delegate
		{
			Vector3 localScale = inkValve.Ink.localScale;
			localScale.y = endValue;
			inkValve.Ink.localScale = localScale;
			if (!this.CheckStatus())
			{
				if (inkValve.Index <= 0)
				{
					inkValve.Direction = 1;
				}
				else if (inkValve.Index >= this.m_InkPositions.Length - 1)
				{
					inkValve.Direction = -1;
				}
				inkValve.Valve.SetActive(true);
				inkValve.Valve.OnInteracted += this.HandleValveOnInteracted;
				return;
			}
			this.DisableInteraction();
			this.m_Light.enabled = false;
			this.isComplete = true;
			GameManager.Instance.AudioManager.Play(this.m_PuzzleSolvedClip, AudioObjectType.SOUND_EFFECT, 0, false);
			this.m_Door.SetActive(true);
			this.m_Door.OnInteracted += this.HandleDoorOnInteracted;
		});
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x00031F20 File Offset: 0x00030120
	private bool CheckStatus()
	{
		bool flag = true;
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			if (this.m_InkValves[i].Index != 4)
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x00031F5C File Offset: 0x0003015C
	private void HandleDoorOnInteracted(object sender, EventArgs e)
	{
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.m_Door.SetActive(false);
		GameManager.Instance.AudioManager.Play(this.m_PuzzlePanelClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Door.transform.DOLocalRotate(new Vector3(0f, 50f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutQuad).OnComplete(delegate
		{
			this.m_Collectable.SetActive(true);
			this.m_Collectable.OnInteracted += this.HandleCollectableOnInteracted;
		});
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x00031FE8 File Offset: 0x000301E8
	private void HandleCollectableOnInteracted(object sender, EventArgs e)
	{
		this.m_Collectable.OnInteracted -= this.HandleCollectableOnInteracted;
		this.m_Collectable.Dispose();
		GameManager.Instance.AudioManager.Play(this.m_PowerCorePickupClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_SparkParticles.Emit(10);
		this.OnComplete.Send(this);
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x0003204C File Offset: 0x0003024C
	private AudioObject PlayAudio(ref AudioClip[] audioClips, bool is2D = false)
	{
		if (audioClips == null || audioClips.Length == 0)
		{
			return null;
		}
		int num = Random.Range(0, audioClips.Length);
		AudioClip audioClip = audioClips[num];
		AudioObject audioObject = GameManager.Instance.AudioManager.Play(audioClip, AudioObjectType.SOUND_EFFECT, 0, false);
		audioClips[num] = audioClips[0];
		audioClips[0] = audioClip;
		return audioObject;
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x00032094 File Offset: 0x00030294
	public void ForceComplete()
	{
		this.DisableInteraction();
		if (this.m_Collectable)
		{
			this.m_Collectable.gameObject.SetActive(false);
		}
		this.m_Door.OnInteracted -= this.HandleDoorOnInteracted;
		this.m_Door.SetActive(false);
		this.m_Door.transform.localEulerAngles = new Vector3(0f, 50f, 0f);
		for (int i = 0; i < this.m_InkValves.Count; i++)
		{
			this.m_InkValves[i].Ink.localScale = new Vector3(1f, 0.5f, 1f);
		}
		this.isComplete = true;
		this.m_Light.enabled = false;
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x0003215F File Offset: 0x0003035F
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x040006DD RID: 1757
	private float[] m_InkPositions = new float[] { 0.1f, 0.2f, 0.3f, 0.4f, 0.5f, 0.6f, 0.7f, 0.8f, 0.9f, 1f };

	// Token: 0x040006DF RID: 1759
	[HideInInspector]
	public int ID;

	// Token: 0x040006E0 RID: 1760
	[HideInInspector]
	public bool isComplete;

	// Token: 0x040006E1 RID: 1761
	[SerializeField]
	private Light m_Light;

	// Token: 0x040006E2 RID: 1762
	[SerializeField]
	private Interactable m_Door;

	// Token: 0x040006E3 RID: 1763
	[SerializeField]
	private List<CH3InkPressurePuzzle.InkValve> m_InkValves;

	// Token: 0x040006E4 RID: 1764
	[SerializeField]
	private Interactable m_Collectable;

	// Token: 0x040006E5 RID: 1765
	[SerializeField]
	private ParticleSystem m_SparkParticles;

	// Token: 0x040006E6 RID: 1766
	private AudioClip[] m_ValveClips;

	// Token: 0x040006E7 RID: 1767
	private AudioClip m_PowerCorePickupClip;

	// Token: 0x040006E8 RID: 1768
	private AudioClip m_PuzzlePanelClip;

	// Token: 0x040006E9 RID: 1769
	private AudioClip m_PuzzleSolvedClip;

	// Token: 0x040006EA RID: 1770
	private AudioClip m_PuzzleInkRiseClip;

	// Token: 0x040006EB RID: 1771
	private bool m_HasSearcher;

	// Token: 0x02000538 RID: 1336
	[Serializable]
	public class InkValve
	{
		// Token: 0x0400213A RID: 8506
		public Transform Ink;

		// Token: 0x0400213B RID: 8507
		public Interactable Valve;

		// Token: 0x0400213C RID: 8508
		[HideInInspector]
		public int Direction;

		// Token: 0x0400213D RID: 8509
		[HideInInspector]
		public int Index;
	}
}
