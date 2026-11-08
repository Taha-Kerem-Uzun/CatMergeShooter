using System;
using CatMerge;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
public class CozyCommerceBuildGuard:IPreprocessBuildWithReport {
 public int callbackOrder=>-100;
 public void OnPreprocessBuild(BuildReport report){var settings=CozyCommerceSettings.Load();if(report.summary.platform!=UnityEditor.BuildTarget.Android)return;if(EditorUserBuildSettings.buildAppBundle&&settings.testAds)throw new BuildFailedException("Mağazaya gönderilecek AAB için gerçek AdMob uygulama/reklam kimliklerini ve gizlilik formunu yapılandırıp testAds=false yapın.");if(settings.enableLiveStore&&(!Uri.TryCreate(settings.receiptValidationUrl,UriKind.Absolute,out var endpoint)||endpoint.Scheme!="https"))throw new BuildFailedException("Gerçek satın alma için HTTPS makbuz doğrulama sunucusu gerekli.");}
}
