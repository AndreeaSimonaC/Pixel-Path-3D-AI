Shader "PixelPath/Projection" {
 SubShader {
 Tags {"Queue"="Transparent" "RenderType"="Transparent" "RenderPipeline"="UniversalPipeline"}
 Pass {
 Blend SrcAlpha One
 ZWrite Off
 Cull Off
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 struct Input { float4 vertex:POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
 struct Out {float4 pos:SV_POSITION;float height:TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(Input i){
  Out o;UNITY_SETUP_INSTANCE_ID(i);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
  o.pos=TransformObjectToHClip(i.vertex.xyz);
  o.height=saturate(1+i.vertex.y*1.52);
  return o;
 }
 half4 frag(Out i):SV_Target {return half4(.64,.015,.21,.022+.091*i.height*i.height);}
 ENDHLSL
 }
 }
}
