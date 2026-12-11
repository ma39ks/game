Shader "Custom/Sun" {
Properties {
 _MainTex ("Base (RGB)", 2D) = "white" {}
 _SunColor ("Color", Color) = (0.5,0.5,0.5,0.5)
}
SubShader { 
 LOD 100
 Tags { "QUEUE"="Background+3" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
 Pass {
  Tags { "QUEUE"="Background+3" "IGNOREPROJECTOR"="True" "RenderType"="Background" }
  ZWrite Off
  Fog { Mode Off }
  Blend SrcAlpha One
  SetTexture [_MainTex] { ConstantColor [_SunColor] combine texture * constant }
 }
}
}