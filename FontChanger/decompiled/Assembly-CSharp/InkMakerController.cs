using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000156 RID: 342
public class InkMakerController : TMGMonoBehaviour
{
	// Token: 0x14000078 RID: 120
	// (add) Token: 0x06001082 RID: 4226 RVA: 0x0005E724 File Offset: 0x0005C924
	// (remove) Token: 0x06001083 RID: 4227 RVA: 0x0005E75C File Offset: 0x0005C95C
	public event EventHandler OnTrayInteracted;

	// Token: 0x14000079 RID: 121
	// (add) Token: 0x06001084 RID: 4228 RVA: 0x0005E794 File Offset: 0x0005C994
	// (remove) Token: 0x06001085 RID: 4229 RVA: 0x0005E7CC File Offset: 0x0005C9CC
	public event EventHandler OnGearInteracted;

	// Token: 0x1400007A RID: 122
	// (add) Token: 0x06001086 RID: 4230 RVA: 0x0005E804 File Offset: 0x0005CA04
	// (remove) Token: 0x06001087 RID: 4231 RVA: 0x0005E83C File Offset: 0x0005CA3C
	public event EventHandler OnComplete;

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x06001088 RID: 4232 RVA: 0x0005E871 File Offset: 0x0005CA71
	// (set) Token: 0x06001089 RID: 4233 RVA: 0x0005E879 File Offset: 0x0005CA79
	public bool isGearCreated { get; private set; }

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x0600108A RID: 4234 RVA: 0x0005E882 File Offset: 0x0005CA82
	public bool HasPlunger
	{
		get
		{
			return this.m_PlungerDial.activeSelf;
		}
	}

	// Token: 0x0600108B RID: 4235 RVA: 0x0005E890 File Offset: 0x0005CA90
	public override void Init()
	{
		base.Init();
		this.m_CurrentDialIndex = 3;
		this.m_Dial.localEulerAngles = new Vector3(0f, 0f, -270f);
		this.m_Ink.SetActive(false);
		this.m_PlungerDial.SetActive(false);
	}

	// Token: 0x0600108C RID: 4236 RVA: 0x0005E8E1 File Offset: 0x0005CAE1
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.AddDialListeners();
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x0600108D RID: 4237 RVA: 0x0005E8FB File Offset: 0x0005CAFB
	public void Activate()
	{
		this.Deactivate();
		this.AddTrayListeners();
	}

	// Token: 0x0600108E RID: 4238 RVA: 0x0005E909 File Offset: 0x0005CB09
	public void GivePlunger()
	{
		this.m_GentPipeDial.SetActive(false);
		this.m_PlungerDial.SetActive(true);
	}

	// Token: 0x0600108F RID: 4239 RVA: 0x0005E923 File Offset: 0x0005CB23
	public void Deactivate()
	{
		this.RemoveTrayListeners();
		this.RemoveCrankListeners();
	}

	// Token: 0x06001090 RID: 4240 RVA: 0x0005E931 File Offset: 0x0005CB31
	private void HandleInkTrayOnInteracted(object sender, EventArgs e)
	{
		this.RemoveTrayListeners();
		this.OnTrayInteracted.Send(this);
		this.m_AudioSwitch.Play("add_ink");
		this.m_Ink.SetActive(true);
		this.AddCrankListeners();
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x0005E967 File Offset: 0x0005CB67
	private void AddTrayListeners()
	{
		this.m_InkTray.OnInteracted += this.HandleInkTrayOnInteracted;
		this.m_InkTray.SetActive(true);
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x0005E98C File Offset: 0x0005CB8C
	private void RemoveTrayListeners()
	{
		this.m_InkTray.OnInteracted -= this.HandleInkTrayOnInteracted;
		this.m_InkTray.SetActive(false);
	}

	// Token: 0x06001093 RID: 4243 RVA: 0x0005E9B4 File Offset: 0x0005CBB4
	private void HandleCrackOnInteracted(object sender, EventArgs e)
	{
		this.RemoveCrankListeners();
		this.RemoveDialListeners();
		this.m_AudioSwitch.Play("making");
		float num = 0f;
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(num, this.m_Crank.transform.DOLocalRotate(new Vector3(0f, 0f, 360f), 1.25f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutBack));
		num += 0.25f;
		sequence.Insert(num, this.m_InkTray.transform.DOLocalRotate(new Vector3(0f, 0f, 98f), 0.6f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad));
		num += 0.6f;
		sequence.InsertCallback(num, delegate
		{
			this.m_Ink.SetActive(false);
		});
		sequence.Insert(num, this.m_MakerTransform.DOScaleY(1.01f, 0.1f).SetEase(Ease.InOutQuad).SetLoops(30, LoopType.Yoyo));
		num += 0.2f;
		sequence.Insert(num, this.m_InkTray.transform.DOLocalRotate(new Vector3(0f, 0f, -98f), 0.6f, RotateMode.LocalAxisAdd).SetEase(Ease.OutBounce));
		sequence.OnComplete(new TweenCallback(this.MakerOnComplete));
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x0005EAFB File Offset: 0x0005CCFB
	private void AddCrankListeners()
	{
		this.m_Crank.OnInteracted += this.HandleCrackOnInteracted;
		this.m_Crank.SetActive(true);
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x0005EB20 File Offset: 0x0005CD20
	private void RemoveCrankListeners()
	{
		this.m_Crank.OnInteracted -= this.HandleCrackOnInteracted;
		this.m_Crank.SetActive(false);
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x0005EB48 File Offset: 0x0005CD48
	private void HandleDialFrameOnInteracted(object sender, EventArgs e)
	{
		this.RemoveDialListeners();
		this.m_AudioSwitch.Play("select");
		this.m_CurrentDialIndex++;
		if (this.m_CurrentDialIndex >= 4)
		{
			this.m_CurrentDialIndex = 0;
		}
		this.m_Dial.DOKill(false);
		this.m_Dial.DOLocalRotate(new Vector3(0f, 0f, -90f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutBack).OnComplete(new TweenCallback(this.AddDialListeners));
	}

	// Token: 0x06001097 RID: 4247 RVA: 0x0005EBD4 File Offset: 0x0005CDD4
	private void AddDialListeners()
	{
		this.m_DialFrame.OnInteracted += this.HandleDialFrameOnInteracted;
		this.m_DialFrame.SetActive(true);
	}

	// Token: 0x06001098 RID: 4248 RVA: 0x0005EBF9 File Offset: 0x0005CDF9
	private void RemoveDialListeners()
	{
		this.m_DialFrame.OnInteracted -= this.HandleDialFrameOnInteracted;
		this.m_DialFrame.SetActive(false);
	}

	// Token: 0x06001099 RID: 4249 RVA: 0x0005EC20 File Offset: 0x0005CE20
	private void MakerOnComplete()
	{
		this.m_MakerTransform.localScale = Vector3.one;
		Rigidbody inkObject = this.GetInkObjectType();
		inkObject.transform.position = this.m_Eject.position;
		inkObject.transform.localEulerAngles = new Vector3((float)Random.Range(-35, 35), (float)Random.Range(-35, 35), (float)Random.Range(-35, 35));
		inkObject.AddForce(this.m_Eject.forward * 300f + Vector3.down * 1.5f + this.m_Eject.right * Random.Range(-10f, 10f));
		MeshRenderer inkRenderer = inkObject.GetComponentInChildren<MeshRenderer>();
		inkRenderer.transform.localScale = Vector3.one * 0.01f;
		inkRenderer.transform.DOScale(1f, 1f).SetEase(Ease.InOutQuad);
		Sequence sequence = DOTween.Sequence();
		sequence.Insert(0.25f, inkRenderer.materials[1].DOFloat(1f, "_Dissolve", 2.5f));
		if (this.m_IsAbyssInkMaker && this.m_CurrentDialIndex == 0 && !this.isGearCreated)
		{
			this.isGearCreated = true;
		}
		else
		{
			sequence.InsertCallback(35f, delegate
			{
				if (inkObject)
				{
					inkRenderer.materials[1].DOFloat(0f, "_Dissolve", 2f);
				}
			});
			sequence.InsertCallback(37f, delegate
			{
				if (inkObject)
				{
					inkObject.GetComponentInChildren<InkExplosionEffect>().ExplodeOnly();
					inkRenderer.GetComponent<MeshRenderer>().enabled = false;
					Object.Destroy(inkObject.gameObject, 2f);
				}
			});
		}
		Transform inkBlob = Object.Instantiate<GameObject>(this.m_InkMakerBlob).transform;
		inkBlob.SetParent(inkObject.transform);
		inkBlob.localPosition = Vector3.zero;
		inkBlob.localEulerAngles = Vector3.zero;
		inkBlob.DOScale(0f, 1f).SetEase(Ease.InOutQuad).OnComplete(delegate
		{
			inkBlob.GetComponent<DisposableObject>().Dispose();
		});
		this.AddDialListeners();
		this.OnComplete.Send(this);
	}

	// Token: 0x0600109A RID: 4250 RVA: 0x0005EE58 File Offset: 0x0005D058
	private Rigidbody GetInkObjectType()
	{
		Rigidbody rigidbody = null;
		switch (this.m_CurrentDialIndex)
		{
		case 0:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerGear);
			if (!this.isGearCreated && this.m_IsAbyssInkMaker)
			{
				Interactable component = rigidbody.GetComponent<Interactable>();
				if (component != null)
				{
					component.OnInteracted += this.HandleGearOnInteracted;
					component.SetActive(true);
				}
			}
			break;
		case 1:
			if (this.HasPlunger)
			{
				rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerPlunger);
			}
			else
			{
				rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerRadio);
				rigidbody.centerOfMass += Vector3.down * 0.5f;
			}
			break;
		case 2:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerBone);
			break;
		case 3:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerCup);
			rigidbody.centerOfMass += Vector3.down;
			break;
		}
		return rigidbody;
	}

	// Token: 0x0600109B RID: 4251 RVA: 0x0005EF4E File Offset: 0x0005D14E
	private void HandleGearOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = sender as Interactable;
		interactable.OnInteracted -= this.HandleGearOnInteracted;
		this.OnGearInteracted.Send(this);
		Object.Destroy(interactable.gameObject);
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x0005EF7E File Offset: 0x0005D17E
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000DD5 RID: 3541
	[SerializeField]
	private Transform m_MakerTransform;

	// Token: 0x04000DD6 RID: 3542
	[SerializeField]
	private Transform m_Dial;

	// Token: 0x04000DD7 RID: 3543
	[SerializeField]
	private Interactable m_DialFrame;

	// Token: 0x04000DD8 RID: 3544
	[SerializeField]
	private Interactable m_Crank;

	// Token: 0x04000DD9 RID: 3545
	[SerializeField]
	private Interactable m_InkTray;

	// Token: 0x04000DDA RID: 3546
	[SerializeField]
	private GameObject m_Ink;

	// Token: 0x04000DDB RID: 3547
	[SerializeField]
	private Transform m_Eject;

	// Token: 0x04000DDC RID: 3548
	[Header("Ink Maker Objects")]
	[SerializeField]
	private Rigidbody m_InkMakerBone;

	// Token: 0x04000DDD RID: 3549
	[SerializeField]
	private Rigidbody m_InkMakerCup;

	// Token: 0x04000DDE RID: 3550
	[SerializeField]
	private Rigidbody m_InkMakerRadio;

	// Token: 0x04000DDF RID: 3551
	[SerializeField]
	private Rigidbody m_InkMakerGear;

	// Token: 0x04000DE0 RID: 3552
	[SerializeField]
	private GameObject m_InkMakerBlob;

	// Token: 0x04000DE1 RID: 3553
	[Header("Weapon Maker")]
	[SerializeField]
	private GameObject m_GentPipeDial;

	// Token: 0x04000DE2 RID: 3554
	[SerializeField]
	private GameObject m_PlungerDial;

	// Token: 0x04000DE3 RID: 3555
	[SerializeField]
	private Rigidbody m_InkMakerPlunger;

	// Token: 0x04000DE4 RID: 3556
	[Header("Options")]
	[SerializeField]
	private bool m_IsAbyssInkMaker;

	// Token: 0x04000DE5 RID: 3557
	[SerializeField]
	private bool m_DevTestEnabled;

	// Token: 0x04000DE6 RID: 3558
	private int m_CurrentDialIndex;

	// Token: 0x04000DE7 RID: 3559
	private S13Switch m_AudioSwitch;

	// Token: 0x02000576 RID: 1398
	private enum INK_TYPE
	{
		// Token: 0x040021E1 RID: 8673
		GEAR,
		// Token: 0x040021E2 RID: 8674
		RADIO,
		// Token: 0x040021E3 RID: 8675
		BONE,
		// Token: 0x040021E4 RID: 8676
		CUP,
		// Token: 0x040021E5 RID: 8677
		COUNT
	}
}
