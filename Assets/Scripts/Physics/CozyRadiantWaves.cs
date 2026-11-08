using UnityEngine;
namespace CatMerge {
// Bounded, staggered celebration geometry; visual only, no physics or gameplay RNG.
public sealed class CozyRadiantWaves:MonoBehaviour {
 const int Capacity=6,Segments=40;
 sealed class Wave {public LineRenderer inner,outer,beamA,beamB;public Vector2 origin;public float age;public int tier,style;public bool active;}
 readonly Wave[] waves=new Wave[Capacity];Material material;int cursor,sequence;
 public int CapacityCount=>Capacity;
 public int ActiveCount{get{int count=0;foreach(var w in waves)if(w!=null&&w.active)count++;return count;}}
 void Awake(){material=new Material(Shader.Find("Sprites/Default"));for(int i=0;i<Capacity;i++)waves[i]=new Wave{inner=Line("Cream halo",Segments+1),outer=Line("Rose echo",Segments+1),beamA=Line("Honey ribbon",3),beamB=Line("Rose ribbon",3)};}
 LineRenderer Line(string label,int points){var go=new GameObject(label);go.transform.SetParent(transform,false);var line=go.AddComponent<LineRenderer>();line.sharedMaterial=material;line.positionCount=points;line.useWorldSpace=true;line.sortingLayerName="Effects";line.sortingOrder=7;line.numCapVertices=4;line.enabled=false;return line;}
 public void Play(Vector2 center,int combo){var w=waves[cursor++%Capacity];w.style=sequence++%5;w.origin=center;w.tier=Mathf.Clamp(combo,1,5);w.age=0;w.active=true;}
 static void Tint(LineRenderer line,Color color,float alpha,float width){color.a=alpha;line.startColor=line.endColor=color;line.startWidth=line.endWidth=width;line.enabled=alpha>.005f;}
 void Ring(LineRenderer line,Wave w,float delay,Color color,float strength){float t=(w.age-delay)/.85f;if(t<0||t>1){line.enabled=false;return;}float radius=Mathf.Lerp(.18f,1.35f+w.tier*.43f,1-Mathf.Pow(1-t,3));Tint(line,color,strength*(1-t)*(1-t),Mathf.Lerp(.13f,.025f,t));for(int i=0;i<=Segments;i++){float a=i*Mathf.PI*2/Segments;Vector2 shape;
 switch(w.style){
 case 1:float petals=1+.25f*Mathf.Cos(a*5);shape=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*petals;break;
 case 2:shape=new Vector2(16*Mathf.Pow(Mathf.Sin(a),3),13*Mathf.Cos(a)-5*Mathf.Cos(2*a)-2*Mathf.Cos(3*a)-Mathf.Cos(4*a))/17f;break;
 case 3:float twist=a+t*5;shape=new Vector2(Mathf.Cos(twist),Mathf.Sin(twist))*(.2f+.8f*i/Segments);break;
 case 4:float star=i%8<4?1f:.55f;shape=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*star;break;
 default:shape=new Vector2(Mathf.Cos(a),Mathf.Sin(a));break;
 }
 line.SetPosition(i,w.origin+shape*radius);}}
 void Beam(LineRenderer line,Wave w,float delay,float slope,Color color){float t=(w.age-delay)/.52f;if((w.tier<3||w.style==2||w.style==3)||t<0||t>1){line.enabled=false;return;}float half=Mathf.Lerp(.1f,6f,1-Mathf.Pow(1-t,3));Vector2 axis=new Vector2(1,slope).normalized;line.SetPosition(0,w.origin-axis*half);line.SetPosition(1,w.origin);line.SetPosition(2,w.origin+axis*half);Tint(line,color,Mathf.Sin(t*Mathf.PI)*.32f,Mathf.Lerp(.2f,.025f,t));}
 void Update(){foreach(var w in waves){if(!w.active)continue;w.age+=Time.deltaTime;Ring(w.inner,w,0,new Color(1,.92f,.65f),.85f);Ring(w.outer,w,.14f,new Color(1,.6f,.8f),.65f);Beam(w.beamA,w,.06f,.12f,new Color(1,.85f,.5f));Beam(w.beamB,w,.15f,-.18f,new Color(1,.68f,.84f));if(w.age>1.05f){w.active=false;w.inner.enabled=w.outer.enabled=w.beamA.enabled=w.beamB.enabled=false;}}}
 void OnDestroy(){if(material)Destroy(material);}
}
}
