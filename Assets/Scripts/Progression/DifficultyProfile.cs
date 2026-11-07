using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Difficulty Profile")]
public class DifficultyProfile:ScriptableObject {
 public AnimationCurve curve=new AnimationCurve(new Keyframe(1,8),new Keyframe(10,12),new Keyframe(25,17),new Keyframe(50,24),new Keyframe(100,35),new Keyframe(150,45),new Keyframe(200,55),new Keyframe(250,64),new Keyframe(300,72),new Keyframe(350,79),new Keyframe(400,85));
 public float[] wave={.94f,.96f,.98f,1,1.02f,.94f,1,1.03f,1.05f,1.08f};
 [Header("Stages: 1-30 / 31-100 / 101-200 / 201-300 / 301+")]
 public Vector2[] efficiencyBands={new Vector2(1.95f,1.7f),new Vector2(1.75f,1.5f),new Vector2(1.6f,1.4f),new Vector2(1.5f,1.3f),new Vector2(1.45f,1.25f)};
 [Header("Safety: 1-30 / 31-120 / 121-220 / 221+")]
 public float[] safetyMargins={1.25f,1.18f,1.14f,1.1f};
 [Header("Density: 1-20 / 21-60 / 61-120 / 121-220 / 221+")]
 public Vector2[] densityBands={new Vector2(.2f,.3f),new Vector2(.25f,.35f),new Vector2(.3f,.45f),new Vector2(.35f,.5f),new Vector2(.4f,.55f)};
 [Header("Pressure: 1-20 / 21-60 / 61-120 / 121-170 / 171+")]
 public int[] pressureThresholds={8,7,6,6,5};
 public float Target(int n,float previous){float score=curve.Evaluate(n)*wave[(n-1)%wave.Length];if(n%10==1&&n<=91)score*=.97f;if(n==1)return Mathf.Clamp(score,1,100);return Mathf.Clamp(Mathf.Min(score,previous+(n<=50?2:n<=150?3:4)),1,100);}
 public int Threshold(int n)=>Mathf.Max(4,pressureThresholds[n<=20?0:n<=60?1:n<=120?2:n<=170?3:4]);
 public Vector2 Density(int n)=>densityBands[n<=20?0:n<=60?1:n<=120?2:n<=220?3:4];
 public float Efficiency(int n){int band=n<=30?0:n<=100?1:n<=200?2:n<=300?3:4;float t=n<=30?(n-1)/29f:n<=100?(n-31)/69f:n<=200?(n-101)/99f:n<=300?(n-201)/99f:(n-301)/99f;return Mathf.Lerp(efficiencyBands[band].x,efficiencyBands[band].y,t);}
 public float Safety(int n)=>safetyMargins[n<=30?0:n<=120?1:n<=220?2:3];
 public void ValidateConfig(){if(curve==null||curve.length==0||wave==null||wave.Length!=10||efficiencyBands==null||efficiencyBands.Length!=5||safetyMargins==null||safetyMargins.Length!=4||densityBands==null||densityBands.Length!=5||pressureThresholds==null||pressureThresholds.Length!=5)throw new System.InvalidOperationException("Invalid balance stage array lengths");foreach(var w in wave)if(float.IsNaN(w)||float.IsInfinity(w)||w<=0)throw new System.InvalidOperationException("Invalid cycle wave");foreach(var b in efficiencyBands)if(b.x<1||b.y<1)throw new System.InvalidOperationException("Efficiency must be >= 1");foreach(var s in safetyMargins)if(s<1)throw new System.InvalidOperationException("Safety margin must be >= 1");foreach(var b in densityBands)if(b.x<.1f||b.y>.6f||b.x>b.y)throw new System.InvalidOperationException("Invalid density band (normal maximum .60)");}
}
}
