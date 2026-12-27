Shader "SameWay/Shade" {
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass {
            ZWrite Off
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data { float4 p:POSITION; float4 c:COLOR; };
            struct Out { float4 p:SV_POSITION; float4 c:COLOR; };
            Out vert(Data v) { Out o; o.p=UnityObjectToClipPos(v.p); o.c=v.c; return o; }
            fixed4 frag(Out i):SV_Target { return i.c; }
            ENDCG
        }
    }
}
