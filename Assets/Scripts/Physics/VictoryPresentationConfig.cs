using UnityEngine;
namespace CatMerge {
[CreateAssetMenu(menuName="Cat Merge/Victory Presentation")]
public class VictoryPresentationConfig:ScriptableObject {
[Header("Optional source art; text remains a fallback") ]public Sprite levelCompleteBanner,greatBanner,perfectBanner,coinIcon,resultPanel,resultBackground,nextButton,homeButton,retryButton,pauseButton,settingsButton;
 public Sprite trophyEmpty,trophyFilled;public Color cardColor=new Color(.13f,.14f,.28f),accentColor=new Color(1,.77f,.25f),primaryColor=new Color(.44f,.86f,.69f);public float delay=.2f,panelDuration=.3f,trophyInterval=.22f,sequenceDuration=1.65f,transitionDuration=.18f;
}
}

