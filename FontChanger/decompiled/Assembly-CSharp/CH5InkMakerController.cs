using System;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x02000105 RID: 261
public class CH5InkMakerController : TMGMonoBehaviour
{
	// Token: 0x14000041 RID: 65
	// (add) Token: 0x06000C52 RID: 3154 RVA: 0x0004DFD4 File Offset: 0x0004C1D4
	// (remove) Token: 0x06000C53 RID: 3155 RVA: 0x0004E00C File Offset: 0x0004C20C
	public event EventHandler OnTrayInteracted;

	// Token: 0x14000042 RID: 66
	// (add) Token: 0x06000C54 RID: 3156 RVA: 0x0004E044 File Offset: 0x0004C244
	// (remove) Token: 0x06000C55 RID: 3157 RVA: 0x0004E07C File Offset: 0x0004C27C
	public event EventHandler OnPipeBasicInteracted;

	// Token: 0x14000043 RID: 67
	// (add) Token: 0x06000C56 RID: 3158 RVA: 0x0004E0B4 File Offset: 0x0004C2B4
	// (remove) Token: 0x06000C57 RID: 3159 RVA: 0x0004E0EC File Offset: 0x0004C2EC
	public event EventHandler OnPipeCornerInteracted;

	// Token: 0x14000044 RID: 68
	// (add) Token: 0x06000C58 RID: 3160 RVA: 0x0004E124 File Offset: 0x0004C324
	// (remove) Token: 0x06000C59 RID: 3161 RVA: 0x0004E15C File Offset: 0x0004C35C
	public event EventHandler OnPipeThreeWayInteracted;

	// Token: 0x14000045 RID: 69
	// (add) Token: 0x06000C5A RID: 3162 RVA: 0x0004E194 File Offset: 0x0004C394
	// (remove) Token: 0x06000C5B RID: 3163 RVA: 0x0004E1CC File Offset: 0x0004C3CC
	public event EventHandler OnComplete;

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000C5C RID: 3164 RVA: 0x0004E201 File Offset: 0x0004C401
	// (set) Token: 0x06000C5D RID: 3165 RVA: 0x0004E209 File Offset: 0x0004C409
	public bool IsPipeBasicCreated { get; private set; }

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0004E212 File Offset: 0x0004C412
	// (set) Token: 0x06000C5F RID: 3167 RVA: 0x0004E21A File Offset: 0x0004C41A
	public bool IsPipeCornerCreated { get; private set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000C60 RID: 3168 RVA: 0x0004E223 File Offset: 0x0004C423
	// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0004E22B File Offset: 0x0004C42B
	public bool IsPipeThreeWayCreated { get; private set; }

	// Token: 0x06000C62 RID: 3170 RVA: 0x0004E234 File Offset: 0x0004C434
	public override void Init()
	{
		base.Init();
		this.m_CurrentDialIndex = 2;
		this.m_Dial.localEulerAngles = new Vector3(0f, 0f, -180f);
		this.m_Ink.SetActive(false);
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x0004E26E File Offset: 0x0004C46E
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.AddDialListeners();
		this.m_AudioSwitch = base.GetComponentInChildren<S13Switch>();
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x0004E288 File Offset: 0x0004C488
	public void Activate()
	{
		this.Deactivate();
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleBasic.IsComplete)
		{
			this.IsPipeBasicCreated = true;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleCorner.IsComplete)
		{
			this.IsPipeCornerCreated = true;
		}
		if (GameManager.Instance.GameData.CurrentSaveFile.CH5Data.PipePuzzleThreeWay.IsComplete)
		{
			this.IsPipeThreeWayCreated = true;
		}
		this.AddTrayListeners();
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x0004E316 File Offset: 0x0004C516
	public void Deactivate()
	{
		this.RemoveTrayListeners();
		this.RemoveCrankListeners();
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x0004E324 File Offset: 0x0004C524
	private void HandleInkTrayOnInteracted(object sender, EventArgs e)
	{
		this.RemoveTrayListeners();
		this.OnTrayInteracted.Send(this);
		this.m_AudioSwitch.Play("add_ink");
		this.m_Ink.SetActive(true);
		this.AddCrankListeners();
	}

	// Token: 0x06000C67 RID: 3175 RVA: 0x0004E35A File Offset: 0x0004C55A
	private void AddTrayListeners()
	{
		this.m_InkTray.OnInteracted += this.HandleInkTrayOnInteracted;
		this.m_InkTray.SetActive(true);
	}

	// Token: 0x06000C68 RID: 3176 RVA: 0x0004E37F File Offset: 0x0004C57F
	private void RemoveTrayListeners()
	{
		this.m_InkTray.OnInteracted -= this.HandleInkTrayOnInteracted;
		this.m_InkTray.SetActive(false);
	}

	// Token: 0x06000C69 RID: 3177 RVA: 0x0004E3A4 File Offset: 0x0004C5A4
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

	// Token: 0x06000C6A RID: 3178 RVA: 0x0004E4EB File Offset: 0x0004C6EB
	private void AddCrankListeners()
	{
		this.m_Crank.OnInteracted += this.HandleCrackOnInteracted;
		this.m_Crank.SetActive(true);
	}

	// Token: 0x06000C6B RID: 3179 RVA: 0x0004E510 File Offset: 0x0004C710
	private void RemoveCrankListeners()
	{
		this.m_Crank.OnInteracted -= this.HandleCrackOnInteracted;
		this.m_Crank.SetActive(false);
	}

	// Token: 0x06000C6C RID: 3180 RVA: 0x0004E538 File Offset: 0x0004C738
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

	// Token: 0x06000C6D RID: 3181 RVA: 0x0004E5C4 File Offset: 0x0004C7C4
	private void AddDialListeners()
	{
		this.m_DialFrame.OnInteracted += this.HandleDialFrameOnInteracted;
		this.m_DialFrame.SetActive(true);
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x0004E5E9 File Offset: 0x0004C7E9
	private void RemoveDialListeners()
	{
		this.m_DialFrame.OnInteracted -= this.HandleDialFrameOnInteracted;
		this.m_DialFrame.SetActive(false);
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x0004E610 File Offset: 0x0004C810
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
		if (this.m_CurrentDialIndex == 3 && !this.IsPipeBasicCreated)
		{
			this.IsPipeBasicCreated = true;
		}
		else if (this.m_CurrentDialIndex == 0 && !this.IsPipeCornerCreated)
		{
			this.IsPipeCornerCreated = true;
		}
		else if (this.m_CurrentDialIndex == 1 && !this.IsPipeThreeWayCreated)
		{
			this.IsPipeThreeWayCreated = true;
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

	// Token: 0x06000C70 RID: 3184 RVA: 0x0004E874 File Offset: 0x0004CA74
	private Rigidbody GetInkObjectType()
	{
		Rigidbody rigidbody = null;
		switch (this.m_CurrentDialIndex)
		{
		case 0:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerPipeCorner);
			if (!this.IsPipeCornerCreated)
			{
				Interactable component = rigidbody.GetComponent<Interactable>();
				if (component)
				{
					component.OnInteracted += this.HandlePipeCornerOnInteracted;
					component.SetActive(true);
				}
			}
			break;
		case 1:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerPipeThreeWay);
			if (!this.IsPipeThreeWayCreated)
			{
				Interactable component2 = rigidbody.GetComponent<Interactable>();
				if (component2)
				{
					component2.OnInteracted += this.HandlePipeThreeWayOnInteracted;
					component2.SetActive(true);
				}
			}
			break;
		case 2:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerGear);
			break;
		case 3:
			rigidbody = Object.Instantiate<Rigidbody>(this.m_InkMakerPipeBasic);
			if (!this.IsPipeBasicCreated)
			{
				Interactable component3 = rigidbody.GetComponent<Interactable>();
				if (component3)
				{
					component3.OnInteracted += this.HandlePipeBasicOnInteracted;
					component3.SetActive(true);
				}
			}
			break;
		}
		return rigidbody;
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x0004E979 File Offset: 0x0004CB79
	private void HandlePipeBasicOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = sender as Interactable;
		interactable.OnInteracted -= this.HandlePipeBasicOnInteracted;
		this.OnPipeBasicInteracted.Send(this);
		Object.Destroy(interactable.gameObject);
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x0004E9A9 File Offset: 0x0004CBA9
	private void HandlePipeCornerOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = sender as Interactable;
		interactable.OnInteracted -= this.HandlePipeCornerOnInteracted;
		this.OnPipeCornerInteracted.Send(this);
		Object.Destroy(interactable.gameObject);
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x0004E9D9 File Offset: 0x0004CBD9
	private void HandlePipeThreeWayOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = sender as Interactable;
		interactable.OnInteracted -= this.HandlePipeThreeWayOnInteracted;
		this.OnPipeThreeWayInteracted.Send(this);
		Object.Destroy(interactable.gameObject);
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x0004EA09 File Offset: 0x0004CC09
	protected override void OnDisposed()
	{
		base.OnDisposed();
	}

	// Token: 0x04000B0A RID: 2826
	[SerializeField]
	private Transform m_MakerTransform;

	// Token: 0x04000B0B RID: 2827
	[SerializeField]
	private Transform m_Dial;

	// Token: 0x04000B0C RID: 2828
	[SerializeField]
	private Interactable m_DialFrame;

	// Token: 0x04000B0D RID: 2829
	[SerializeField]
	private Interactable m_Crank;

	// Token: 0x04000B0E RID: 2830
	[SerializeField]
	private Interactable m_InkTray;

	// Token: 0x04000B0F RID: 2831
	[SerializeField]
	private GameObject m_Ink;

	// Token: 0x04000B10 RID: 2832
	[SerializeField]
	private Transform m_Eject;

	// Token: 0x04000B11 RID: 2833
	[Header("Ink Maker Objects")]
	[SerializeField]
	private Rigidbody m_InkMakerPipeBasic;

	// Token: 0x04000B12 RID: 2834
	[SerializeField]
	private Rigidbody m_InkMakerPipeCorner;

	// Token: 0x04000B13 RID: 2835
	[SerializeField]
	private Rigidbody m_InkMakerPipeThreeWay;

	// Token: 0x04000B14 RID: 2836
	[SerializeField]
	private Rigidbody m_InkMakerGear;

	// Token: 0x04000B15 RID: 2837
	[SerializeField]
	private GameObject m_InkMakerBlob;

	// Token: 0x04000B16 RID: 2838
	private int m_CurrentDialIndex;

	// Token: 0x04000B17 RID: 2839
	private S13Switch m_AudioSwitch;

	// Token: 0x0200055F RID: 1375
	private enum INK_TYPE
	{
		// Token: 0x040021A9 RID: 8617
		PIPE_FOUR_WAY,
		// Token: 0x040021AA RID: 8618
		PIPE_BASIC,
		// Token: 0x040021AB RID: 8619
		PIPE_CORNER,
		// Token: 0x040021AC RID: 8620
		PIPE_THREE_WAY,
		// Token: 0x040021AD RID: 8621
		COUNT
	}
}
