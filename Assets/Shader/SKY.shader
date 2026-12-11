Shader "Custom/SkyDome" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Background+2" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
 Pass {
  Tags { "QUEUE"="Background+2" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_MainTex] { combine texture }
 }
}
}