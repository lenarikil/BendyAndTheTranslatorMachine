using System;
using UnityEngine;

namespace InControl
{
	// Token: 0x02000337 RID: 823
	public class UnityMouseAxisSource : InputControlSource
	{
		// Token: 0x060023E1 RID: 9185 RVA: 0x000C0982 File Offset: 0x000BEB82
		public UnityMouseAxisSource()
		{
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000C098A File Offset: 0x000BEB8A
		public UnityMouseAxisSource(string axis)
		{
			this.MouseAxisQuery = "mouse " + axis;
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000C09A3 File Offset: 0x000BEBA3
		public float GetValue(InputDevice inputDevice)
		{
			return Input.GetAxisRaw(this.MouseAxisQuery);
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x000C09B0 File Offset: 0x000BEBB0
		public bool GetState(InputDevice inputDevice)
		{
			return Utility.IsNotZero(this.GetValue(inputDevice));
		}

		// Token: 0x04001E42 RID: 7746
		public string MouseAxisQuery;
	}
}
