using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000F9 RID: 249
public class CH5ArenaPillar : TMGMonoBehaviour, IHittable
{
	// Token: 0x1400003A RID: 58
	// (add) Token: 0x06000BEA RID: 3050 RVA: 0x0004C74C File Offset: 0x0004A94C
	// (remove) Token: 0x06000BEB RID: 3051 RVA: 0x0004C784 File Offset: 0x0004A984
	public event EventHandler OnHit;

	// Token: 0x06000BEC RID: 3052 RVA: 0x0004C7BC File Offset: 0x0004A9BC
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_Ink.material.SetFloat("_Cutout", 0f);
		this.m_GeneratorBroken.SetActive(false);
		this.m_BrokenGlass.SetActive(false);
		this.m_Glass.SetActive(true);
		this.m_GearsOn.SetActive(false);
		this.m_GearsOff.SetActive(true);
		this.m_audioSwitch = base.GetComponentInChildren<S13Switch>();
		if (this.m_audioSwitch == null)
		{
			Debug.Log("The Arena Pillar can't find an S13Switch in child objects. Ensure the switch is being proxied into the scene.", base.gameObject);
		}
		this.m_audioSwitch.Play("closed");
		this.m_Generator.transform.DOScaleZ(0.755f, 0.1f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0004C887 File Offset: 0x0004AA87
	public void TurnOn()
	{
		this.m_GearsOn.SetActive(true);
		this.m_GearsOff.SetActive(false);
		this.m_Ink.material.DOFloat(0.6f, "_Cutout", 1f);
	}

	// Token: 0x06000BEE RID: 3054 RVA: 0x0004C8C4 File Offset: 0x0004AAC4
	public void Hit(RaycastHit _hit, WeaponInfo _weaponInfo)
	{
		this.OnHit.Send(this);
		this.m_GeneratorBroken.SetActive(true);
		this.m_Generator.SetActive(false);
		this.m_BrokenGlass.SetActive(true);
		this.m_Glass.SetActive(false);
		this.m_GearsOn.SetActive(false);
		this.m_GearsOff.SetActive(true);
		this.m_audioSwitch.Play("smash");
		this.m_audioSwitch.Stop("closed");
		this.m_audioSwitch.Play("open");
		GameManager.Instance.GameCamera.transform.DOShakePosition(1f, 4f, 15, 90f, false, true).OnComplete(delegate
		{
			GameManager.Instance.GameCamera.transform.localPosition = Vector3.zero;
		});
	}

	// Token: 0x06000BEF RID: 3055 RVA: 0x0004C9A1 File Offset: 0x0004ABA1
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000AC2 RID: 2754
	[SerializeField]
	private GameObject m_Glass;

	// Token: 0x04000AC3 RID: 2755
	[SerializeField]
	private GameObject m_BrokenGlass;

	// Token: 0x04000AC4 RID: 2756
	[SerializeField]
	private GameObject m_Generator;

	// Token: 0x04000AC5 RID: 2757
	[SerializeField]
	private GameObject m_GeneratorBroken;

	// Token: 0x04000AC6 RID: 2758
	[SerializeField]
	private GameObject m_GearsOn;

	// Token: 0x04000AC7 RID: 2759
	[SerializeField]
	private GameObject m_GearsOff;

	// Token: 0x04000AC8 RID: 2760
	[SerializeField]
	private MeshRenderer m_Ink;

	// Token: 0x04000AC9 RID: 2761
	private S13Switch m_audioSwitch;
}
