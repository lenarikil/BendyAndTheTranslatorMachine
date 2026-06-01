using System;

namespace Steamworks
{
	// Token: 0x0200012C RID: 300
	internal class CallbackIdentities
	{
		// Token: 0x060006AF RID: 1711 RVA: 0x000086D0 File Offset: 0x000068D0
		public static int GetCallbackIdentity(Type callbackStruct)
		{
			object[] customAttributes = callbackStruct.GetCustomAttributes(typeof(CallbackIdentityAttribute), false);
			int num = 0;
			if (num >= customAttributes.Length)
			{
				throw new Exception("Callback number not found for struct " + ((callbackStruct != null) ? callbackStruct.ToString() : null));
			}
			return ((CallbackIdentityAttribute)customAttributes[num]).Identity;
		}
	}
}
