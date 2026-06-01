using System;
using System.Collections;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020001C7 RID: 455
public class ParticleRandomizedEmitController : TMGMonoBehaviour
{
	// Token: 0x060013C3 RID: 5059 RVA: 0x0006CA8D File Offset: 0x0006AC8D
	public void SetActive(bool _IsActive)
	{
		this.m_ActiveSystem = _IsActive;
		if (_IsActive)
		{
			base.StartCoroutine(this.RandomizeParticleEmission());
			if (this.m_fireOnAwake)
			{
				this.DoEmit();
				return;
			}
		}
		else
		{
			base.StopAllCoroutines();
		}
	}

	// Token: 0x060013C4 RID: 5060 RVA: 0x0006CABB File Offset: 0x0006ACBB
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_System = base.GetComponent<ParticleSystem>();
		this.SetActive(this.m_StartActive);
	}

	// Token: 0x060013C5 RID: 5061 RVA: 0x0006CADB File Offset: 0x0006ACDB
	private IEnumerator RandomizeParticleEmission()
	{
		yield return new WaitForSeconds(Random.Range(this.m_RandomRange.x, this.m_RandomRange.y));
		this.DoEmit();
		if (this.m_ActiveSystem)
		{
			base.StartCoroutine(this.RandomizeParticleEmission());
		}
		yield break;
	}

	// Token: 0x060013C6 RID: 5062 RVA: 0x0006CAEA File Offset: 0x0006ACEA
	private void DoEmit()
	{
		S13AudioManager.Instance.PlayAudio("sfx_bert_steam_bursts");
		this.m_System.Play();
	}

	// Token: 0x04001293 RID: 4755
	[SerializeField]
	private bool m_StartActive;

	// Token: 0x04001294 RID: 4756
	[SerializeField]
	private bool m_fireOnAwake;

	// Token: 0x04001295 RID: 4757
	[SerializeField]
	private Vector2 m_RandomRange = new Vector2(1f, 3f);

	// Token: 0x04001296 RID: 4758
	private bool m_ActiveSystem;

	// Token: 0x04001297 RID: 4759
	private ParticleSystem m_System;
}
