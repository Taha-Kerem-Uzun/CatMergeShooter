using System;
using System.Collections.Generic;
using UnityEngine;
namespace CatMerge {
// Authored contact pairs, never an automatic starting triple. The incoming cat
// bridges a low-level pair into the two higher cats waiting on either side.
public static class CozyComboLayout {
 public static int Tier(int n)=>n<=10?0:n<=60?1:n<=180?2:n<=300?3:4;
 public static int ChainLanes(int n)=>Tier(n)==0?0:Tier(n)==1?1:Tier(n)==2?2:3;
 public static float Spacing(int n)=>Tier(n)<=1?2.8f:Tier(n)==2?2.7f:2.6f;
 public static bool ReadyLane(int n,int lane)=>Tier(n)==1?lane==1:Tier(n)==2?lane!=1:Tier(n)>=3;
 public static void Apply(LevelData level){int n=level.levelNumber,tier=Tier(n);if(tier==0)return;int basis=n<=30?1:n<=120?2:n<=220?3:4;float spacing=Spacing(n),wing=.83f;var cats=new List<PhysicsCatSpawn>();
 for(int lane=0;lane<3;lane++){float x=(lane-1)*spacing;cats.Add(new PhysicsCatSpawn(x,tier==4?.6f:1.4f,basis));cats.Add(new PhysicsCatSpawn(x,tier==4?1.54f:2.34f,basis));cats.Add(new PhysicsCatSpawn(x+wing,tier==4?1.07f:1.87f,basis+1));if(ReadyLane(n,lane))cats.Add(new PhysicsCatSpawn(x-wing,tier==4?1.07f:1.87f,basis+1));}
 if(tier==1){for(int i=0;i<7;i++)cats.Add(new PhysicsCatSpawn(-3.9f+i*1.28f,5.3f,1+i%4));}
 else for(int lane=0;lane<3;lane++){float x=(lane-1)*spacing;cats.Add(new PhysicsCatSpawn(x,tier==4?4.9f:4.7f,basis));cats.Add(new PhysicsCatSpawn(x,tier==4?5.84f:5.64f,basis));if(tier>=3){cats.Add(new PhysicsCatSpawn(x-wing,tier==4?5.37f:5.17f,basis+1));cats.Add(new PhysicsCatSpawn(x+wing,tier==4?5.37f:5.17f,basis+1));}}
 if(tier==4){cats.Add(new PhysicsCatSpawn(0,2.93f,basis-1));cats.Add(new PhysicsCatSpawn(-.59f,3.95f,basis-1));cats.Add(new PhysicsCatSpawn(.59f,3.95f,basis-1));}
 var opening=new List<int>();for(int lane=0;lane<3;lane++){opening.Add(basis);if(!ReadyLane(n,lane))opening.Add(basis+1);}while(opening.Count<20)opening.Add(opening.Count%3==2?basis+1:basis);
 var p=level.physicsPuzzle;p.openingCats=opening.ToArray();p.cats=cats.ToArray();p.comboPotential=tier==4?3:2;p.startingBoardMergePotential=3;p.estimatedMinimumActions=6-ChainLanes(n);p.minimumMeaningfulActions=Math.Min(p.minimumMeaningfulActions,p.estimatedMinimumActions);p.chainSetupComplexity=.2f+.1f*tier;p.oneShotCompletionRisk=false;
 }
}
}





