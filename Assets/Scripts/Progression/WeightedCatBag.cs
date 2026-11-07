using System;
using System.Collections.Generic;
namespace CatMerge {
// Largest remainder with carried quotas preserves rare weights over consecutive bags.
public sealed class WeightedCatBag {
 readonly LevelSpawnProfile profile;readonly Random random;readonly List<int> bag=new List<int>();readonly double[] carry;int dry;
 public WeightedCatBag(LevelSpawnProfile p,int seed){profile=p;random=new Random(seed);carry=new double[p.weights.Length];}
 public int Next(){if(bag.Count==0)Refill();int index=bag.Count-1;if(dry>=profile.pityAfter){for(int i=index;i>=0;i--)if(profile.Useful(bag[i])){index=i;break;}}int result=bag[index];bag.RemoveAt(index);dry=profile.Useful(result)?0:dry+1;return result;}
 void Refill(){double sum=0;foreach(float w in profile.weights)sum+=Math.Max(0,w);if(sum<=0)throw new InvalidOperationException("Empty spawn pool");int[] counts=new int[carry.Length];double[] quotas=new double[carry.Length];int count=0;for(int i=0;i<counts.Length;i++){quotas[i]=Math.Max(0,profile.weights[i])/sum*profile.bagSize+carry[i];counts[i]=Math.Max(0,(int)Math.Floor(quotas[i]));count+=counts[i];}
 while(count<profile.bagSize){int best=0;for(int i=1;i<counts.Length;i++)if(quotas[i]-counts[i]>quotas[best]-counts[best])best=i;counts[best]++;count++;}while(count>profile.bagSize){int best=-1;for(int i=0;i<counts.Length;i++)if(counts[i]>0&&(best<0||quotas[i]-counts[i]<quotas[best]-counts[best]))best=i;counts[best]--;count--;}
 for(int i=0;i<counts.Length;i++){carry[i]=quotas[i]-counts[i];for(int j=0;j<counts[i];j++)bag.Add(i+1);}for(int i=bag.Count-1;i>0;i--){int j=random.Next(i+1);int temp=bag[i];bag[i]=bag[j];bag[j]=temp;}
 }
}
}
