Shader "Custom/StarDome" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Background+1" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
 Pass {
  Tags { "QUEUE"="Background+1" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  SetTexture [_MainTex] { combine texture }
 }
}
}