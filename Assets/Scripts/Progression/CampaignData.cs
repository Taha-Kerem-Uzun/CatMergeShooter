using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Campaign")]
public class CampaignData:ScriptableObject {public GameBalanceConfig config;public ChapterData[] chapters;public LevelData[] levels;}
}
