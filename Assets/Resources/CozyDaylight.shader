Shader "CatMerge/Cozy Daylight" {
 Properties {
  [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
  _Color ("Tint", Color) = (1,1,1,1)
  [HideInInspector] _RendererColor ("Renderer Color", Color) = (1,1,1,1)
  [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
  [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
  [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
  Cull Off Lighting Off ZWrite Off
  Blend One OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex SpriteVert
   #pragma fragment Daylight
   #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
   #include "UnitySprites.cginc"
   fixed4 Daylight(v2f input) : SV_Target {
    fixed4 color = SampleSpriteTexture(input.texcoord);
    half luminance = dot(color.rgb, half3(.2126,.7152,.0722));
    color.rgb = saturate(lerp(luminance.xxx,color.rgb,1.14) + (1-color.rgb)*.075);
    color *= input.color;
    color.rgb *= color.a;
    return color;
   }
   ENDCG
  }
 }
}
