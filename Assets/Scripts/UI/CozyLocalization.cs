using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
public static class CozyLocalization {
 public static readonly string[] Codes={"tr","en","zh","es","de","ja","fr","pt","ru","ar","hi","bn","ko","it","id","vi","th","fa","ur","uk","pl","nl","ro","el","cs","hu","sv","da","fi","no","he","ms","fil","sw","ta","te","mr","gu","kn","ml","pa","ne","si","my","am","uz"};
 public static readonly string[] Names={"Türkçe","English","中文","Español","Deutsch","日本語","Français","Português","Русский","العربية","हिन्दी","বাংলা","한국어","Italiano","Bahasa Indonesia","Tiếng Việt","ไทย","فارسی","اردو","Українська","Polski","Nederlands","Română","Ελληνικά","Čeština","Magyar","Svenska","Dansk","Suomi","Norsk","עברית","Bahasa Melayu","Filipino","Kiswahili","தமிழ்","తెలుగు","मराठी","ગુજરાતી","ಕನ್ನಡ","മലയാളം","ਪੰਜਾਬੀ","नेपाली","සිංහල","မြန်မာ","አማርኛ","O‘zbekcha"};
 const string Preference="CatMerge.Language";static string current;static Table table;static Font latin,chinese,japanese;
 public static event Action Changed;
 [Serializable]public class Entry {public string source;public string[] values;[NonSerialized]public Regex pattern;}
 [Serializable]public class Table {public Entry[] entries;}
 static readonly Dictionary<string,Entry> exact=new Dictionary<string,Entry>();static readonly List<Entry> patterns=new List<Entry>();
 public static string Current=>current??(current=Validate(PlayerPrefs.GetString(Preference,SuggestedLanguage(Application.systemLanguage))));
 public static string SuggestedLanguage(SystemLanguage language){switch(language){case SystemLanguage.Turkish:return "tr";case SystemLanguage.Japanese:return "ja";case SystemLanguage.Korean:return "ko";case SystemLanguage.German:return "de";case SystemLanguage.Spanish:return "es";case SystemLanguage.French:return "fr";case SystemLanguage.Portuguese:return "pt";case SystemLanguage.Russian:return "ru";case SystemLanguage.Italian:return "it";case SystemLanguage.Chinese:case SystemLanguage.ChineseSimplified:case SystemLanguage.ChineseTraditional:return "zh";default:return "en";}}
 public static string Validate(string code)=>Array.IndexOf(Codes,code)>=0?code:"tr";
 public static CultureInfo Culture=>CultureInfo.GetCultureInfo(Current=="zh"?"zh-CN":Current=="ja"?"ja-JP":Current);
 public static void SetLanguage(string code,bool persist=true){code=Validate(code);string previous=Current;if(persist){PlayerPrefs.SetString(Preference,code);PlayerPrefs.Save();}if(previous==code)return;current=code;Changed?.Invoke();}
 public static void ReloadPreference(){current=null;Changed?.Invoke();}
 static void Load(){if(table!=null)return;table=JsonUtility.FromJson<Table>(Resources.Load<TextAsset>("Localization/CozyStrings").text);foreach(var resource in new[]{"Localization/CozyCosmeticStrings","Localization/CozyHomeStrings","Localization/CozyCommerceStrings","Localization/CozyAuditStrings","Localization/CozyEconomyStrings"}){var extra=Resources.Load<TextAsset>(resource);if(extra){var combined=new List<Entry>(table.entries);combined.AddRange(JsonUtility.FromJson<Table>(extra.text).entries);table.entries=combined.ToArray();}}foreach(var e in table.entries){exact[e.source]=e;if(e.source.Contains("{0}")){string pattern=Regex.Escape(e.source);for(int i=0;i<8;i++)pattern=pattern.Replace(Regex.Escape("{"+i+"}"),"([0-9][0-9., \u00a0\u202f]*)");e.pattern=new Regex("\\A"+pattern+"\\z",RegexOptions.Singleline);patterns.Add(e);}}}
 public static string Format(string key,params object[] values)=>string.Format(Culture,T(key),values);
 public static string T(string source){if(string.IsNullOrEmpty(source))return source;Load();int index=Array.IndexOf(Codes,Current);if(exact.TryGetValue(source,out var e))return e.values[index];foreach(var rule in patterns){var match=rule.pattern.Match(source);if(!match.Success)continue;var args=new object[match.Groups.Count-1];for(int i=0;i<args.Length;i++)args[i]=match.Groups[i+1].Value;return string.Format(Culture,rule.values[index],args);}return source;}
 static readonly Dictionary<string,string> FontPaths=new Dictionary<string,string>{{"tr","NotoSans-Regular"},{"zh","NotoSansCJKsc-Regular"},{"ja","NotoSansCJKjp-Regular"},{"ko","NotoSansCJKkr-Regular"},{"ru","NotoSans-Regular"},{"uk","NotoSans-Regular"},{"el","NotoSans-Regular"},{"vi","NotoSans-Regular"},{"ar","NotoSansArabic-Regular"},{"fa","NotoSansArabic-Regular"},{"ur","NotoSansArabic-Regular"},{"he","NotoSansHebrew-Regular"},{"hi","NotoSansDevanagari-Regular"},{"mr","NotoSansDevanagari-Regular"},{"ne","NotoSansDevanagari-Regular"},{"bn","NotoSansBengali-Regular"},{"th","NotoSansThai-Regular"},{"ta","NotoSansTamil-Regular"},{"te","NotoSansTelugu-Regular"},{"gu","NotoSansGujarati-Regular"},{"kn","NotoSansKannada-Regular"},{"ml","NotoSansMalayalam-Regular"},{"pa","NotoSansGurmukhi-Regular"},{"si","NotoSansSinhala-Regular"},{"my","NotoSansMyanmar-Regular"},{"am","NotoSansEthiopic-Regular"}};
 static readonly Dictionary<string,Font> Fonts=new Dictionary<string,Font>();
 public static bool Complex(string code)=>Array.IndexOf(new[]{"ar","fa","ur","he","hi","mr","ne","bn","th","ta","te","gu","kn","ml","pa","si","my"},code)>=0;
 public static bool RTL(string code)=>code=="ar"||code=="fa"||code=="ur"||code=="he";
 public static Font FontFor(string locale=null){locale=locale??Current;string path=FontPaths.TryGetValue(locale,out var value)?value:"FredokaCozy";if(!Fonts.TryGetValue(path,out var font)){font=Resources.Load<Font>("Fonts/"+path);Fonts[path]=font;}return font;}
 public static void Bind(Text text,string source){text.gameObject.AddComponent<CozyLocalizedText>().SetSource(source);}
 public static void SetLocalized(this Text text,string source){var binding=text.GetComponent<CozyLocalizedText>();if(binding)binding.SetSource(source);else text.text=T(source);}
}
}

