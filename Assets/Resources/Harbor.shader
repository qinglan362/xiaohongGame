Shader "SameWay/Harbor" {
 Properties {
   _Tone ("Scene light", Color) = (1,1,1,1)
   _Sea ("Near water", Color) = (.36,.734,.765,1)
   _Tide ("Far water", Color) = (.789,.922,.867,1)
 }
 SubShader {
   Tags { "RenderType"="Opaque" "Queue"="Geometry" }
   Pass {
     Cull Off
     CGPROGRAM
     #pragma vertex vert
     #pragma fragment frag
     #include "UnityCG.cginc"
     fixed4 _Tone, _Sea, _Tide;
     struct MeshData { float4 vertex:POSITION; float4 color:COLOR; };
     struct ScreenData { float4 pos:SV_POSITION; float4 color:COLOR; float3 world:TEXCOORD0; };
     ScreenData vert(MeshData v) {
        ScreenData o;
        o.pos=UnityObjectToClipPos(v.vertex);
        o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
        o.color=v.color;
        return o;
     }
     fixed4 frag(ScreenData i):SV_Target {
        float3 c=i.color.rgb;
        if (i.color.a<0.1) {
            float2 p=i.world.xz;
            float t=_Time.y*.64;
            float wave=sin(p.y*18.5+sin(p.x*2.1+t)*1.4+t+sin(p.y*3.1));
            float wave2=cos(7.1*p.x+sin(4.1*p.y+t)+t*.55);
            float shine=smoothstep(.965,.996,wave)*smoothstep(.78,.98,wave2);
            float h=i.pos.y/_ScreenParams.y;
            c=lerp(_Sea.rgb,_Tide.rgb,h);
            c+=.025*wave+.013*wave2+shine*.28;
        } else c*=lerp(_Tone.rgb,float3(1,1,1),smoothstep(.75,.99,c.r)*smoothstep(.65,.95,c.g)*.55);
        return float4(c,1);
     }
     ENDCG
   }
 }
}
