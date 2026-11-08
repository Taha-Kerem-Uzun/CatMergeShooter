using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
namespace CatMerge {
public partial class CozyFrontEnd:MonoBehaviour {
 public LevelManager levels;public CozyMenuArt art;public bool Initialized {get;private set;}public Button PlayButton {get;private set;}public Button LevelsButton {get;private set;}public Button SettingsButton {get;private set;}public Button SoundButton {get;private set;}public Button MusicButton {get;private set;}public Button CloseSettingsButton {get;private set;}public bool SettingsOpen=>settingsRoot&&settingsRoot.gameObject.activeSelf;
 public Button[] LevelButtons {get;private set;}=new Button[10];public int ChapterPage=>page;Canvas canvas;RectTransform safe,design,cards,settingsRoot;Text trophyLabel,coinLabel,chapterLabel;Image soundImage,musicImage;Text soundText,musicText;int page;
 void Start(){if(!art)art=Resources.Load<CozyMenuArt>("CozyMenuArt");if(!levels){var ui=GetComponent<UIManager>();if(ui)levels=ui.levels;}if(!art||!levels)return;Build();}
 public void Build(){if(Initialized)return;canvas=CozyUI.Canvas(transform,"Cozy Front End",100);var bg=CozyUI.Image(canvas.transform,"Main Menu Background",(CozyHubArt.Live?CozyHubArt.Live.background:art.background),new Rect());CozyUI.Cover(bg);var veil=CozyUI.Image(canvas.transform,"Soft environment tint",null,new Rect());CozyUI.Stretch(veil.rectTransform);veil.color=new Color(1,1,1,0);
 safe=CozyUI.Rect(canvas.transform,"Safe Area");CozyUI.Stretch(safe);design=CozyUI.Rect(safe,"Design 720x1280");design.anchorMin=design.anchorMax=new Vector2(.5f,.5f);design.sizeDelta=new Vector2(720,1280);
 TopHUD();bool menu=SceneManager.GetActiveScene().name=="MainMenu";
 page=Mathf.Clamp((CampaignProgress.State.highestUnlocked-1)/6,0,(levels.Count-1)/6);BuildHub();
 BuildSettings();BuildCatHome();if(!Object.FindAnyObjectByType<EventSystem>())new GameObject("UI EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));Initialized=true;Fit();}
 void TopHUD(){var root=CozyUI.Rect(design,"Top HUD");CozyUI.Stretch(root);Paint(root,"Trophy Counter","Tab",new Rect(45,25,290,64));Paint(root,"Coin Counter","Tab",new Rect(385,25,290,64));CozyUI.Image(root,"Trophy Icon",HubSprite("Trophy",art.trophy),new Rect(65,31,65,52));trophyLabel=CozyUI.Text(root,"Total Trophies","",new Rect(135,26,180,62),30,true);CozyUI.Image(root,"Coin Icon",HubSprite("Coins",art.coin),new Rect(405,30,60,54));coinLabel=CozyUI.Text(root,"Coins","",new Rect(470,26,180,62),30,true);}
 public void Play(){GameManager.SelectedLevel=Mathf.Clamp(CampaignProgress.State.highestUnlocked-1,0,levels.Count-1);CozySceneTransition.Load("Game");}
 public CozyScrollPath PathView {get;private set;}public void ResetLevelButtons(int count){LevelButtons=new Button[count];}public void ClearLevelButtons(){System.Array.Clear(LevelButtons,0,LevelButtons.Length);}public void SetLevelButton(int index,Button button){if(index>=0&&index<LevelButtons.Length)LevelButtons[index]=button;}
 public void ChangePage(int delta){page=Mathf.Clamp(page+delta,0,(levels.Count-1)/6);if(PathView)PathView.Focus(page*6);else ShowHub(0);}
 Image soundStatus,musicStatus;Text soundState,musicState;
 void BuildSettings(){
 settingsRoot=CozyUI.Rect(design,"Settings Panel");CozyUI.Stretch(settingsRoot);
 var dim=CozyUI.Image(settingsRoot,"Modal Blocker",null,new Rect(0,0,720,1280));dim.color=new Color(.23f,.12f,.21f,.48f);dim.raycastTarget=true;
 var card=CozyUI.Image(settingsRoot,"Settings Card",HubSprite("SettingsPanel"),new Rect(65,245,590,800));card.preserveAspect=false;
 CozyUI.Text(settingsRoot,"Title","AYARLAR",new Rect(135,410,450,65),43,true);
 CozyUI.Text(settingsRoot,"Settings Hint","Kendi huzurlu köşen",new Rect(130,475,460,30),22);
 SoundButton=SettingsRow("Sound Toggle",515,ToggleSound);soundImage=CozyUI.Image(SoundButton.transform,"Sound Icon",art.soundOn,new Rect(18,8,65,65));soundText=CozyUI.Text(SoundButton.transform,"Sound Label","SES EFEKTLERİ",new Rect(90,0,210,82),27,true);
 soundStatus=CozyUI.Panel(SoundButton.transform,"Sound Status",new Rect(320,12,115,57),Color.white);soundState=CozyUI.Text(SoundButton.transform,"Sound State","",new Rect(320,12,115,57),22,true);
 MusicButton=SettingsRow("Music Toggle",610,ToggleMusic);musicImage=CozyUI.Image(MusicButton.transform,"Music Icon",art.soundOn,new Rect(18,8,65,65));musicText=CozyUI.Text(MusicButton.transform,"Music Label","MÜZİK",new Rect(90,0,210,82),28,true);
 musicStatus=CozyUI.Panel(MusicButton.transform,"Music Status",new Rect(320,12,115,57),Color.white);musicState=CozyUI.Text(MusicButton.transform,"Music State","",new Rect(320,12,115,57),22,true);
 CozyUI.Button(settingsRoot,"Home",art.home,new Rect(150,915,80,65),()=>{if(SceneManager.GetActiveScene().name=="MainMenu"){CloseSettings();ShowHub(0);}else CozySceneTransition.Load("MainMenu");});

 CloseSettingsButton=PaintedButton(settingsRoot,"KAPAT","Play",new Rect(300,915,285,65),CloseSettings);
 BuildLanguageChoices();PaintedButton(settingsRoot,"GİZLİLİK SEÇENEKLERİ","Tab",new Rect(190,1000,350,40),()=>CozyAds.Live.Privacy()).GetComponentInChildren<Text>().fontSize=17;RefreshSettings();settingsRoot.gameObject.SetActive(false);
 }
 public Button[] LanguageButtons{get;private set;}=new Button[CozyLocalization.Codes.Length];public ScrollRect LanguageScroll{get;private set;}public Button LanguageMenuButton{get;private set;}RectTransform languageRoot;Text selectedLanguage;
 void BuildLanguageChoices(){CozyUI.Text(settingsRoot,"Language Title","DİL",new Rect(135,710,450,38),26,true);LanguageMenuButton=PaintedButton(settingsRoot,"","Tab",new Rect(125,775,470,90),OpenLanguageMenu);selectedLanguage=CozyUI.Text(LanguageMenuButton.transform,"Selected Language","",new Rect(15,0,440,90),29,true);
 languageRoot=CozyUI.Rect(settingsRoot,"Language Picker");CozyUI.Stretch(languageRoot);var shade=CozyUI.Image(languageRoot,"Language Blocker",null,new Rect(0,0,720,1280));shade.color=new Color(.23f,.12f,.21f,.6f);shade.raycastTarget=true;var card=CozyUI.Image(languageRoot,"Language Card",HubSprite("SettingsPanel"),new Rect(65,245,590,800));card.preserveAspect=false;CozyUI.Text(languageRoot,"Language Picker Title","DİL",new Rect(135,410,450,65),38,true);
 var viewport=CozyUI.Rect(languageRoot,"Language Viewport");CozyUI.Place(viewport,new Rect(115,500,490,390));var hit=viewport.gameObject.AddComponent<Image>();hit.color=Color.clear;hit.raycastTarget=true;viewport.gameObject.AddComponent<RectMask2D>();LanguageScroll=viewport.gameObject.AddComponent<ScrollRect>();LanguageScroll.horizontal=false;LanguageScroll.vertical=true;LanguageScroll.movementType=ScrollRect.MovementType.Clamped;LanguageScroll.scrollSensitivity=50;LanguageScroll.viewport=viewport;
 var content=CozyUI.Rect(viewport,"All Languages");content.anchorMin=new Vector2(0,1);content.anchorMax=new Vector2(1,1);content.pivot=new Vector2(.5f,1);content.sizeDelta=new Vector2(0,CozyLocalization.Codes.Length*64);LanguageScroll.content=content;
 for(int i=0;i<CozyLocalization.Codes.Length;i++){string code=CozyLocalization.Codes[i];var b=PaintedButton(content,CozyLocalization.Names[i],"Tab",new Rect(5,i*64,480,58),()=>{if(LanguageScroll.velocity.magnitude>180)return;CozyLocalization.SetLanguage(code);RefreshLanguageChoices();});b.name="Language "+code;b.GetComponentInChildren<Text>().GetComponent<CozyLocalizedText>().SetNative(code);LanguageButtons[i]=b;}
 PaintedButton(languageRoot,"KAPAT","Play",new Rect(210,925,300,65),()=>{languageRoot.gameObject.SetActive(false);EventSystem.current.SetSelectedGameObject(LanguageMenuButton.gameObject);});languageRoot.gameObject.SetActive(false);RefreshLanguageChoices();}
 public void OpenLanguageMenu(){languageRoot.gameObject.SetActive(true);LanguageScroll.StopMovement();int index=System.Array.IndexOf(CozyLocalization.Codes,CozyLocalization.Current);LanguageScroll.content.anchoredPosition=new Vector2(0,Mathf.Clamp(index*64-150,0,LanguageScroll.content.rect.height-390));EventSystem.current.SetSelectedGameObject(LanguageButtons[index].gameObject);}
 void RefreshLanguageChoices(){int selectedIndex=System.Array.IndexOf(CozyLocalization.Codes,CozyLocalization.Current);if(selectedLanguage){selectedLanguage.SetLocalized(CozyLocalization.Names[selectedIndex]);selectedLanguage.GetComponent<CozyLocalizedText>().SetNative(CozyLocalization.Current);}for(int i=0;i<LanguageButtons.Length;i++){var b=LanguageButtons[i];if(!b)continue;bool selected=selectedIndex==i;b.GetComponent<Image>().color=Color.white;var colors=b.colors;colors.normalColor=selected?new Color(.73f,.94f,.79f):Color.white;colors.fadeDuration=0;colors.selectedColor=colors.normalColor;colors.highlightedColor=new Color(1,.94f,.9f);b.colors=colors;}}
 Button SettingsRow(string name,float y,UnityEngine.Events.UnityAction action){var b=CozyUI.Button(settingsRoot,name,HubSprite("Tab"),new Rect(115,y,490,82),action);var im=b.GetComponent<Image>();im.type=Image.Type.Sliced;im.preserveAspect=false;im.pixelsPerUnitMultiplier=im.sprite.rect.height/82;return b;}
 public void OpenSettings(){settingsRoot.gameObject.SetActive(true);RefreshSettings();RefreshLanguageChoices();EventSystem.current.SetSelectedGameObject(SoundButton.gameObject);}
 public void CloseSettings(){settingsRoot.gameObject.SetActive(false);if(SettingsButton)EventSystem.current.SetSelectedGameObject(SettingsButton.gameObject);}
 public void ToggleSound(){CampaignProgress.SetAudioSettings(!CampaignProgress.State.soundEnabled,CampaignProgress.State.musicEnabled);RefreshSettings();}
 public void ToggleMusic(){CampaignProgress.SetAudioSettings(CampaignProgress.State.soundEnabled,!CampaignProgress.State.musicEnabled);RefreshSettings();}
 void RefreshSettings(){var state=CampaignProgress.State;soundImage.sprite=state.soundEnabled?art.soundOn:art.soundOff;musicImage.sprite=state.musicEnabled?art.soundOn:art.soundOff;soundState.SetLocalized(state.soundEnabled?"AÇIK":"KAPALI");musicState.SetLocalized(state.musicEnabled?"AÇIK":"KAPALI");soundStatus.color=state.soundEnabled?new Color(.72f,.9f,.78f):new Color(1,.74f,.79f);musicStatus.color=state.musicEnabled?new Color(.72f,.9f,.78f):new Color(1,.74f,.79f);}
 void Fit(){var r=Screen.safeArea;safe.anchorMin=new Vector2(r.xMin/Screen.width,r.yMin/Screen.height);safe.anchorMax=new Vector2(r.xMax/Screen.width,r.yMax/Screen.height);safe.offsetMin=safe.offsetMax=Vector2.zero;design.localScale=Vector3.one*Mathf.Min(safe.rect.width/720,safe.rect.height/1280);}
 void Update(){if(!Initialized)return;Fit();trophyLabel.SetLocalized(CampaignProgress.State.totalTrophies.ToString());coinLabel.SetLocalized(CampaignProgress.State.coins.ToString());}
 void OnDestroy(){if(canvas)Destroy(canvas.gameObject);}
}
}

