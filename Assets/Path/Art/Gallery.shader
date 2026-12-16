Shader "PixelPath/Gallery" {
 Properties { _Light("Key strength", Range(0,2))=1 }
 SubShader {
 Tags { "RenderPipeline"="UniversalPipeline" }
 Pass {
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma multi_compile_instancing
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 CBUFFER_START(UnityPerMaterial)
 float _Light;
 CBUFFER_END
 struct In {float4 pos:POSITION;float3 n:NORMAL;half4 col:COLOR;float2 mode:TEXCOORD0; UNITY_VERTEX_INPUT_INSTANCE_ID};
 struct Out {float4 pos:SV_POSITION;float3 p:TEXCOORD0;half3 n:TEXCOORD1;half4 col:COLOR;float mode:TEXCOORD2; UNITY_VERTEX_OUTPUT_STEREO};
 Out vert(In v){
 Out o; UNITY_SETUP_INSTANCE_ID(v);UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
 o.pos=TransformObjectToHClip(v.pos.xyz);o.p=TransformObjectToWorld(v.pos.xyz);
 o.n=TransformObjectToWorldNormal(v.n);o.col=v.col;o.mode=v.mode.x;return o;
 }
 half4 frag(Out i):SV_Target {
 UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
 float3 p=i.p; half3 n=normalize(i.n); float r=length(p.xz);
 half3 c=i.col.rgb;
 half3 toLight=normalize(float3(-.25,3.55,-.86)-p);
 half3 view=normalize(GetWorldSpaceViewDir(p));
 float key=saturate(dot(n,toLight)); float glint=pow(saturate(dot(normalize(toLight+view),n)),24);
 float mode=round(i.mode);
 if(mode==26){
  float falloff=saturate(p.y*.275);
  float glow=exp(-abs(p.y-2.85)*1.6);
  c*=.39+falloff*.95+glow*.52+(.3*n.x+.25*n.z);
  c+=half3(.053,.074,.086)*glow*pow(saturate(-n.z),4);
  c+=half3(.008,.08,.019)*exp(-14*min(abs(p.y-.07),abs(p.y-3.54)));
 }else if(mode==27){
  c*=.38+1.6*exp(-r*.5);
  c+=half3(.037,.045,.054)*glint;
  c+=half3(.13,.006,.056)*exp(-abs(r-.99)*7);
  c+=half3(.013,.085,.016)*exp(-abs(r-3.64)*10);
 }else if(mode>=14&&mode<=17)c*=1.6;
 else {
  c*=.29+.79*key+.22*saturate(dot(n,normalize(half3(.8,.3,-1))));
  c+=glint*.13+half3(.03,.055,.07)*pow(1-saturate(dot(n,view)),4);
  if(r<1.04&&p.y<.34){
   float channel=abs(frac((p.y-.058)/.094+.5)-.5);
   c+=float3(.34,.002,.12)*exp(-channel*7);
   if(p.y>.30)c+=float3(.004,.07,.11)*exp(-abs(r-.74)*26);
  }
  if(r>2&&r<3.6)c+=half3(.084,.001,.031)*exp(-min(abs(p.y-.97),abs(p.y-2.14))*22);
 }
 return half4(c*_Light,1);
 }
 ENDHLSL
 }
 }
}
