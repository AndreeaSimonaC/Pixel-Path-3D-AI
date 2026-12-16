Shader "PixelPath/Glove" {
 Properties { _Color("Color", Color)=(1,1,1,1) }
 SubShader {
  Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
  Pass {
   HLSLPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma multi_compile_instancing
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
   CBUFFER_START(UnityPerMaterial)
   half4 _Color;
   CBUFFER_END
   struct In { float4 position:POSITION; float3 normal:NORMAL;half4 color:COLOR; UNITY_VERTEX_INPUT_INSTANCE_ID };
   struct Out { float4 position:SV_POSITION; half intensity:TEXCOORD0;half4 color:COLOR; UNITY_VERTEX_OUTPUT_STEREO };
   Out vert(In v) {
    Out o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
    o.position=TransformObjectToHClip(v.position.xyz);
    float3 n=TransformObjectToWorldNormal(v.normal);
    o.color=v.color;
    o.intensity=.51+.66*saturate(dot(n,normalize(float3(-.4,.85,-.55))));
    return o;
   }
   half4 frag(Out i):SV_Target { return half4(i.color.rgb*i.intensity,1); }
   ENDHLSL
  }
 }
}


