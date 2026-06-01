using System;
using System.Collections.Generic;
using DG.Tweening;
using S13Audio;
using TMG.Core;
using UnityEngine;

// Token: 0x020000B0 RID: 176
public class CH3ToyMachine : TMGMonoBehaviour
{
	// Token: 0x14000023 RID: 35
	// (add) Token: 0x06000827 RID: 2087 RVA: 0x00033C80 File Offset: 0x00031E80
	// (remove) Token: 0x06000828 RID: 2088 RVA: 0x00033CB8 File Offset: 0x00031EB8
	public event EventHandler OnComplete;

	// Token: 0x06000829 RID: 2089 RVA: 0x00033CF0 File Offset: 0x00031EF0
	public override void InitOnComplete()
	{
		base.InitOnComplete();
		this.m_ToyRackClip = GameManager.Instance.GetAudioClip("Audio/SFX/CH3/SFX_CH3_toyrack");
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
		this.m_ConveyerSwitch.SetActive(false);
		this.m_Light.SetActive(false);
		this.RandomizeToys(ref this.m_SpinnersLeft);
		this.RandomizeToys(ref this.m_SpinnersRight);
		this.RandomizeConveyer();
	}

	// Token: 0x0600082A RID: 2090 RVA: 0x00033D68 File Offset: 0x00031F68
	private void RandomizeConveyer()
	{
		foreach (object obj in this.m_DollConveyerContent)
		{
			Transform transform = (Transform)obj;
			this.m_DollConveyerContents.Add(transform);
		}
		for (int i = 0; i < this.m_DollConveyerContents.Count; i++)
		{
			this.m_DollConveyerPositions.Add(this.m_DollConveyerContents[i].localPosition);
		}
		this.m_DollConveyerContents.Shuffle<Transform>();
		for (int j = 0; j < this.m_DollConveyerContents.Count; j++)
		{
			this.m_DollConveyerContents[j].localPosition = this.m_DollConveyerPositions[j];
		}
		foreach (object obj2 in this.m_ConveyerContent)
		{
			Transform transform2 = (Transform)obj2;
			this.m_ConveyerContents.Add(transform2);
		}
		for (int k = 0; k < this.m_ConveyerContents.Count; k++)
		{
			this.m_ConveyerPositions.Add(this.m_ConveyerContents[k].localPosition);
		}
		Transform transform3 = this.m_ConveyerContents[0];
		this.m_ConveyerContents.RemoveAt(0);
		Transform transform4 = this.m_ConveyerContents[0];
		this.m_ConveyerContents.RemoveAt(0);
		Transform transform5 = this.m_ConveyerContents[0];
		this.m_ConveyerContents.RemoveAt(0);
		Transform transform6 = this.m_ConveyerContents[0];
		this.m_ConveyerContents.RemoveAt(0);
		this.m_ConveyerContents.Shuffle<Transform>();
		Transform transform7 = this.m_ConveyerContents[4];
		this.m_ConveyerContents.RemoveAt(4);
		Vector3 vector = this.m_ConveyerPositions[6];
		this.m_ConveyerPositions.RemoveAt(6);
		this.m_ConveyerContents.Add(transform3);
		this.m_ConveyerContents.Add(transform4);
		this.m_ConveyerContents.Add(transform5);
		this.m_ConveyerContents.Add(transform6);
		this.m_ConveyerContents.Shuffle<Transform>();
		for (int l = 0; l < this.m_ConveyerContents.Count; l++)
		{
			this.m_ConveyerContents[l].localPosition = this.m_ConveyerPositions[l];
		}
		transform7.localPosition = vector;
		this.m_ConveyerContents.Add(transform7);
		this.m_ConveyerPositions.Insert(6, vector);
		List<Transform> list = new List<Transform>();
		for (int m = 0; m < this.m_ConveyerPositions.Count; m++)
		{
			foreach (Transform transform8 in this.m_ConveyerContents)
			{
				if (transform8.localPosition == this.m_ConveyerPositions[m])
				{
					list.Add(transform8);
					if (m == 6)
					{
						this.m_InitialBlockage = transform8;
					}
				}
			}
		}
		this.m_ConveyerContents.Clear();
		this.m_ConveyerContents = new List<Transform>(list);
	}

	// Token: 0x0600082B RID: 2091 RVA: 0x000340BC File Offset: 0x000322BC
	private void RandomizeToys(ref List<CH3ToyMachine.Spinners> spinners)
	{
		for (int i = 0; i < spinners.Count; i++)
		{
			CH3ToyMachine.Spinners spinners2 = spinners[i];
			if (Random.value > 0.2f)
			{
				int num = Random.Range(0, spinners2.Toys.Count);
				TMGMonoBehaviour tmgmonoBehaviour = spinners2.Toys[num];
				spinners2.Toys.RemoveAt(num);
				tmgmonoBehaviour.Dispose();
			}
		}
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x00034120 File Offset: 0x00032320
	public void Activate(bool isComplete = false)
	{
		this.m_Cables.material.SetFloat("_Shimmer", 1f);
		for (int i = 0; i < this.m_Machines.Count; i++)
		{
			this.m_Machines[i].DOScaleY(1.004f, 0.25f).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		}
		this.ActivateSpinners(ref this.m_SpinnersLeft, ref this.m_WheelLeft);
		this.ActivateSpinners(ref this.m_SpinnersRight, ref this.m_WheelRight);
		this.m_Light.SetActive(true);
		if (isComplete)
		{
			this.ForceComplete();
		}
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x000341C0 File Offset: 0x000323C0
	private void ActivateSpinners(ref List<CH3ToyMachine.Spinners> spinners, ref Transform wheel)
	{
		for (int i = 0; i < spinners.Count; i++)
		{
			CH3ToyMachine.Spinners spinners2 = spinners[i];
			foreach (Interactable interactable in spinners2.Toys)
			{
				interactable.SetActive(true);
				interactable.OnInteracted += this.HandleToyOnInteracted;
			}
			spinners2.LargeWheel.DOLocalRotate(new Vector3(0f, 0f, -3f), 0.25f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
			spinners2.SmallWheel.DOLocalRotate(new Vector3(0f, 0f, -3f), 0.25f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
		}
		wheel.DOLocalRotate(new Vector3(0f, 0f, 6f), 0.5f, RotateMode.LocalAxisAdd).SetEase(Ease.InOutQuad).SetLoops(-1, LoopType.Yoyo);
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x000342DC File Offset: 0x000324DC
	private void HandleToyOnInteracted(object sender, EventArgs e)
	{
		Interactable interactable = (Interactable)sender;
		interactable.OnInteracted -= this.HandleToyOnInteracted;
		GameManager.Instance.Player.PlayPickUpSound();
		if (!this.m_IsLeftSolved && this.CheckSpinner(interactable, ref this.m_SpinnersLeft))
		{
			this.m_WheelLeft.DOKill(false);
			this.m_WheelLeft.DOLocalRotate(new Vector3(0f, 0f, 360f), 5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
			this.m_IsLeftSolved = true;
		}
		if (!this.m_IsRightSolved && this.CheckSpinner(interactable, ref this.m_SpinnersRight))
		{
			this.m_WheelRight.DOKill(false);
			this.m_WheelRight.DOLocalRotate(new Vector3(0f, 0f, 360f), 5f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
			this.m_IsRightSolved = true;
		}
		if (this.m_IsLeftSolved && this.m_IsRightSolved)
		{
			this.OnComplete.Send(this);
			this.EnableConveyer();
			this.EnableDollConveyer();
		}
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x000343F5 File Offset: 0x000325F5
	private void EnableConveyer()
	{
		this.m_ConveyerSwitch.OnInteracted += this.HndleConveyerSwitchOnInteracted;
		this.m_ConveyerSwitch.SetActive(true);
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x0003441C File Offset: 0x0003261C
	private void HndleConveyerSwitchOnInteracted(object sender, EventArgs e)
	{
		this.m_ConveyerSwitch.OnInteracted -= this.HndleConveyerSwitchOnInteracted;
		this.m_ConveyerSwitch.SetActive(false);
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
		this.DOMoveConveyer().OnComplete(new TweenCallback(this.EnableConveyer));
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00034480 File Offset: 0x00032680
	private void EnableDollConveyer()
	{
		Transform transform = this.m_DollConveyerContents[this.m_DollConveyerContents.Count - 1];
		transform.localPosition = this.m_DollConveyerPositions[0] + new Vector3(0f, 0f, 1f);
		this.m_DollConveyerContents.Insert(0, transform);
		this.m_DollConveyerContents.RemoveAt(this.m_DollConveyerContents.Count - 1);
		Sequence sequence = DOTween.Sequence();
		for (int i = 0; i < this.m_DollConveyerContents.Count; i++)
		{
			Transform transform2 = this.m_DollConveyerContents[i];
			sequence.Insert(0f, transform2.DOLocalMoveZ(-1f, 2f, false).SetEase(Ease.Linear).SetRelative(true));
		}
		sequence.OnComplete(new TweenCallback(this.EnableDollConveyer));
	}

	// Token: 0x06000832 RID: 2098 RVA: 0x0003455C File Offset: 0x0003275C
	private Sequence DOMoveConveyer()
	{
		Sequence sequence = DOTween.Sequence();
		Vector3 localPosition = this.m_Lever.localPosition;
		GameManager.Instance.AudioManager.Play(this.m_ToyRackClip, AudioObjectType.SOUND_EFFECT, 0, false);
		sequence.Insert(0.5f, this.m_Lever.DOLocalMoveX(localPosition.x - 0.75f, 0.5f, false).SetEase(Ease.OutQuad));
		sequence.Insert(1.25f, this.m_Lever.DOLocalMoveX(localPosition.x, 0.5f, false).SetEase(Ease.InOutQuad));
		for (int i = 0; i < this.m_ConveyerContents.Count; i++)
		{
			Transform transform = this.m_ConveyerContents[i];
			float num = transform.localPosition.z - 6f;
			sequence.Insert(0.5f, transform.DOLocalMoveZ(num, 4f, false).SetEase(Ease.InOutBack));
		}
		sequence.InsertCallback(5.85f, delegate
		{
			Transform transform2 = this.m_ConveyerContents[this.m_ConveyerContents.Count - 1];
			transform2.localPosition = this.m_ConveyerPositions[0];
			this.m_ConveyerContents.Remove(transform2);
			this.m_ConveyerContents.Insert(0, transform2);
		});
		return sequence;
	}

	// Token: 0x06000833 RID: 2099 RVA: 0x0003465C File Offset: 0x0003285C
	private bool CheckSpinner(Interactable toy, ref List<CH3ToyMachine.Spinners> spinners)
	{
		bool flag = true;
		for (int i = 0; i < spinners.Count; i++)
		{
			CH3ToyMachine.Spinners spinners2 = spinners[i];
			if (spinners2.Toys.Contains(toy))
			{
				spinners2.Toys.Remove(toy);
				toy.Dispose();
				if (spinners2.Toys.Count <= 0)
				{
					if (spinners.Equals(this.m_SpinnersLeft))
					{
						S13AudioManager.Instance.InvokeEvent("evt_activate_workshop_mech_left", 0f);
					}
					else
					{
						S13AudioManager.Instance.InvokeEvent("evt_activate_workshop_mech_right", 0f);
					}
					S13AudioManager instance = S13AudioManager.Instance;
					string text = "evt_toys_found";
					int num = this.m_ToysFound + 1;
					this.m_ToysFound = num;
					instance.InvokeEvent(text + num.ToString(), 0.05f);
					spinners2.isSpinning = true;
					spinners2.LargeWheel.DOKill(false);
					spinners2.LargeWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
					spinners2.SmallWheel.DOKill(false);
					spinners2.SmallWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
				}
			}
			if (!spinners2.isSpinning)
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x06000834 RID: 2100 RVA: 0x000347BC File Offset: 0x000329BC
	private void ForceComplete()
	{
		this.m_InitialBlockage.gameObject.SetActive(false);
		this.m_IsLeftSolved = true;
		this.m_IsRightSolved = true;
		for (int i = 0; i < this.m_SpinnersLeft.Count; i++)
		{
			CH3ToyMachine.Spinners spinners = this.m_SpinnersLeft[i];
			foreach (Interactable interactable in spinners.Toys)
			{
				interactable.Dispose();
			}
			spinners.isSpinning = true;
			spinners.LargeWheel.DOKill(false);
			spinners.LargeWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
			spinners.SmallWheel.DOKill(false);
			spinners.SmallWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}
		for (int j = 0; j < this.m_SpinnersRight.Count; j++)
		{
			CH3ToyMachine.Spinners spinners2 = this.m_SpinnersRight[j];
			foreach (Interactable interactable2 in spinners2.Toys)
			{
				interactable2.Dispose();
			}
			spinners2.isSpinning = true;
			spinners2.LargeWheel.DOKill(false);
			spinners2.LargeWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 2f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
			spinners2.SmallWheel.DOKill(false);
			spinners2.SmallWheel.DOLocalRotate(new Vector3(0f, 0f, -360f), 1f, RotateMode.LocalAxisAdd).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
		}
		S13AudioManager.Instance.InvokeEvent("evt_activate_workshop_mech_left", 0f);
		S13AudioManager.Instance.InvokeEvent("evt_activate_workshop_mech_right", 0f);
		S13AudioManager.Instance.InvokeEvent("evt_toys_found4", 0f);
		this.m_Cables.material.SetFloat("_Shimmer", 0f);
		this.OnComplete.Send(this);
		this.EnableConveyer();
		this.EnableDollConveyer();
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00034A40 File Offset: 0x00032C40
	protected override void OnDisposed()
	{
		this.m_ToyRackClip = null;
		this.m_WheelLeft.DOKill(false);
		this.m_WheelRight.DOKill(false);
		for (int i = 0; i < this.m_SpinnersLeft.Count; i++)
		{
			CH3ToyMachine.Spinners spinners = this.m_SpinnersLeft[i];
			spinners.LargeWheel.DOKill(false);
			spinners.SmallWheel.DOKill(false);
			foreach (Interactable interactable in spinners.Toys)
			{
				interactable.OnInteracted -= this.HandleToyOnInteracted;
			}
		}
		for (int j = 0; j < this.m_SpinnersRight.Count; j++)
		{
			CH3ToyMachine.Spinners spinners2 = this.m_SpinnersRight[j];
			spinners2.LargeWheel.DOKill(false);
			spinners2.SmallWheel.DOKill(false);
			foreach (Interactable interactable2 in spinners2.Toys)
			{
				interactable2.OnInteracted -= this.HandleToyOnInteracted;
			}
		}
		base.OnDisposed();
	}

	// Token: 0x0400072E RID: 1838
	[Header("Conveyer Content")]
	[SerializeField]
	private Transform m_ConveyerContent;

	// Token: 0x0400072F RID: 1839
	[SerializeField]
	private Interactable m_ConveyerSwitch;

	// Token: 0x04000730 RID: 1840
	[SerializeField]
	private Transform m_Lever;

	// Token: 0x04000731 RID: 1841
	[SerializeField]
	private Transform m_DollConveyerContent;

	// Token: 0x04000732 RID: 1842
	[Header("Machines")]
	[SerializeField]
	private List<Transform> m_Machines;

	// Token: 0x04000733 RID: 1843
	[SerializeField]
	private MeshRenderer m_Cables;

	// Token: 0x04000734 RID: 1844
	[Header("Spinners")]
	[SerializeField]
	private List<CH3ToyMachine.Spinners> m_SpinnersLeft;

	// Token: 0x04000735 RID: 1845
	[SerializeField]
	private List<CH3ToyMachine.Spinners> m_SpinnersRight;

	// Token: 0x04000736 RID: 1846
	[Header("Bottom Wheels")]
	[SerializeField]
	private Transform m_WheelLeft;

	// Token: 0x04000737 RID: 1847
	[SerializeField]
	private Transform m_WheelRight;

	// Token: 0x04000738 RID: 1848
	[Header("Light")]
	[SerializeField]
	private GameObject m_Light;

	// Token: 0x04000739 RID: 1849
	private List<Transform> m_ConveyerContents = new List<Transform>();

	// Token: 0x0400073A RID: 1850
	private List<Vector3> m_ConveyerPositions = new List<Vector3>();

	// Token: 0x0400073B RID: 1851
	private List<Transform> m_DollConveyerContents = new List<Transform>();

	// Token: 0x0400073C RID: 1852
	private List<Vector3> m_DollConveyerPositions = new List<Vector3>();

	// Token: 0x0400073D RID: 1853
	private bool m_IsLeftSolved;

	// Token: 0x0400073E RID: 1854
	private bool m_IsRightSolved;

	// Token: 0x0400073F RID: 1855
	private int m_ToysFound;

	// Token: 0x04000740 RID: 1856
	private Transform m_InitialBlockage;

	// Token: 0x04000741 RID: 1857
	private AudioClip m_ToyRackClip;

	// Token: 0x0200053C RID: 1340
	[Serializable]
	public class Spinners
	{
		// Token: 0x04002147 RID: 8519
		public Transform LargeWheel;

		// Token: 0x04002148 RID: 8520
		public Transform SmallWheel;

		// Token: 0x04002149 RID: 8521
		public List<Interactable> Toys;

		// Token: 0x0400214A RID: 8522
		[HideInInspector]
		public bool isSpinning;
	}
}
