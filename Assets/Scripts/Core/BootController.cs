using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CatMerge {
public class BootController : MonoBehaviour {
 RectTransform safe, design;

 [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
 static void ConfigureMobile(){
  if(Application.isMobilePlatform){
   Application.targetFrameRate=60;
   QualitySettings.vSyncCount=0;
   if(Screen.height>1920){
    float scale=1920f/Screen.height;
    Screen.SetResolution(Mathf.RoundToInt(Screen.width*scale),1920,true);
   }
  }
 }

 void Start() {
  var canvas = CozyUI.Canvas(transform, "Cat Merge Opening", 100);
  var backdrop = CozyUI.Rect(canvas.transform, "Opening Artwork");
  CozyUI.Stretch(backdrop);
  var image = backdrop.gameObject.AddComponent<RawImage>();
  image.texture = Resources.Load<Texture2D>("CozyTitleScreen");
  image.raycastTarget = false;
  if (image.texture) {
   var cover = backdrop.gameObject.AddComponent<AspectRatioFitter>();
   cover.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
   cover.aspectRatio = image.texture.width / (float)image.texture.height;
  }

  safe = CozyUI.Rect(canvas.transform, "Opening Safe Area");
  design = CozyUI.Rect(safe, "Opening Design");
  design.anchorMin = design.anchorMax = Vector2.one * .5f;
  design.sizeDelta = new Vector2(720, 1280);
  var title = CozyUI.Text(design, "Game Title", "Cat Merge", new Rect(56, 203, 608, 150), 100, true);
  var shadow = title.gameObject.AddComponent<Shadow>();
  shadow.effectColor = new Color(1f, .96f, .84f);
  shadow.effectDistance = new Vector2(0, -3);

  var start = CozyUI.Button(design, "Open Cat Path", null, new Rect(175, 1090, 370, 86), () => CozySceneTransition.Load("MainMenu"));
  start.image.color = new Color(1f, .69f, .77f);
  CozyUI.Text(start.transform, "Play Label", "OYNA", new Rect(0, 0, 370, 86), 36, true);
  if (!FindAnyObjectByType<EventSystem>())
   new GameObject("Opening Event System", typeof(EventSystem), typeof(StandaloneInputModule));
  Fit();
 }

 void Update() => Fit();

 void Fit() {
  if (!safe) return;
  var area = Screen.safeArea;
  safe.anchorMin = new Vector2(area.xMin / Screen.width, area.yMin / Screen.height);
  safe.anchorMax = new Vector2(area.xMax / Screen.width, area.yMax / Screen.height);
  safe.offsetMin = safe.offsetMax = Vector2.zero;
  design.localScale = Vector3.one * Mathf.Min(safe.rect.width / 720f, safe.rect.height / 1280f);
 }
}
}