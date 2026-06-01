using System;
using System.Collections;
using UnityEngine;

namespace TMPro.Examples
{
	// Token: 0x020002C4 RID: 708
	public class TMP_WarpText : MonoBehaviour
	{
		// Token: 0x06001EC2 RID: 7874 RVA: 0x000B06F2 File Offset: 0x000AE8F2
		private void Awake()
		{
			this.m_TextComponent = base.gameObject.GetComponent<TMP_Text>();
		}

		// Token: 0x06001EC3 RID: 7875 RVA: 0x000B0705 File Offset: 0x000AE905
		private void Start()
		{
		}

		// Token: 0x06001EC4 RID: 7876 RVA: 0x000B0707 File Offset: 0x000AE907
		private void OnEnable()
		{
			base.StartCoroutine(this.WarpText());
		}

		// Token: 0x06001EC5 RID: 7877 RVA: 0x000B0716 File Offset: 0x000AE916
		private AnimationCurve CopyAnimationCurve(AnimationCurve curve)
		{
			return new AnimationCurve
			{
				keys = curve.keys
			};
		}

		// Token: 0x06001EC6 RID: 7878 RVA: 0x000B0729 File Offset: 0x000AE929
		private IEnumerator WarpText()
		{
			this.VertexCurve.preWrapMode = WrapMode.Once;
			this.VertexCurve.postWrapMode = WrapMode.Once;
			this.m_TextComponent.havePropertiesChanged = true;
			float old_CurveScale = this.CurveScale;
			AnimationCurve old_curve = this.CopyAnimationCurve(this.VertexCurve);
			bool isComplete = false;
			while (!isComplete)
			{
				if (!this.m_TextComponent.havePropertiesChanged && old_CurveScale == this.CurveScale && old_curve.keys[1].value == this.VertexCurve.keys[1].value)
				{
					yield return null;
				}
				else
				{
					old_CurveScale = this.CurveScale;
					old_curve = this.CopyAnimationCurve(this.VertexCurve);
					this.m_TextComponent.ForceMeshUpdate();
					TMP_TextInfo textInfo = this.m_TextComponent.textInfo;
					int characterCount = textInfo.characterCount;
					if (characterCount != 0)
					{
						float x = this.m_TextComponent.bounds.min.x;
						float x2 = this.m_TextComponent.bounds.max.x;
						for (int i = 0; i < characterCount; i++)
						{
							if (textInfo.characterInfo[i].isVisible)
							{
								int vertexIndex = textInfo.characterInfo[i].vertexIndex;
								int materialReferenceIndex = textInfo.characterInfo[i].materialReferenceIndex;
								Vector3[] vertices = textInfo.meshInfo[materialReferenceIndex].vertices;
								Vector3 vector = new Vector2((vertices[vertexIndex].x + vertices[vertexIndex + 2].x) / 2f, textInfo.characterInfo[i].baseLine);
								vertices[vertexIndex] += -vector;
								vertices[vertexIndex + 1] += -vector;
								vertices[vertexIndex + 2] += -vector;
								vertices[vertexIndex + 3] += -vector;
								float num = (vector.x - x) / (x2 - x);
								float num2 = num + 0.0001f;
								float num3 = this.VertexCurve.Evaluate(num) * this.CurveScale;
								float num4 = this.VertexCurve.Evaluate(num2) * this.CurveScale;
								Vector3 vector2 = new Vector3(1f, 0f, 0f);
								Vector3 vector3 = new Vector3(num2 * (x2 - x) + x, num4) - new Vector3(vector.x, num3);
								float num5 = Mathf.Acos(Vector3.Dot(vector2, vector3.normalized)) * 57.29578f;
								float num6 = ((Vector3.Cross(vector2, vector3).z > 0f) ? num5 : (360f - num5));
								Matrix4x4 matrix4x = Matrix4x4.TRS(new Vector3(0f, num3, 0f), Quaternion.Euler(0f, 0f, num6), Vector3.one);
								vertices[vertexIndex] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex]);
								vertices[vertexIndex + 1] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 1]);
								vertices[vertexIndex + 2] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 2]);
								vertices[vertexIndex + 3] = matrix4x.MultiplyPoint3x4(vertices[vertexIndex + 3]);
								vertices[vertexIndex] += vector;
								vertices[vertexIndex + 1] += vector;
								vertices[vertexIndex + 2] += vector;
								vertices[vertexIndex + 3] += vector;
							}
						}
						this.m_TextComponent.UpdateVertexData();
						isComplete = true;
						yield return new WaitForSeconds(0.025f);
					}
				}
			}
			yield break;
		}

		// Token: 0x04001A4F RID: 6735
		private TMP_Text m_TextComponent;

		// Token: 0x04001A50 RID: 6736
		public AnimationCurve VertexCurve = new AnimationCurve(new Keyframe[]
		{
			new Keyframe(0f, 0f),
			new Keyframe(0.25f, 2f),
			new Keyframe(0.5f, 0f),
			new Keyframe(0.75f, 2f),
			new Keyframe(1f, 0f)
		});

		// Token: 0x04001A51 RID: 6737
		public float AngleMultiplier = 1f;

		// Token: 0x04001A52 RID: 6738
		public float SpeedMultiplier = 1f;

		// Token: 0x04001A53 RID: 6739
		public float CurveScale = 1f;
	}
}
