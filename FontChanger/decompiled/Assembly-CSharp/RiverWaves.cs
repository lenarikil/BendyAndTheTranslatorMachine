using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000183 RID: 387
public class RiverWaves : MonoBehaviour
{
	// Token: 0x06001154 RID: 4436 RVA: 0x00062908 File Offset: 0x00060B08
	private void Start()
	{
		this.WaterMesh = base.GetComponent<MeshFilter>().mesh;
		this.WaterMeshCollider = base.GetComponent<MeshCollider>();
		this.StartingVertPositions = this.WaterMesh.vertices;
		this.newVertPositions = (Vector3[])this.StartingVertPositions.Clone();
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x00062959 File Offset: 0x00060B59
	public void AddWave(Vector3 _Position, float _Amplitude, float _Frequency = 0.04f, float _Speed = 2f)
	{
		this.CurrentWaves.Add(new RiverWaves.WaveContainer(_Position, _Amplitude, _Frequency, _Speed));
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x00062970 File Offset: 0x00060B70
	private void Update()
	{
		for (int i = this.CurrentWaves.Count - 1; i >= 0; i--)
		{
			RiverWaves.WaveContainer waveContainer = this.CurrentWaves[i];
			waveContainer.Timer += Time.deltaTime;
			waveContainer.ScaledDistance += Time.deltaTime * 10f;
			waveContainer.Amplitude = Mathf.Lerp(waveContainer.Amplitude, 0f, waveContainer.ScaledDistance / 3000f * waveContainer.Speed);
			waveContainer.Frequency = Mathf.Lerp(waveContainer.Frequency, 0f, waveContainer.ScaledDistance / 3000f * waveContainer.Speed);
			if ((double)waveContainer.Amplitude < 0.01)
			{
				this.CurrentWaves.Remove(waveContainer);
			}
		}
		for (int j = 0; j < this.StartingVertPositions.Length; j++)
		{
			Vector3 vector = this.StartingVertPositions[j];
			Vector3 vector2 = base.transform.TransformPoint(this.StartingVertPositions[j]);
			vector.y = Mathf.Sin(vector2.x * 1.2f * this.Turbulance_B + vector2.z * -0.75f * this.Turbulance_A + Time.time * this.Speed * this.Turbulance_A) * this.waveScale;
			vector.y += Mathf.Sin(vector2.x * -1.16f * this.Turbulance_A + vector2.z * 1.24f * this.Turbulance_B + Time.time * this.Speed * this.Turbulance_B) * this.waveScale;
			vector.y += Mathf.Sin(vector2.x + vector2.z) * this.waveScale;
			for (int k = 0; k < this.CurrentWaves.Count; k++)
			{
				RiverWaves.WaveContainer waveContainer2 = this.CurrentWaves[k];
				float num = Mathf.Clamp01(1f - (vector2 - waveContainer2.Center).magnitude / waveContainer2.ScaledDistance);
				float num2 = (vector2.x - waveContainer2.Center.x) * (vector2.x - waveContainer2.Center.x);
				float num3 = (vector2.z - waveContainer2.Center.z) * (vector2.z - waveContainer2.Center.z);
				vector.y += waveContainer2.Amplitude * (Mathf.Sin((num2 + num3) * waveContainer2.Frequency) + Mathf.Sin(waveContainer2.Timer)) * num;
			}
			this.newVertPositions[j] = vector;
		}
		this.WaterMesh.vertices = this.newVertPositions;
		this.WaterMesh.RecalculateNormals();
		if (this.WaterMeshCollider)
		{
			this.WaterMeshCollider.sharedMesh = this.WaterMesh;
		}
	}

	// Token: 0x040010A1 RID: 4257
	public List<RiverWaves.WaveContainer> CurrentWaves = new List<RiverWaves.WaveContainer>();

	// Token: 0x040010A2 RID: 4258
	private Mesh WaterMesh;

	// Token: 0x040010A3 RID: 4259
	private MeshCollider WaterMeshCollider;

	// Token: 0x040010A4 RID: 4260
	[SerializeField]
	private float waveScale;

	// Token: 0x040010A5 RID: 4261
	[SerializeField]
	private float Turbulance_A;

	// Token: 0x040010A6 RID: 4262
	[SerializeField]
	private float Turbulance_B;

	// Token: 0x040010A7 RID: 4263
	[SerializeField]
	private float Speed;

	// Token: 0x040010A8 RID: 4264
	private Vector3[] StartingVertPositions;

	// Token: 0x040010A9 RID: 4265
	private Vector3[] newVertPositions;

	// Token: 0x0200057C RID: 1404
	[Serializable]
	public class WaveContainer
	{
		// Token: 0x06002AE5 RID: 10981 RVA: 0x00105301 File Offset: 0x00103501
		public WaveContainer(Vector3 _Position, float _Amplitude = 2f, float _Frequency = 0.04f, float _Speed = 2f)
		{
			this.Center = _Position;
			this.Amplitude = _Amplitude;
			this.Frequency = _Frequency;
			this.Speed = _Speed;
		}

		// Token: 0x040021FA RID: 8698
		public Vector3 Center;

		// Token: 0x040021FB RID: 8699
		public float Amplitude;

		// Token: 0x040021FC RID: 8700
		public float Speed = 2f;

		// Token: 0x040021FD RID: 8701
		public float Frequency = 0.04f;

		// Token: 0x040021FE RID: 8702
		internal float ScaledDistance;

		// Token: 0x040021FF RID: 8703
		internal float Timer;
	}
}
