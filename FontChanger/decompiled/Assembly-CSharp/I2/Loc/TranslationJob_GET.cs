using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;

namespace I2.Loc
{
	// Token: 0x02000495 RID: 1173
	public class TranslationJob_GET : TranslationJob_WWW
	{
		// Token: 0x06002668 RID: 9832 RVA: 0x000F4004 File Offset: 0x000F2204
		public TranslationJob_GET(Dictionary<string, TranslationQuery> requests, Action<Dictionary<string, TranslationQuery>, string> OnTranslationReady)
		{
			this._requests = requests;
			this._OnTranslationReady = OnTranslationReady;
			this.mQueries = GoogleTranslation.ConvertTranslationRequest(requests, true);
			this.GetState();
		}

		// Token: 0x06002669 RID: 9833 RVA: 0x000F4030 File Offset: 0x000F2230
		private void ExecuteNextQuery()
		{
			if (this.mQueries.Count == 0)
			{
				this.mJobState = TranslationJob.eJobState.Succeeded;
				return;
			}
			int num = this.mQueries.Count - 1;
			string text = this.mQueries[num];
			this.mQueries.RemoveAt(num);
			string text2 = string.Format("{0}?action=Translate&list={1}", LocalizationManager.GetWebServiceURL(null), text);
			this.www = UnityWebRequest.Get(text2);
			I2Utils.SendWebRequest(this.www);
		}

		// Token: 0x0600266A RID: 9834 RVA: 0x000F40A4 File Offset: 0x000F22A4
		public override TranslationJob.eJobState GetState()
		{
			if (this.www != null && this.www.isDone)
			{
				this.ProcessResult(this.www.downloadHandler.data, this.www.error);
				this.www.Dispose();
				this.www = null;
			}
			if (this.www == null)
			{
				this.ExecuteNextQuery();
			}
			return this.mJobState;
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x000F4110 File Offset: 0x000F2310
		public void ProcessResult(byte[] bytes, string errorMsg)
		{
			if (string.IsNullOrEmpty(errorMsg))
			{
				errorMsg = GoogleTranslation.ParseTranslationResult(Encoding.UTF8.GetString(bytes, 0, bytes.Length), this._requests);
				if (string.IsNullOrEmpty(errorMsg))
				{
					if (this._OnTranslationReady != null)
					{
						this._OnTranslationReady(this._requests, null);
					}
					return;
				}
			}
			this.mJobState = TranslationJob.eJobState.Failed;
			this.mErrorMessage = errorMsg;
		}

		// Token: 0x04001EDF RID: 7903
		private Dictionary<string, TranslationQuery> _requests;

		// Token: 0x04001EE0 RID: 7904
		private Action<Dictionary<string, TranslationQuery>, string> _OnTranslationReady;

		// Token: 0x04001EE1 RID: 7905
		private List<string> mQueries;

		// Token: 0x04001EE2 RID: 7906
		public string mErrorMessage;
	}
}
