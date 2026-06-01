using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000333 RID: 819
	public class UnityGyroAxisSource : InputControlSource
	{
		// Token: 0x060023CD RID: 9165 RVA: 0x000C076A File Offset: 0x000BE96A
		public UnityGyroAxisSource()
		{
			UnityGyroAxisSource.Calibrate();
		}

		// Token: 0x060023CE RID: 9166 RVA: 0x000C0777 File Offset: 0x000BE977
		public UnityGyroAxisSource(UnityGyroAxisSource.GyroAxis axis)
		{
			this.Axis = (int)axis;
			UnityGyroAxisSource.Calibrate();
		}

		// Token: 0x060023CF RID: 9167 RVA: 0x000C078C File Offset: 0x000BE98C
		public float GetValue(InputDevice inputDevice)
		{
			return UnityGyroAxisSource.GetAxis()[this.Axis];
		}

		// Token: 0x060023D0 RID: 9168 RVA: 0x000C07AC File Offset: 0x000BE9AC
		public bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x060023D1 RID: 9169 RVA: 0x000C07BA File Offset: 0x000BE9BA
		private static Quaternion GetAttitude()
		{
			return Quaternion.Inverse(UnityGyroAxisSource.zeroAttitude) * Input.gyro.attitude;
		}

		// Token: 0x060023D2 RID: 9170 RVA: 0x000C07D8 File Offset: 0x000BE9D8
		private static Vector3 GetAxis()
		{
			Vector3 vector = UnityGyroAxisSource.GetAttitude() * Vector3.forward;
			float num = UnityGyroAxisSource.ApplyDeadZone(Mathf.Clamp(vector.x, -1f, 1f));
			float num2 = UnityGyroAxisSource.ApplyDeadZone(Mathf.Clamp(vector.y, -1f, 1f));
			return new Vector3(num, num2);
		}

		// Token: 0x060023D3 RID: 9171 RVA: 0x000C0830 File Offset: 0x000BEA30
		private static float ApplyDeadZone(float value)
		{
			return Mathf.InverseLerp(0.05f, 1f, Utility.Abs(value)) * Mathf.Sign(value);
		}

		// Token: 0x060023D4 RID: 9172 RVA: 0x000C084E File Offset: 0x000BEA4E
		public static void Calibrate()
		{
			UnityGyroAxisSource.zeroAttitude = Input.gyro.attitude;
		}

		// Token: 0x04001E3C RID: 7740
		private static Quaternion zeroAttitude;

		// Token: 0x04001E3D RID: 7741
		public int Axis;

		// Token: 0x02000622 RID: 1570
		public enum GyroAxis
		{
			// Token: 0x0400318C RID: 12684
			X,
			// Token: 0x0400318D RID: 12685
			Y
		}
	}
}
