using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x0200019B RID: 411
public class Interactable : TMGMonoBehaviour
{
	// Token: 0x14000092 RID: 146
	// (add) Token: 0x060011EF RID: 4591 RVA: 0x00065144 File Offset: 0x00063344
	// (remove) Token: 0x060011F0 RID: 4592 RVA: 0x0006517C File Offset: 0x0006337C
	public event EventHandler OnInteracted;

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000651B1 File Offset: 0x000633B1
	public bool isSingleInteraction
	{
		get
		{
			return this.m_EnableSingleInteraction;
		}
	}

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x060011F2 RID: 4594 RVA: 0x000651B9 File Offset: 0x000633B9
	// (set) Token: 0x060011F3 RID: 4595 RVA: 0x000651C1 File Offset: 0x000633C1
	public bool isInteracted { get; private set; }

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x060011F4 RID: 4596 RVA: 0x000651CA File Offset: 0x000633CA
	public bool isHighlightEnabled
	{
		get
		{
			return this.m_EnableHighlight;
		}
	}

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000651D2 File Offset: 0x000633D2
	// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000651DA File Offset: 0x000633DA
	public bool isHighlighted { get; private set; }

	// Token: 0x060011F7 RID: 4599 RVA: 0x000651E4 File Offset: 0x000633E4
	public override void Init()
	{
		if (this.m_EnableHighlight || this.m_AllowShimmer)
		{
			if (this.m_HighlightMeshRenderers.Count <= 0)
			{
				MeshRenderer component = base.GetComponent<MeshRenderer>();
				if (component != null)
				{
					this.m_HighlightMeshRenderers.Add(component);
				}
			}
			for (int i = 0; i < this.m_HighlightMeshRenderers.Count; i++)
			{
				Interactable.MaterialData materialData = new Interactable.MaterialData();
				materialData.MeshRenderer = this.m_HighlightMeshRenderers[i];
				materialData.Materials = this.m_HighlightMeshRenderers[i].materials.ToList<Material>();
				for (int j = 0; j < materialData.Materials.Count; j++)
				{
					materialData.Materials[j].SetFloat("_HighlightStrength", 0f);
					materialData.Materials[j].SetFloat("_Highlight", 0f);
					materialData.Materials[j].SetFloat("_Shimmer", 0f);
				}
				this.m_MaterialDatas.Add(materialData);
			}
		}
	}

	// Token: 0x060011F8 RID: 4600 RVA: 0x000652F4 File Offset: 0x000634F4
	private void Update()
	{
		if (!this.m_AllowShimmer || !this.m_EnableHighlight || !GameManager.Instance.Player)
		{
			return;
		}
		if (this.m_Active)
		{
			if (this.isSingleInteraction && this.m_HasInteractedOnce)
			{
				return;
			}
			this.m_AllEffectsOn = true;
			bool flag = Vector3.SqrMagnitude(GameManager.Instance.Player.transform.position - base.transform.position) < 225f;
			if (this.m_IsShimmering != flag)
			{
				this.SetShimmerActiveState(flag);
				return;
			}
		}
		else
		{
			this.TurnOfAllEFfects();
		}
	}

	// Token: 0x060011F9 RID: 4601 RVA: 0x0006538B File Offset: 0x0006358B
	public void AllowShimmer(bool _active)
	{
		this.m_AllowShimmer = _active;
	}

	// Token: 0x060011FA RID: 4602 RVA: 0x00065394 File Offset: 0x00063594
	public void ResetInteraction()
	{
		this.SetActive(true);
		this.m_HasInteractedOnce = false;
		this.isInteracted = false;
	}

	// Token: 0x060011FB RID: 4603 RVA: 0x000653AB File Offset: 0x000635AB
	public void SetSingleInteraction(bool _isSingle)
	{
		this.m_EnableSingleInteraction = _isSingle;
	}

	// Token: 0x060011FC RID: 4604 RVA: 0x000653B4 File Offset: 0x000635B4
	private void SetShimmerActiveState(bool _active)
	{
		if (this.m_MaterialDatas == null)
		{
			return;
		}
		if (!this.m_AllowShimmer)
		{
			return;
		}
		this.m_IsShimmering = _active;
		float boolToFloat = (_active ? 1f : 0f);
		for (int i = 0; i < this.m_MaterialDatas.Count; i++)
		{
			Interactable.MaterialData materialData = this.m_MaterialDatas[i];
			for (int j = 0; j < materialData.Materials.Count; j++)
			{
				Material mat = materialData.Materials[j];
				if (mat != null)
				{
					if (this.m_IsShimmering)
					{
						mat.DOKill(false);
						if (mat.HasProperty("_Shimmer"))
						{
							mat.SetFloat("_Shimmer", boolToFloat);
						}
						if (mat.HasProperty("_HighlightPower"))
						{
							mat.DOFloat(1f, "_HighlightPower", 0.5f);
						}
					}
					else
					{
						mat.DOKill(false);
						if (mat.HasProperty("_HighlightPower"))
						{
							mat.DOFloat(0f, "_HighlightPower", 0.5f).OnComplete(delegate
							{
								if (mat.HasProperty("_Shimmer"))
								{
									mat.SetFloat("_Shimmer", boolToFloat);
								}
							});
						}
					}
				}
			}
		}
	}

	// Token: 0x060011FD RID: 4605 RVA: 0x00065534 File Offset: 0x00063734
	public void TurnOfAllEFfects()
	{
		if (!this.m_EnableHighlight || base.IsDisposed)
		{
			return;
		}
		if (!this.m_AllEffectsOn)
		{
			return;
		}
		this.m_IsShimmering = false;
		this.m_AllEffectsOn = false;
		for (int i = 0; i < this.m_MaterialDatas.Count; i++)
		{
			Interactable.MaterialData materialData = this.m_MaterialDatas[i];
			for (int j = 0; j < materialData.Materials.Count; j++)
			{
				Material material = materialData.Materials[j];
				material.DOKill(false);
				material.SetFloat("_Shimmer", 0f);
				material.SetFloat("_Highlight", 0f);
				material.SetFloat("_HighlightPower", 0f);
				material.SetFloat("_HighlightStrength", 0f);
			}
		}
	}

	// Token: 0x060011FE RID: 4606 RVA: 0x000655F8 File Offset: 0x000637F8
	public void ForceRemoveEffects()
	{
		if (base.IsDisposed)
		{
			return;
		}
		this.m_IsShimmering = false;
		this.m_AllEffectsOn = false;
		for (int i = 0; i < this.m_MaterialDatas.Count; i++)
		{
			Interactable.MaterialData materialData = this.m_MaterialDatas[i];
			for (int j = 0; j < materialData.Materials.Count; j++)
			{
				Material material = materialData.Materials[j];
				material.DOKill(false);
				material.SetFloat("_Shimmer", 0f);
				material.SetFloat("_Highlight", 0f);
				material.SetFloat("_HighlightPower", 0f);
				material.SetFloat("_HighlightStrength", 0f);
			}
		}
	}

	// Token: 0x060011FF RID: 4607 RVA: 0x000656AC File Offset: 0x000638AC
	public void InteractEnter()
	{
		if (!this.m_Active)
		{
			return;
		}
		if (this.m_EnableSingleInteraction && this.isInteracted)
		{
			return;
		}
		this.m_IsShimmering = false;
		if (this.m_EnableHighlight && !this.isHighlighted)
		{
			for (int i = 0; i < this.m_MaterialDatas.Count; i++)
			{
				Interactable.MaterialData materialData = this.m_MaterialDatas[i];
				for (int j = 0; j < materialData.Materials.Count; j++)
				{
					materialData.Materials[j].SetFloat("_HighlightStrength", 0.05f);
					materialData.Materials[j].DOKill(false);
					materialData.Materials[j].DOFloat(0.09f, "_HighlightStrength", 0.25f).SetLoops(-1, LoopType.Yoyo);
					materialData.Materials[j].SetFloat("_Highlight", 1f);
				}
			}
			this.isHighlighted = true;
		}
		this.OnInteractEnter();
	}

	// Token: 0x06001200 RID: 4608 RVA: 0x000657B0 File Offset: 0x000639B0
	public virtual void OnInteractEnter()
	{
	}

	// Token: 0x06001201 RID: 4609 RVA: 0x000657B4 File Offset: 0x000639B4
	public void Interact()
	{
		if (!this.m_Active)
		{
			return;
		}
		if (this.m_EnableSingleInteraction && this.isInteracted)
		{
			return;
		}
		if (this.m_EnableSingleInteraction)
		{
			this.isInteracted = true;
		}
		this.ExitHighlight();
		this.SetShimmerActiveState(false);
		this.OnInteract();
		if (this.m_EnableSingleInteraction)
		{
			this.TurnOfAllEFfects();
		}
		this.m_HasInteractedOnce = true;
		this.OnInteracted.Send(this);
	}

	// Token: 0x06001202 RID: 4610 RVA: 0x0006581E File Offset: 0x00063A1E
	public virtual void OnInteract()
	{
	}

	// Token: 0x06001203 RID: 4611 RVA: 0x00065820 File Offset: 0x00063A20
	public void InteractExit()
	{
		if (!this.m_Active)
		{
			return;
		}
		if (this.m_EnableSingleInteraction && this.isInteracted)
		{
			return;
		}
		if (this.m_EnableHighlight && this.isHighlighted)
		{
			this.ExitHighlight();
		}
		this.OnInteractExit();
	}

	// Token: 0x06001204 RID: 4612 RVA: 0x00065858 File Offset: 0x00063A58
	private void ExitHighlight()
	{
		if (this.m_EnableHighlight && this.m_MaterialDatas != null)
		{
			for (int i = 0; i < this.m_MaterialDatas.Count; i++)
			{
				Interactable.MaterialData materialData = this.m_MaterialDatas[i];
				for (int j = 0; j < materialData.Materials.Count; j++)
				{
					materialData.Materials[j].DOKill(false);
					materialData.Materials[j].SetFloat("_HighlightStrength", 0f);
					materialData.Materials[j].SetFloat("_Highlight", 0f);
				}
			}
			this.isHighlighted = false;
			this.m_IsShimmering = false;
		}
	}

	// Token: 0x06001205 RID: 4613 RVA: 0x0006590B File Offset: 0x00063B0B
	public virtual void OnInteractExit()
	{
	}

	// Token: 0x06001206 RID: 4614 RVA: 0x0006590D File Offset: 0x00063B0D
	public void SetActive(bool active)
	{
		this.m_Active = active;
		this.SetShimmerActiveState(this.m_Active);
		if (!this.m_Active)
		{
			this.ExitHighlight();
		}
	}

	// Token: 0x06001207 RID: 4615 RVA: 0x00065930 File Offset: 0x00063B30
	protected override void OnDisposed()
	{
		if (this.m_MaterialDatas != null)
		{
			for (int i = 0; i < this.m_MaterialDatas.Count; i++)
			{
				Interactable.MaterialData materialData = this.m_MaterialDatas[i];
				for (int j = 0; j < materialData.Materials.Count; j++)
				{
					materialData.Materials[j].DOKill(false);
				}
			}
			this.m_MaterialDatas.Clear();
			this.m_MaterialDatas = null;
		}
		base.OnDisposed();
	}

	// Token: 0x0400116E RID: 4462
	private const string SHADER_HIGHLIGHT_STRENGTH = "_HighlightStrength";

	// Token: 0x0400116F RID: 4463
	private const string SHADER_HIGHLIGHT_BOOL = "_Highlight";

	// Token: 0x04001170 RID: 4464
	private const string SHADER_SHIMMER_BOOL = "_Shimmer";

	// Token: 0x04001171 RID: 4465
	private const string SHADER_HIGHLIGHT_POWER = "_HighlightPower";

	// Token: 0x04001173 RID: 4467
	[Header("Interact Options")]
	[SerializeField]
	protected bool m_Active;

	// Token: 0x04001174 RID: 4468
	[SerializeField]
	private bool m_EnableSingleInteraction;

	// Token: 0x04001175 RID: 4469
	[Header("Highlight Options")]
	[SerializeField]
	private bool m_EnableHighlight = true;

	// Token: 0x04001176 RID: 4470
	[SerializeField]
	private bool m_AllowShimmer;

	// Token: 0x04001177 RID: 4471
	[SerializeField]
	private List<MeshRenderer> m_HighlightMeshRenderers;

	// Token: 0x0400117A RID: 4474
	protected List<Interactable.MaterialData> m_MaterialDatas = new List<Interactable.MaterialData>();

	// Token: 0x0400117B RID: 4475
	private bool m_HasInteractedOnce;

	// Token: 0x0400117C RID: 4476
	private bool m_IsShimmering;

	// Token: 0x0400117D RID: 4477
	private bool m_AllEffectsOn;

	// Token: 0x02000584 RID: 1412
	public class MaterialData
	{
		// Token: 0x0400221A RID: 8730
		public MeshRenderer MeshRenderer;

		// Token: 0x0400221B RID: 8731
		public List<Material> Materials = new List<Material>();
	}
}
