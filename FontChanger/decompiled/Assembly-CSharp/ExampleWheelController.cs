using System;
using UnityEngine;

// Token: 0x0200003E RID: 62
public class ExampleWheelController : MonoBehaviour
{
	// Token: 0x06000265 RID: 613 RVA: 0x0000C545 File Offset: 0x0000A745
	private void Start()
	{
		this.m_Rigidbody = base.GetComponent<Rigidbody>();
		this.m_Rigidbody.maxAngularVelocity = 100f;
	}

	// Token: 0x06000266 RID: 614 RVA: 0x0000C564 File Offset: 0x0000A764
	private void Update()
	{
		if (Input.GetKey(KeyCode.UpArrow))
		{
			this.m_Rigidbody.AddRelativeTorque(new Vector3(-1f * this.acceleration, 0f, 0f), ForceMode.Acceleration);
		}
		else if (Input.GetKey(KeyCode.DownArrow))
		{
			this.m_Rigidbody.AddRelativeTorque(new Vector3(1f * this.acceleration, 0f, 0f), ForceMode.Acceleration);
		}
		float num = -this.m_Rigidbody.angularVelocity.x / 100f;
		if (this.motionVectorRenderer)
		{
			this.motionVectorRenderer.material.SetFloat(ExampleWheelController.Uniforms._MotionAmount, Mathf.Clamp(num, -0.25f, 0.25f));
		}
	}

	// Token: 0x040001A8 RID: 424
	public float acceleration;

	// Token: 0x040001A9 RID: 425
	public Renderer motionVectorRenderer;

	// Token: 0x040001AA RID: 426
	private Rigidbody m_Rigidbody;

	// Token: 0x020004FC RID: 1276
	private static class Uniforms
	{
		// Token: 0x04002091 RID: 8337
		internal static readonly int _MotionAmount = Shader.PropertyToID("_MotionAmount");
	}
}
