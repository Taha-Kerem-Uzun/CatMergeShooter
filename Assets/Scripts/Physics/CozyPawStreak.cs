namespace CatMerge {
 // One charge for a successful shot, regardless of the number of merges in that shot.
 // A ready reward survives a miss. Consuming it starts a fresh, repeatable streak.
 public sealed class CozyPawStreak {
  public int Charge { get; private set; }
  public bool Resolve(bool merged) {
   if(Charge==3)return false;
   Charge=merged?Charge+1:0;
   return Charge==3;
  }
  public void Consume(){Charge=0;}
 }
}
