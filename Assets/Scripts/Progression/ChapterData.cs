using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Chapter")]
public class ChapterData:ScriptableObject {public int chapterNumber=1;public string chapterName;public int firstLevel=1,lastLevel=10;public string teachingFocus;public LevelData[] levels;}

}

