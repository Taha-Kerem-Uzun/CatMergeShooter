using UnityEngine;using UnityEngine.UI;
namespace CatMerge {
[RequireComponent(typeof(Text))]public class CozyLocalizedText:MonoBehaviour {
 Text target;string source,nativeLocale;int baseSize;public string Source=>source;
 void Awake(){target=GetComponent<Text>();baseSize=target.fontSize;}
 void OnEnable(){CozyLocalization.Changed+=Refresh;if(source!=null)Refresh();}
 void OnDisable(){CozyLocalization.Changed-=Refresh;}
 public void SetSource(string value){if(source==value&&target.text!=null)return;source=value;Refresh();}
 public void SetNative(string locale){nativeLocale=locale;Refresh();}
 void Refresh(){if(!target)return;target.text=nativeLocale==null?CozyLocalization.T(source):source;target.font=CozyLocalization.FontFor(nativeLocale);target.fontStyle=(nativeLocale??CozyLocalization.Current)=="tr"?FontStyle.Bold:FontStyle.Normal;var shaped=GetComponent<CozyShapedText>();string locale=nativeLocale??CozyLocalization.Current;if(CozyLocalization.Complex(locale)){if(!shaped)shaped=gameObject.AddComponent<CozyShapedText>();shaped.Configure(locale);}else if(shaped)shaped.enabled=false;if(baseSize>0){target.resizeTextForBestFit=true;target.resizeTextMaxSize=baseSize;target.resizeTextMinSize=Mathf.Max(12,Mathf.FloorToInt(baseSize*.72f));}}
}
}

