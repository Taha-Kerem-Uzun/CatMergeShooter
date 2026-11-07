using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace CatMerge {
// Send complex-script IMGUI captions through the same ATG path as the HUD.
public class CozyComboLocaleLayer:MonoBehaviour {
 static CozyComboLocaleLayer current;readonly List<Text> labels=new List<Text>();readonly List<float> until=new List<float>();int frame=-1,used;
 public static void Draw(Rect rect,string value,int size,float alpha){if(Event.current.type!=EventType.Repaint)return;if(!current){var game=Object.FindAnyObjectByType<GameManager>();var canvas=CozyUI.Canvas(game?game.transform:null,"Localized combo captions",160);current=canvas.gameObject.AddComponent<CozyComboLocaleLayer>();}current.Show(rect,value,size,alpha);}
 void Show(Rect rect,string value,int size,float alpha){if(frame!=Time.frameCount){frame=Time.frameCount;used=0;}int index=used++;if(index>=labels.Count){labels.Add(CozyUI.Text(transform,"Localized combo "+index,"",rect,size,true));until.Add(0);}var label=labels[index];label.gameObject.SetActive(true);CozyUI.Place(label.rectTransform,rect);label.fontSize=size;label.SetLocalized(value);label.color=new Color(.36f,.15f,.25f,alpha);until[index]=Time.unscaledTime+.05f;}
 void Update(){for(int i=0;i<labels.Count;i++)if(Time.unscaledTime>until[i])labels[i].gameObject.SetActive(false);}
}
}
