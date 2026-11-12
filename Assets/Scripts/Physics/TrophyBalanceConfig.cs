using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Trophy Balance")]
public class TrophyBalanceConfig:ScriptableObject {
 public float remainingShotsWeight=.4f,scoreWeight=.25f,comboWeight=.2f,efficiencyWeight=.15f;[Range(0,1)]public float twoCupThreshold=.6f,threeCupThreshold=.85f;
 public int baseCoins=30,coinsPerCup=10,perfectCoins=25;public bool rewardReplays;
}
public static class TrophyCalculator {
 public static float Performance(TrophyBalanceConfig config,LevelData level,int shotsRemaining,int score,int highestCombo,int merges){float used=Mathf.Max(1,level.maximumShots-shotsRemaining);var p=level.physicsPuzzle;float remaining=Mathf.Clamp01(shotsRemaining/(Mathf.Max(1,level.maximumShots)*.4f)); /* saving 40% of the budget earns the full shot score */float scoreRatio=Mathf.Clamp01(score/(float)Mathf.Max(1,p.parScore));float comboRatio=Mathf.Clamp01(highestCombo/(float)Mathf.Max(1,p.parCombo));float efficiency=Mathf.Clamp01((merges/used)/(Mathf.Max(1,p.parMerges)/(float)Mathf.Max(1,p.parShots)));float sum=config.remainingShotsWeight+config.scoreWeight+config.comboWeight+config.efficiencyWeight;return sum>0?Mathf.Clamp01((remaining*config.remainingShotsWeight+scoreRatio*config.scoreWeight+comboRatio*config.comboWeight+efficiency*config.efficiencyWeight)/sum):0;}
 public static int Cups(bool win,float performance,TrophyBalanceConfig config)=>!win?0:performance>=config.threeCupThreshold?3:performance>=config.twoCupThreshold?2:1;
}
public static class PlayerCurrency {
 public static int Award(LevelData level,int cups,TrophyBalanceConfig config){int total=config.baseCoins+cups*config.coinsPerCup+(cups==3?config.perfectCoins:0);int index=level.levelNumber-1;int reward=config.rewardReplays?total:Mathf.Max(0,total-CampaignProgress.State.coinRewardsClaimed[index]);CampaignProgress.State.coinRewardsClaimed[index]=Mathf.Max(total,CampaignProgress.State.coinRewardsClaimed[index]);CampaignProgress.State.coins+=reward;return reward;}
}
}
