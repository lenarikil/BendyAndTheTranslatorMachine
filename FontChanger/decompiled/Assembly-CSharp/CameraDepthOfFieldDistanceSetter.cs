using System;
using UnityEngine;
using UnityEngine.PostProcessing;

// Token: 0x0200001E RID: 30
public class CameraDepthOfFieldDistanceSetter : MonoBehaviour
{
	// Token: 0x17000064 RID: 100
	// (get) Token: 0x06000125 RID: 293 RVA: 0x00006C63 File Offset: 0x00004E63
	// (set) Token: 0x06000126 RID: 294 RVA: 0x00006C6B File Offset: 0x00004E6B
	public bool manualDOF
	{
		get
		{
			return this.m_manualDOF;
		}
		set
		{
			Debug.Log("<color=red>CDOFDS.manualDOF = " + value.ToString() + "</color>", this);
			this.m_manualDOF = value;
		}
	}

	// Token: 0x06000127 RID: 295 RVA: 0x00006C90 File Offset: 0x00004E90
	private void Start()
	{
		if (this.sampleSize < 1)
		{
			this.sampleSize = 1;
		}
		this.ppb = base.GetComponent<PostProcessingBehaviour>();
		if (!this.ppb)
		{
			Debug.LogError("Missing PostProcessingBehaviour...", this);
			return;
		}
		this.nonBobingTransform = base.transform.parent.parent;
		if (this.nonBobingTransform.gameObject.name != "HeadContainer")
		{
			Debug.LogError("Missing the non-bobbing parent 'HeadContainer'", this);
		}
	}

	// Token: 0x06000128 RID: 296 RVA: 0x00006D10 File Offset: 0x00004F10
	private void Update()
	{
		if (!this.ppb.profile.depthOfField.enabled)
		{
			return;
		}
		if (!this.manualDOF)
		{
			float num = 0f;
			int num2 = 0;
			for (int i = 0; i < this.sampleSize; i++)
			{
				Vector3 vector = Random.insideUnitSphere * this.sampleSizeMultiplier;
				if (Physics.Raycast(base.transform.position + vector, base.transform.forward, out this.raycastHit, 3.4028235E+38f, this.layerMask, QueryTriggerInteraction.Ignore) && !this.raycastHit.transform.gameObject.CompareTag("IgnoreDoF"))
				{
					num += this.raycastHit.distance;
					num2++;
				}
			}
			if (num2 == 0)
			{
				num = 1000f;
				num2 = 1;
			}
			this.focalDistance = Mathf.SmoothDamp(this.focalDistance, num / (float)num2, ref this.currentVelocity, this.smoothTime);
		}
		this.dofSettings = this.ppb.profile.depthOfField.settings;
		this.dofSettings.focusDistance = this.focalDistance;
		this.ppb.profile.depthOfField.settings = this.dofSettings;
	}

	// Token: 0x06000129 RID: 297 RVA: 0x00006E48 File Offset: 0x00005048
	private bool HasDepthChanged()
	{
		if (!Physics.Raycast(this.nonBobingTransform.position, this.nonBobingTransform.forward, out this.raycastHit, 3.4028235E+38f, this.layerMask, QueryTriggerInteraction.Ignore))
		{
			return true;
		}
		if (Mathf.Abs(this.previousDepth - this.raycastHit.distance) < this.dofDistanceUpdateThreshold)
		{
			return false;
		}
		this.previousDepth = this.raycastHit.distance;
		return true;
	}

	// Token: 0x040000D8 RID: 216
	public LayerMask layerMask;

	// Token: 0x040000D9 RID: 217
	[Tooltip("How fast does the Depth Of Field effect follow changes to the look distance.")]
	public float smoothTime = 0.5f;

	// Token: 0x040000DA RID: 218
	[Tooltip("How many samples per frame do we take to get the look distance.")]
	public int sampleSize = 5;

	// Token: 0x040000DB RID: 219
	[Tooltip("How big is the sample area for the look distance.")]
	public float sampleSizeMultiplier = 1f;

	// Token: 0x040000DC RID: 220
	protected bool m_manualDOF;

	// Token: 0x040000DD RID: 221
	public float focalDistance;

	// Token: 0x040000DE RID: 222
	[SerializeField]
	private float dofDistanceUpdateThreshold = 0.01f;

	// Token: 0x040000DF RID: 223
	[Header("Debugging")]
	[SerializeField]
	private bool showRaycasts;

	// Token: 0x040000E0 RID: 224
	private PostProcessingBehaviour ppb;

	// Token: 0x040000E1 RID: 225
	private DepthOfFieldModel.Settings dofSettings;

	// Token: 0x040000E2 RID: 226
	private RaycastHit raycastHit;

	// Token: 0x040000E3 RID: 227
	private float currentVelocity;

	// Token: 0x040000E4 RID: 228
	private Vector3 previousPosition;

	// Token: 0x040000E5 RID: 229
	private Quaternion previousRotation;

	// Token: 0x040000E6 RID: 230
	[SerializeField]
	private float previousDepth;

	// Token: 0x040000E7 RID: 231
	private Transform nonBobingTransform;

	// Token: 0x040000E8 RID: 232
	private const string IGNOREDOF = "IgnoreDoF";
}
