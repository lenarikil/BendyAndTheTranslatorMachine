using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class ParticleSystemPause : MonoBehaviour
{
	// Token: 0x06000156 RID: 342 RVA: 0x00007960 File Offset: 0x00005B60
	private void OnValidate()
	{
		if (!this.ps)
		{
			this.ps = base.GetComponent<ParticleSystem>();
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000797B File Offset: 0x00005B7B
	private void Awake()
	{
		if (!this.ps)
		{
			this.ps = base.GetComponent<ParticleSystem>();
		}
	}

	// Token: 0x06000158 RID: 344 RVA: 0x00007996 File Offset: 0x00005B96
	private IEnumerator Start()
	{
		int maxCount = 100;
		SimpleCull sc = null;
		do
		{
			int num = maxCount;
			maxCount = num - 1;
			if (num <= 0)
			{
				goto Block_1;
			}
			sc = Object.FindObjectOfType<SimpleCull>();
			yield return null;
		}
		while (sc == null);
		do
		{
			yield return null;
		}
		while (!sc.cullTransform);
		if (Vector3.Distance(base.transform.position, sc.cullTransform.position) > sc.cullingDistance)
		{
			this.OnBecameInvisible();
		}
		yield break;
		Block_1:
		yield break;
	}

	// Token: 0x06000159 RID: 345 RVA: 0x000079A5 File Offset: 0x00005BA5
	private void OnBecameVisible()
	{
		if (this.ps && this.ps.isPaused)
		{
			this.ps.Play();
		}
	}

	// Token: 0x0600015A RID: 346 RVA: 0x000079CC File Offset: 0x00005BCC
	private void OnBecameInvisible()
	{
		if (this.ps && this.ps.isPlaying)
		{
			this.ps.Pause();
		}
	}

	// Token: 0x040000FC RID: 252
	public ParticleSystem ps;
}
