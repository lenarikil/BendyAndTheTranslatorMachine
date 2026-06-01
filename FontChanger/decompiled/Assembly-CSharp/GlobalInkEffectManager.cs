using System;
using System.Collections.Generic;
using DG.Tweening;
using TMG.Core;
using UnityEngine;

// Token: 0x020001AF RID: 431
public class GlobalInkEffectManager : TMGAbstractDisposable
{
	// Token: 0x06001308 RID: 4872 RVA: 0x00069504 File Offset: 0x00067704
	public void GetEffects()
	{
		this.ResetEffects();
		Material[] array = Resources.FindObjectsOfTypeAll<Material>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].HasProperty("_BendyPosition"))
			{
				array[i].DOKill(false);
				array[i].SetFloat("_BendyInkPower", 0f);
				array[i].SetVector("_BendyPosition", Vector3.zero);
				this.m_Effects.Add(array[i]);
			}
		}
	}

	// Token: 0x06001309 RID: 4873 RVA: 0x0006957C File Offset: 0x0006777C
	public void SetActive(bool active, bool isInit = false)
	{
		if (this.m_Effects != null)
		{
			for (int i = 0; i < this.m_Effects.Count; i++)
			{
				Material material = this.m_Effects[i];
				if (material != null && material.HasProperty("_BendyInkPower"))
				{
					material.DOKill(false);
					if (!isInit)
					{
						material.DOFloat((float)(active ? 1 : 0), "_BendyInkPower", 1f);
					}
					else
					{
						material.SetFloat("_BendyInkPower", (float)(active ? 1 : 0));
					}
				}
			}
		}
	}

	// Token: 0x0600130A RID: 4874 RVA: 0x00069604 File Offset: 0x00067804
	public void SetPosition(Vector3 position)
	{
		for (int i = 0; i < this.m_Effects.Count; i++)
		{
			Material material = this.m_Effects[i];
			if (material != null && material.HasProperty("_BendyPosition"))
			{
				material.SetVector("_BendyPosition", position);
			}
		}
	}

	// Token: 0x0600130B RID: 4875 RVA: 0x0006965B File Offset: 0x0006785B
	private void ResetEffects()
	{
		this.ClearEffects();
		this.m_Effects = new List<Material>();
	}

	// Token: 0x0600130C RID: 4876 RVA: 0x00069670 File Offset: 0x00067870
	public void ClearEffects()
	{
		if (this.m_Effects != null)
		{
			for (int i = 0; i < this.m_Effects.Count; i++)
			{
				Material material = this.m_Effects[i];
				if (material != null)
				{
					material.DOKill(false);
					if (material.HasProperty("_BendyInkPower"))
					{
						material.SetFloat("_BendyInkPower", 0f);
					}
					if (material.HasProperty("_BendyPosition"))
					{
						material.SetVector("_BendyPosition", Vector3.zero);
					}
				}
			}
			this.m_Effects.Clear();
			this.m_Effects = null;
		}
	}

	// Token: 0x0600130D RID: 4877 RVA: 0x0006970D File Offset: 0x0006790D
	protected override void OnDisposed()
	{
		this.ClearEffects();
		base.OnDisposed();
	}

	// Token: 0x0400120B RID: 4619
	private const string BENDY_INK_POWER = "_BendyInkPower";

	// Token: 0x0400120C RID: 4620
	private const string BENDY_POSITION = "_BendyPosition";

	// Token: 0x0400120D RID: 4621
	private List<Material> m_Effects;
}
