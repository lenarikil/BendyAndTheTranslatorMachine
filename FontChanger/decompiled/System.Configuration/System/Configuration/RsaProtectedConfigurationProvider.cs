using System;
using System.Collections.Specialized;
using System.IO;
using System.Security.Cryptography;
using System.Security.Cryptography.Xml;
using System.Xml;
using Unity;

namespace System.Configuration
{
	// Token: 0x02000065 RID: 101
	public sealed class RsaProtectedConfigurationProvider : ProtectedConfigurationProvider
	{
		// Token: 0x0600033E RID: 830 RVA: 0x00008FA0 File Offset: 0x000071A0
		private RSACryptoServiceProvider GetProvider()
		{
			if (this.rsa == null)
			{
				CspParameters cspParameters = new CspParameters();
				cspParameters.ProviderName = this.cspProviderName;
				cspParameters.KeyContainerName = this.keyContainerName;
				if (this.useMachineContainer)
				{
					cspParameters.Flags |= CspProviderFlags.UseMachineKeyStore;
				}
				this.rsa = new RSACryptoServiceProvider(cspParameters);
			}
			return this.rsa;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x00008FFB File Offset: 0x000071FB
		[MonoTODO]
		public override XmlNode Decrypt(XmlNode encryptedNode)
		{
			ConfigurationXmlDocument configurationXmlDocument = new ConfigurationXmlDocument();
			configurationXmlDocument.Load(new StringReader(encryptedNode.OuterXml));
			EncryptedXml encryptedXml = new EncryptedXml(configurationXmlDocument);
			encryptedXml.AddKeyNameMapping("Rsa Key", this.GetProvider());
			encryptedXml.DecryptDocument();
			return configurationXmlDocument.DocumentElement;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00009034 File Offset: 0x00007234
		[MonoTODO]
		public override XmlNode Encrypt(XmlNode node)
		{
			XmlDocument xmlDocument = new ConfigurationXmlDocument();
			xmlDocument.Load(new StringReader(node.OuterXml));
			EncryptedXml encryptedXml = new EncryptedXml(xmlDocument);
			encryptedXml.AddKeyNameMapping("Rsa Key", this.GetProvider());
			return encryptedXml.Encrypt(xmlDocument.DocumentElement, "Rsa Key").GetXml();
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00009084 File Offset: 0x00007284
		[MonoTODO]
		public override void Initialize(string name, NameValueCollection configurationValues)
		{
			base.Initialize(name, configurationValues);
			this.keyContainerName = configurationValues["keyContainerName"];
			this.cspProviderName = configurationValues["cspProviderName"];
			string text = configurationValues["useMachineContainer"];
			if (text != null && text.ToLower() == "true")
			{
				this.useMachineContainer = true;
			}
			text = configurationValues["useOAEP"];
			if (text != null && text.ToLower() == "true")
			{
				this.useOAEP = true;
			}
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0000371B File Offset: 0x0000191B
		[MonoTODO]
		public void AddKey(int keySize, bool exportable)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000371B File Offset: 0x0000191B
		[MonoTODO]
		public void DeleteKey()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000910C File Offset: 0x0000730C
		[MonoTODO]
		public void ExportKey(string xmlFileName, bool includePrivateParameters)
		{
			string text = this.GetProvider().ToXmlString(includePrivateParameters);
			StreamWriter streamWriter = new StreamWriter(new FileStream(xmlFileName, FileMode.OpenOrCreate, FileAccess.Write));
			streamWriter.Write(text);
			streamWriter.Close();
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0000371B File Offset: 0x0000191B
		[MonoTODO]
		public void ImportKey(string xmlFileName, bool exportable)
		{
			throw new NotImplementedException();
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x06000347 RID: 839 RVA: 0x0000913F File Offset: 0x0000733F
		public string CspProviderName
		{
			get
			{
				return this.cspProviderName;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x06000348 RID: 840 RVA: 0x00009147 File Offset: 0x00007347
		public string KeyContainerName
		{
			get
			{
				return this.keyContainerName;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000914F File Offset: 0x0000734F
		public RSAParameters RsaPublicKey
		{
			get
			{
				return this.GetProvider().ExportParameters(false);
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000915D File Offset: 0x0000735D
		public bool UseMachineContainer
		{
			get
			{
				return this.useMachineContainer;
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00009165 File Offset: 0x00007365
		public bool UseOAEP
		{
			get
			{
				return this.useOAEP;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600034C RID: 844 RVA: 0x00009170 File Offset: 0x00007370
		public bool UseFIPS
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return default(bool);
			}
		}

		// Token: 0x0400012F RID: 303
		private string cspProviderName;

		// Token: 0x04000130 RID: 304
		private string keyContainerName;

		// Token: 0x04000131 RID: 305
		private bool useMachineContainer;

		// Token: 0x04000132 RID: 306
		private bool useOAEP;

		// Token: 0x04000133 RID: 307
		private RSACryptoServiceProvider rsa;
	}
}
