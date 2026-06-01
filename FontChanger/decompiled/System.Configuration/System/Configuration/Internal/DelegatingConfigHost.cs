using System;
using System.IO;
using System.Security;
using System.Xml;
using Unity;

namespace System.Configuration.Internal
{
	// Token: 0x0200007A RID: 122
	public class DelegatingConfigHost : IInternalConfigHost, IInternalConfigurationBuilderHost
	{
		// Token: 0x060003F8 RID: 1016 RVA: 0x00002050 File Offset: 0x00000250
		protected DelegatingConfigHost()
		{
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0000B182 File Offset: 0x00009382
		// (set) Token: 0x060003FA RID: 1018 RVA: 0x0000B18A File Offset: 0x0000938A
		protected IInternalConfigHost Host
		{
			get
			{
				return this.host;
			}
			set
			{
				this.host = value;
			}
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x0000B193 File Offset: 0x00009393
		public virtual object CreateConfigurationContext(string configPath, string locationSubPath)
		{
			return this.host.CreateConfigurationContext(configPath, locationSubPath);
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000B1A2 File Offset: 0x000093A2
		public virtual object CreateDeprecatedConfigContext(string configPath)
		{
			return this.host.CreateDeprecatedConfigContext(configPath);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000B1B0 File Offset: 0x000093B0
		public virtual string DecryptSection(string encryptedXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection)
		{
			return this.host.DecryptSection(encryptedXml, protectionProvider, protectedConfigSection);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000B1C0 File Offset: 0x000093C0
		public virtual void DeleteStream(string streamName)
		{
			this.host.DeleteStream(streamName);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000B1CE File Offset: 0x000093CE
		public virtual string EncryptSection(string clearTextXml, ProtectedConfigurationProvider protectionProvider, ProtectedConfigurationSection protectedConfigSection)
		{
			return this.host.EncryptSection(clearTextXml, protectionProvider, protectedConfigSection);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000B1DE File Offset: 0x000093DE
		public virtual string GetConfigPathFromLocationSubPath(string configPath, string locationSubPath)
		{
			return this.host.GetConfigPathFromLocationSubPath(configPath, locationSubPath);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000B1ED File Offset: 0x000093ED
		public virtual Type GetConfigType(string typeName, bool throwOnError)
		{
			return this.host.GetConfigType(typeName, throwOnError);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000B1FC File Offset: 0x000093FC
		public virtual string GetConfigTypeName(Type t)
		{
			return this.host.GetConfigTypeName(t);
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x0000B20A File Offset: 0x0000940A
		public virtual void GetRestrictedPermissions(IInternalConfigRecord configRecord, out PermissionSet permissionSet, out bool isHostReady)
		{
			this.host.GetRestrictedPermissions(configRecord, out permissionSet, out isHostReady);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x0000B21A File Offset: 0x0000941A
		public virtual string GetStreamName(string configPath)
		{
			return this.host.GetStreamName(configPath);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x0000B228 File Offset: 0x00009428
		public virtual string GetStreamNameForConfigSource(string streamName, string configSource)
		{
			return this.host.GetStreamNameForConfigSource(streamName, configSource);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x0000B237 File Offset: 0x00009437
		public virtual object GetStreamVersion(string streamName)
		{
			return this.host.GetStreamVersion(streamName);
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000B245 File Offset: 0x00009445
		public virtual IDisposable Impersonate()
		{
			return this.host.Impersonate();
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000B252 File Offset: 0x00009452
		public virtual void Init(IInternalConfigRoot configRoot, params object[] hostInitParams)
		{
			this.host.Init(configRoot, hostInitParams);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x0000B261 File Offset: 0x00009461
		public virtual void InitForConfiguration(ref string locationSubPath, out string configPath, out string locationConfigPath, IInternalConfigRoot configRoot, params object[] hostInitConfigurationParams)
		{
			this.host.InitForConfiguration(ref locationSubPath, out configPath, out locationConfigPath, configRoot, hostInitConfigurationParams);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x0000B275 File Offset: 0x00009475
		public virtual bool IsAboveApplication(string configPath)
		{
			return this.host.IsAboveApplication(configPath);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x0000B283 File Offset: 0x00009483
		public virtual bool IsConfigRecordRequired(string configPath)
		{
			return this.host.IsConfigRecordRequired(configPath);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0000B291 File Offset: 0x00009491
		public virtual bool IsDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition)
		{
			return this.host.IsDefinitionAllowed(configPath, allowDefinition, allowExeDefinition);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x0000B2A1 File Offset: 0x000094A1
		public virtual bool IsInitDelayed(IInternalConfigRecord configRecord)
		{
			return this.host.IsInitDelayed(configRecord);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x0000B2AF File Offset: 0x000094AF
		public virtual bool IsFile(string streamName)
		{
			return this.host.IsFile(streamName);
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x0000B2BD File Offset: 0x000094BD
		public virtual bool IsFullTrustSectionWithoutAptcaAllowed(IInternalConfigRecord configRecord)
		{
			return this.host.IsFullTrustSectionWithoutAptcaAllowed(configRecord);
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000B2CB File Offset: 0x000094CB
		public virtual bool IsLocationApplicable(string configPath)
		{
			return this.host.IsLocationApplicable(configPath);
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x0000B2D9 File Offset: 0x000094D9
		public virtual bool IsRemote
		{
			get
			{
				return this.host.IsRemote;
			}
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000B2E6 File Offset: 0x000094E6
		public virtual bool IsSecondaryRoot(string configPath)
		{
			return this.host.IsSecondaryRoot(configPath);
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000B2F4 File Offset: 0x000094F4
		public virtual bool IsTrustedConfigPath(string configPath)
		{
			return this.host.IsTrustedConfigPath(configPath);
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x0000B302 File Offset: 0x00009502
		public virtual Stream OpenStreamForRead(string streamName)
		{
			return this.host.OpenStreamForRead(streamName);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000B310 File Offset: 0x00009510
		public virtual Stream OpenStreamForRead(string streamName, bool assertPermissions)
		{
			return this.host.OpenStreamForRead(streamName, assertPermissions);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000B31F File Offset: 0x0000951F
		public virtual Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext)
		{
			return this.host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext);
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000B32F File Offset: 0x0000952F
		public virtual Stream OpenStreamForWrite(string streamName, string templateStreamName, ref object writeContext, bool assertPermissions)
		{
			return this.host.OpenStreamForWrite(streamName, templateStreamName, ref writeContext, assertPermissions);
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000B341 File Offset: 0x00009541
		public virtual bool PrefetchAll(string configPath, string streamName)
		{
			return this.host.PrefetchAll(configPath, streamName);
		}

		// Token: 0x06000419 RID: 1049 RVA: 0x0000B350 File Offset: 0x00009550
		public virtual bool PrefetchSection(string sectionGroupName, string sectionName)
		{
			return this.host.PrefetchSection(sectionGroupName, sectionName);
		}

		// Token: 0x0600041A RID: 1050 RVA: 0x0000B35F File Offset: 0x0000955F
		public virtual void RequireCompleteInit(IInternalConfigRecord configRecord)
		{
			this.host.RequireCompleteInit(configRecord);
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000B36D File Offset: 0x0000956D
		public virtual object StartMonitoringStreamForChanges(string streamName, StreamChangeCallback callback)
		{
			return this.host.StartMonitoringStreamForChanges(streamName, callback);
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000B37C File Offset: 0x0000957C
		public virtual void StopMonitoringStreamForChanges(string streamName, StreamChangeCallback callback)
		{
			this.host.StopMonitoringStreamForChanges(streamName, callback);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x0000B38B File Offset: 0x0000958B
		public virtual void VerifyDefinitionAllowed(string configPath, ConfigurationAllowDefinition allowDefinition, ConfigurationAllowExeDefinition allowExeDefinition, IConfigErrorInfo errorInfo)
		{
			this.host.VerifyDefinitionAllowed(configPath, allowDefinition, allowExeDefinition, errorInfo);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000B39D File Offset: 0x0000959D
		public virtual void WriteCompleted(string streamName, bool success, object writeContext)
		{
			this.host.WriteCompleted(streamName, success, writeContext);
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000B3AD File Offset: 0x000095AD
		public virtual void WriteCompleted(string streamName, bool success, object writeContext, bool assertPermissions)
		{
			this.host.WriteCompleted(streamName, success, writeContext, assertPermissions);
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x0000B3BF File Offset: 0x000095BF
		public virtual bool SupportsChangeNotifications
		{
			get
			{
				return this.host.SupportsChangeNotifications;
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x06000421 RID: 1057 RVA: 0x0000B3CC File Offset: 0x000095CC
		public virtual bool SupportsLocation
		{
			get
			{
				return this.host.SupportsLocation;
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x0000B3D9 File Offset: 0x000095D9
		public virtual bool SupportsPath
		{
			get
			{
				return this.host.SupportsPath;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000423 RID: 1059 RVA: 0x0000B3E6 File Offset: 0x000095E6
		public virtual bool SupportsRefresh
		{
			get
			{
				return this.host.SupportsRefresh;
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00003527 File Offset: 0x00001727
		protected IInternalConfigurationBuilderHost ConfigBuilderHost
		{
			get
			{
				ThrowStub.ThrowNotSupportedException();
				return null;
			}
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x00003527 File Offset: 0x00001727
		public virtual ConfigurationSection ProcessConfigurationSection(ConfigurationSection configSection, ConfigurationBuilder builder)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x00003527 File Offset: 0x00001727
		public virtual XmlNode ProcessRawXml(XmlNode rawXml, ConfigurationBuilder builder)
		{
			ThrowStub.ThrowNotSupportedException();
			return null;
		}

		// Token: 0x04000166 RID: 358
		private IInternalConfigHost host;
	}
}
