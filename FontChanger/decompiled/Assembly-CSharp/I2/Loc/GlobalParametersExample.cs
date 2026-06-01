using System;

namespace I2.Loc
{
	// Token: 0x02000484 RID: 1156
	public class GlobalParametersExample : RegisterGlobalParameters
	{
		// Token: 0x060025FC RID: 9724 RVA: 0x000EE60C File Offset: 0x000EC80C
		public override string GetParameterValue(string ParamName)
		{
			if (ParamName == "WINNER")
			{
				return "Javier";
			}
			if (ParamName == "NUM PLAYERS")
			{
				return 5.ToString();
			}
			return null;
		}
	}
}
