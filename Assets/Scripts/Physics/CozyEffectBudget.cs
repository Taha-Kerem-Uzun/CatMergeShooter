using UnityEngine;
namespace CatMerge {
public static class CozyEffectBudget {
 // Conservative hardware hint, not a claim about measured device FPS.
 public static bool CompactDevice=>Application.isMobilePlatform&&((SystemInfo.systemMemorySize>0&&SystemInfo.systemMemorySize<=3072)||(SystemInfo.graphicsMemorySize>0&&SystemInfo.graphicsMemorySize<=512));
 public static int ParticleLimit=>CompactDevice?320:640;
 public static int OverlayLimit=>CompactDevice?72:128;
}
}
