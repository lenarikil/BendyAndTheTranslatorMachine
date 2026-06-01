using System;
using UnityEngine;

namespace _Decal
{
	// Token: 0x020002D8 RID: 728
	[RequireComponent(typeof(MeshFilter))]
	[RequireComponent(typeof(MeshRenderer))]
	[ExecuteInEditMode]
	public class Decal : MonoBehaviour
	{
		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x000B2D56 File Offset: 0x000B0F56
		public Texture texture
		{
			get
			{
				if (!this.material)
				{
					return null;
				}
				return this.material.mainTexture;
			}
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000B2D72 File Offset: 0x000B0F72
		private void OnEnable()
		{
			if (Application.isPlaying)
			{
				base.enabled = false;
				this.DeserializeMeshData();
			}
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000B2D88 File Offset: 0x000B0F88
		private void Start()
		{
			base.transform.hasChanged = false;
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000B2D96 File Offset: 0x000B0F96
		private void OnDrawGizmosSelected()
		{
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x000B2DB7 File Offset: 0x000B0FB7
		public GameObject[] ForceBuild()
		{
			return new GameObject[0];
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000B2DC0 File Offset: 0x000B0FC0
		private void DeserializeMeshData()
		{
			Mesh mesh = base.GetComponent<MeshFilter>().sharedMesh;
			if (mesh != null)
			{
				return;
			}
			if (this.vertices == null || this.vertices.Length == 0)
			{
				return;
			}
			mesh = new Mesh();
			mesh.vertices = this.vertices;
			mesh.normals = this.normals;
			mesh.uv = this.uv;
			mesh.uv2 = this.uv2;
			mesh.triangles = this.triangles;
			base.GetComponent<MeshFilter>().sharedMesh = mesh;
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000B2E44 File Offset: 0x000B1044
		private void SerializeMeshData()
		{
			Mesh sharedMesh = base.GetComponent<MeshFilter>().sharedMesh;
			if (sharedMesh == null)
			{
				Debug.LogWarning("Unable to serialize Decal mesh data, as there is no mesh.", this);
				return;
			}
			this.vertices = sharedMesh.vertices;
			this.normals = sharedMesh.normals;
			this.uv = sharedMesh.uv;
			this.uv2 = sharedMesh.uv2;
			this.triangles = sharedMesh.triangles;
		}

		// Token: 0x04001AB8 RID: 6840
		public Material material;

		// Token: 0x04001AB9 RID: 6841
		public Sprite sprite;

		// Token: 0x04001ABA RID: 6842
		public float maxAngle = 90f;

		// Token: 0x04001ABB RID: 6843
		public float pushDistance = 0.0001f;

		// Token: 0x04001ABC RID: 6844
		public LayerMask affectedLayers = -1;

		// Token: 0x04001ABD RID: 6845
		[SerializeField]
		private Vector3[] vertices;

		// Token: 0x04001ABE RID: 6846
		[SerializeField]
		private Vector3[] normals;

		// Token: 0x04001ABF RID: 6847
		[SerializeField]
		private Vector2[] uv;

		// Token: 0x04001AC0 RID: 6848
		[SerializeField]
		private Vector2[] uv2;

		// Token: 0x04001AC1 RID: 6849
		[SerializeField]
		private int[] triangles;
	}
}
