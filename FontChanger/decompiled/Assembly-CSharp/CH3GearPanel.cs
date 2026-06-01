using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class CH3GearPanel : TMGMonoBehaviour
{
	// Token: 0x14000016 RID: 22
	// (add) Token: 0x06000797 RID: 1943 RVA: 0x000313A0 File Offset: 0x0002F5A0
	// (remove) Token: 0x06000798 RID: 1944 RVA: 0x000313D8 File Offset: 0x0002F5D8
	public event EventHandler OnComplete;

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x06000799 RID: 1945 RVA: 0x0003140D File Offset: 0x0002F60D
	public List<Transform> Bolts
	{
		get
		{
			return this.m_Bolts;
		}
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x00031415 File Offset: 0x0002F615
	public override void Init()
	{
		base.Init();
		this.m_Interactable = base.gameObject.GetComponent<Interactable>();
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0003142E File Offset: 0x0002F62E
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_OpenClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_gearmission_gearboxcoveropen");
		this.m_TakeGearClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_gearmission_takegear");
	}

	// Token: 0x0600079C RID: 1948 RVA: 0x00031460 File Offset: 0x0002F660
	public void Activate()
	{
		this.m_Light.TurnOff();
		this.m_Gear.gameObject.SetActive(!this.m_IsEmpty);
		if (this.m_IsEmpty)
		{
			this.m_Light.TurnOn();
		}
	}

	// Token: 0x0600079D RID: 1949 RVA: 0x00031499 File Offset: 0x0002F699
	public void ActivateInteraction()
	{
		this.m_Interactable.OnInteracted += this.HandleOnInteracted;
		this.m_Interactable.SetActive(true);
	}

	// Token: 0x0600079E RID: 1950 RVA: 0x000314C0 File Offset: 0x0002F6C0
	public void RotateGears()
	{
		if (this.isComplete || this.m_IsEmpty)
		{
			return;
		}
		Sequence sequence = DOTween.Sequence();
		for (int i = 0; i < this.m_Gears.Count; i++)
		{
			Transform transform = this.m_Gears[i];
			sequence.Insert(0.25f, transform.DOLocalRotate(new Vector3(0f, 51f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack));
		}
		if (this.m_Gear != null)
		{
			sequence.Insert(0.25f, this.m_Gear.transform.DOLocalRotate(new Vector3(0f, -51f, 0f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBack));
		}
		sequence.OnComplete(new TweenCallback(this.RotateGears));
	}

	// Token: 0x0600079F RID: 1951 RVA: 0x00031598 File Offset: 0x0002F798
	private void HandleOnInteracted(object sender, EventArgs e)
	{
		this.m_Interactable.OnInteracted -= this.HandleOnInteracted;
		for (int i = 0; i < this.m_Bolts.Count; i++)
		{
			this.m_Bolts[i].gameObject.SetActive(false);
		}
		GameManager.Instance.AudioManager.Play(this.m_OpenClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Panel.DOLocalRotate(new Vector3(135f, 0f, 0f), 0.65f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).OnComplete(delegate
		{
			base.GetComponent<BoxCollider>().enabled = false;
			if (this.m_IsEmpty)
			{
				this.OnComplete.Send(this);
			}
			else
			{
				this.m_Gear.SetActive(true);
				this.m_Gear.OnInteracted += this.HandleGearOnInteracted;
			}
			this.m_Panel.DOLocalRotate(new Vector3(-10f, 0f, 0f), 2f, RotateMode.LocalAxisAdd).SetLoops(10, LoopType.Yoyo).SetEase(Ease.InOutQuad);
		});
	}

	// Token: 0x060007A0 RID: 1952 RVA: 0x00031640 File Offset: 0x0002F840
	private void HandleGearOnInteracted(object sender, EventArgs e)
	{
		this.m_Gear.OnInteracted -= this.HandleGearOnInteracted;
		this.m_Gear.Dispose();
		GameManager.Instance.AudioManager.Play(this.m_TakeGearClip, AudioObjectType.SOUND_EFFECT, 0, false);
		this.m_Light.TurnOn();
		this.isComplete = true;
		this.OnComplete.Send(this);
	}

	// Token: 0x060007A1 RID: 1953 RVA: 0x000316A6 File Offset: 0x0002F8A6
	public void DisableInteraction()
	{
		if (this.m_Interactable)
		{
			this.m_Interactable.SetActive(false);
			this.m_Interactable.OnInteracted -= this.HandleOnInteracted;
		}
	}

	// Token: 0x060007A2 RID: 1954 RVA: 0x000316D8 File Offset: 0x0002F8D8
	public void ForceComplete()
	{
		this.m_Panel.localEulerAngles = new Vector3(135f, 0f, 0f);
		base.GetComponent<BoxCollider>().enabled = false;
		if (this.m_Gear)
		{
			this.m_Gear.gameObject.SetActive(false);
		}
		for (int i = 0; i < this.m_Gears.Count; i++)
		{
			Transform transform = this.m_Gears[i];
			if (transform)
			{
				transform.DOKill(false);
			}
		}
		for (int j = 0; j < this.m_Bolts.Count; j++)
		{
			this.m_Bolts[j].gameObject.SetActive(false);
		}
		this.isComplete = true;
		this.m_Light.TurnOn();
	}

	// Token: 0x060007A3 RID: 1955 RVA: 0x000317A0 File Offset: 0x0002F9A0
	protected override void OnDisposed()
	{
		if (this.m_Gear)
		{
			this.m_Gear.OnInteracted -= this.HandleGearOnInteracted;
		}
		if (this.m_Interactable)
		{
			this.m_Interactable.OnInteracted -= this.HandleOnInteracted;
		}
		base.OnDisposed();
	}

	// Token: 0x040006D0 RID: 1744
	[HideInInspector]
	public int ID;

	// Token: 0x040006D1 RID: 1745
	[HideInInspector]
	public bool isComplete;

	// Token: 0x040006D2 RID: 1746
	[Header("Transforms")]
	[SerializeField]
	private Transform m_Panel;

	// Token: 0x040006D3 RID: 1747
	[SerializeField]
	private List<Transform> m_Bolts;

	// Token: 0x040006D4 RID: 1748
	[Header("Gears")]
	[SerializeField]
	private Interactable m_Gear;

	// Token: 0x040006D5 RID: 1749
	[SerializeField]
	private List<Transform> m_Gears;

	// Token: 0x040006D6 RID: 1750
	[Header("Lights")]
	[SerializeField]
	private LightFlicker m_Light;

	// Token: 0x040006D7 RID: 1751
	[Header("Options")]
	[SerializeField]
	private bool m_IsEmpty;

	// Token: 0x040006D8 RID: 1752
	private AudioClip m_OpenClip;

	// Token: 0x040006D9 RID: 1753
	private AudioClip m_TakeGearClip;

	// Token: 0x040006DA RID: 1754
	private Interactable m_Interactable;
}
