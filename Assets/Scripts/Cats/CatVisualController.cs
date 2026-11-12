using UnityEngine;
namespace CatMerge {
public enum CatReaction { Idle, Surprised, Squish, Dizzy, Happy, Combo }
[System.Serializable]public class ReactionSpriteFit {public Sprite sprite;public Vector2 bodyCenter=new Vector2(.5f,.45f);public float bodyRadius=.4f;}
// Animates only the SpriteRenderer child; never changes a body or collider transform.
public class CatVisualController:MonoBehaviour {
 CatData data;SpriteRenderer visual;CatReactionBalance config;Vector3 baseScale,basePosition;float spinAngle,spinStart,spinDuration;float idlePhase,nextBlink,blinkUntil;float until,squashUntil,squashStart;Vector2 squashAxis;public CatReaction CurrentReaction {get;private set;}
 public Sprite CurrentSprite=>visual?visual.sprite:null;
 // Elastic pop when a cat is born from a merge: starts small, overshoots a little, settles.
 float popStart=-1;public void PopIn(){popStart=Time.time;}
 float Pop(){if(popStart<0)return 1;float p=(Time.time-popStart)/.45f;if(p>=1){popStart=-1;return 1;}return 1-.6f*Mathf.Exp(-5f*p)*Mathf.Cos(9f*p);}
 public void Configure(CatData cat,SpriteRenderer renderer){data=cat;visual=renderer;config=Resources.Load<CatReactionBalance>("CatReactionBalance");idlePhase=transform.position.x*2.7f+transform.position.y;nextBlink=Time.time+3f+Mathf.Abs(idlePhase)%3;CurrentReaction=CatReaction.Idle;SetSprite(data.Idle);}
 void SetSprite(Sprite sprite){if(!visual||!sprite)return;visual.sprite=sprite;Vector2 center=data.bodyCenterNormalized;float radius=data.bodyRadiusNormalized;if(data.reactionFits!=null)foreach(var fit in data.reactionFits)if(fit!=null&&fit.sprite==sprite){center=fit.bodyCenter;radius=fit.bodyRadius;break;}var bounds=sprite.bounds;float scale=.5f/(Mathf.Max(.01f,data.colliderToVisualBodyRatio)*Mathf.Max(.05f,radius)*bounds.size.x);scale*=config?config.visualSizeMultiplier:1.065f;baseScale=Vector3.one*scale;visual.transform.localScale=baseScale;basePosition=-new Vector3((center.x-.5f)*bounds.size.x,(center.y-.5f)*bounds.size.y)*scale;visual.transform.localPosition=basePosition;}
 float Duration(CatReaction reaction){if(!config)return .25f;switch(reaction){case CatReaction.Squish:return config.squishDuration;case CatReaction.Dizzy:return config.dizzyDuration;case CatReaction.Happy:return config.happyDuration;case CatReaction.Combo:return config.comboDuration;default:return config.surprisedDuration;}}
 public void Play(CatReaction reaction,float duration=-1){if(!data||!visual)return;CurrentReaction=reaction;until=Time.time+(duration<0?Duration(reaction):duration);SetSprite(data.Reaction(reaction));}
 public void Impact(float strength,Vector2 direction){if(!visual||strength<.5f)return;squashStart=Time.time;squashUntil=Time.time+Mathf.Lerp(.22f,.38f,Mathf.Clamp01(strength/22f));squashAxis=direction.sqrMagnitude>.01f?direction.normalized:Vector2.up;
 if(strength>=2f){
  spinStart=Time.time;
  spinDuration=Mathf.Lerp(.24f,.54f,Mathf.InverseLerp(2f,22f,strength));
  spinAngle=(squashAxis.x<0f?-1f:1f)*Mathf.Lerp(9f,54f,Mathf.InverseLerp(2f,22f,strength));
 }if(CurrentReaction==CatReaction.Combo&&Time.time<until)return;if(strength>=(config?config.strongImpact:9))Play(CatReaction.Dizzy);else if(strength>=(config?config.mediumImpact:3))Play(CatReaction.Surprised);}
 void Update(){if(!visual||!data)return;if(CurrentReaction!=CatReaction.Idle&&Time.time>=until){CurrentReaction=CatReaction.Idle;SetSprite(data.Idle);}float spin=spinDuration>0f?Mathf.Clamp01((Time.time-spinStart)/spinDuration):1f;
 var rotation=Quaternion.Euler(0f,0f,spinAngle*Mathf.Sin(spin*Mathf.PI)*(1f-spin*.35f));
 visual.transform.localRotation=rotation;
 visual.transform.localPosition=rotation*basePosition;
 float p=Mathf.InverseLerp(squashStart,squashUntil,Time.time);float amount=Time.time<squashUntil?Mathf.Sin(p*Mathf.PI*2.1f)*Mathf.Exp(-p*1.7f)*Mathf.Max(.15f,config?config.squashStrength:.085f):0;if(CurrentReaction==CatReaction.Idle&&Time.time>=nextBlink){blinkUntil=Time.time+.12f;nextBlink=Time.time+4.1f+Mathf.Abs(idlePhase)%2;}float breathe=.012f*Mathf.Sin(Time.time*2+idlePhase);float blink=Time.time<blinkUntil?.045f:0;float x=Mathf.Abs(squashAxis.x),y=Mathf.Abs(squashAxis.y);visual.transform.localScale=Vector3.Scale(baseScale,new Vector3(1+amount*(y-x)+breathe,1+amount*(x-y)-breathe-blink,1))*Pop();}
}
}
