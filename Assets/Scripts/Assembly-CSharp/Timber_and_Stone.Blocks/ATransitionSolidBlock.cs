using Timber_and_Stone.API;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public abstract class ATransitionSolidBlock : BlockProperties
{
	public ATransitionSolidBlock(ushort id)
		: base(id)
	{
	}

	public override BlockRenderCords renderBlock(IBlock block, ref Transform model)
	{
		TextureManager instance = AManager<TextureManager>.getInstance();
		if (getTextures() == null)
		{
			return null;
		}
		BlockProperties properties = block.relative(1, 0, 0).properties;
		BlockProperties properties2 = block.relative(0, 1, 1).properties;
		BlockProperties properties3 = block.relative(0, 1, 0).properties;
		BlockProperties properties4 = block.relative(0, 0, 1).properties;
		BlockProperties properties5 = block.relative(0, 0, -1).properties;
		BlockProperties properties6 = block.relative(0, -1, 0).properties;
		BlockProperties properties7 = block.relative(-1, 1, 1).properties;
		BlockProperties properties8 = block.relative(-1, 1, 0).properties;
		BlockProperties properties9 = block.relative(-1, 1, -1).properties;
		BlockProperties properties10 = block.relative(-1, 0, 1).properties;
		BlockProperties properties11 = block.relative(-1, 0, 0).properties;
		BlockProperties properties12 = block.relative(-1, -1, 1).properties;
		BlockRenderCords blockRenderCords = new BlockRenderCords();
		if (properties3.isTransparent())
		{
			BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
			instance.GetTexture(block, getTextures(), (!properties2.isTransparent()) ? null : ((!(properties2 is ASlopeBlock)) ? properties4.getTextures() : properties2.getTextures()), (!properties8.isTransparent()) ? null : ((!(properties8 is ASlopeBlock)) ? properties11.getTextures() : properties8.getTextures()), (!properties7.isTransparent()) ? null : ((!(properties7 is ASlopeBlock)) ? properties10.getTextures() : properties7.getTextures()), out var o);
			STVector fakeAO = instance.GetFakeAO(block, BlockFaces.PositiveY);
			ref BlockRenderCords.Vertex reference = ref array[0];
			BlockRenderCords.Vertex vertex = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 bL = o[0].BL;
			float x = bL.x;
			Vector2 bL2 = o[0].BL;
			float y = bL2.y;
			Vector2 bL3 = o[1].BL;
			float x2 = bL3.x;
			Vector2 bL4 = o[1].BL;
			vertex.color = new Vector4(x, y, x2, bL4.y);
			Vector2 bL5 = o[2].BL;
			float x3 = bL5.x;
			Vector2 bL6 = o[2].BL;
			float y2 = bL6.y;
			Vector2 bL7 = o[3].BL;
			float x4 = bL7.x;
			Vector2 bL8 = o[3].BL;
			vertex.tangent = new Vector4(x3, y2, x4, bL8.y);
			vertex.uv0 = fakeAO.BR;
			reference = vertex;
			ref BlockRenderCords.Vertex reference2 = ref array[1];
			BlockRenderCords.Vertex vertex2 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 tL = o[0].TL;
			float x5 = tL.x;
			Vector2 tL2 = o[0].TL;
			float y3 = tL2.y;
			Vector2 tL3 = o[1].TL;
			float x6 = tL3.x;
			Vector2 tL4 = o[1].TL;
			vertex2.color = new Vector4(x5, y3, x6, tL4.y);
			Vector2 tL5 = o[2].TL;
			float x7 = tL5.x;
			Vector2 tL6 = o[2].TL;
			float y4 = tL6.y;
			Vector2 tL7 = o[3].TL;
			float x8 = tL7.x;
			Vector2 tL8 = o[3].TL;
			vertex2.tangent = new Vector4(x7, y4, x8, tL8.y);
			vertex2.uv0 = fakeAO.TR;
			reference2 = vertex2;
			ref BlockRenderCords.Vertex reference3 = ref array[2];
			BlockRenderCords.Vertex vertex3 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 tR = o[0].TR;
			float x9 = tR.x;
			Vector2 tR2 = o[0].TR;
			float y5 = tR2.y;
			Vector2 tR3 = o[1].TR;
			float x10 = tR3.x;
			Vector2 tR4 = o[1].TR;
			vertex3.color = new Vector4(x9, y5, x10, tR4.y);
			Vector2 tR5 = o[2].TR;
			float x11 = tR5.x;
			Vector2 tR6 = o[2].TR;
			float y6 = tR6.y;
			Vector2 tR7 = o[3].TR;
			float x12 = tR7.x;
			Vector2 tR8 = o[3].TR;
			vertex3.tangent = new Vector4(x11, y6, x12, tR8.y);
			vertex3.uv0 = fakeAO.TL;
			reference3 = vertex3;
			ref BlockRenderCords.Vertex reference4 = ref array[3];
			BlockRenderCords.Vertex vertex4 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 bR = o[0].BR;
			float x13 = bR.x;
			Vector2 bR2 = o[0].BR;
			float y7 = bR2.y;
			Vector2 bR3 = o[1].BR;
			float x14 = bR3.x;
			Vector2 bR4 = o[1].BR;
			vertex4.color = new Vector4(x13, y7, x14, bR4.y);
			Vector2 bR5 = o[2].BR;
			float x15 = bR5.x;
			Vector2 bR6 = o[2].BR;
			float y8 = bR6.y;
			Vector2 bR7 = o[3].BR;
			float x16 = bR7.x;
			Vector2 bR8 = o[3].BR;
			vertex4.tangent = new Vector4(x15, y8, x16, bR8.y);
			vertex4.uv0 = fakeAO.BL;
			reference4 = vertex4;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[0],
				v1 = array[1],
				v2 = array[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array[1],
				v1 = array[2],
				v2 = array[3]
			});
		}
		else
		{
			BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
			STVector texture = instance.GetTexture("unknown");
			ref BlockRenderCords.Vertex reference5 = ref array2[0];
			BlockRenderCords.Vertex vertex5 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 bR9 = texture.BR;
			float x17 = bR9.x;
			Vector2 bR10 = texture.BR;
			vertex5.color = new Vector4(x17, bR10.y, 0f, 0f);
			vertex5.tangent = new Vector4(0f, 0f, 0f, 0f);
			reference5 = vertex5;
			ref BlockRenderCords.Vertex reference6 = ref array2[1];
			BlockRenderCords.Vertex vertex6 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 tR9 = texture.TR;
			float x18 = tR9.x;
			Vector2 tR10 = texture.TR;
			vertex6.color = new Vector4(x18, tR10.y, 0f, 0f);
			vertex6.tangent = new Vector4(0f, 0f, 0f, 0f);
			reference6 = vertex6;
			ref BlockRenderCords.Vertex reference7 = ref array2[2];
			BlockRenderCords.Vertex vertex7 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 tL9 = texture.TL;
			float x19 = tL9.x;
			Vector2 tL10 = texture.TL;
			vertex7.color = new Vector4(x19, tL10.y, 0f, 0f);
			vertex7.tangent = new Vector4(0f, 0f, 0f, 0f);
			reference7 = vertex7;
			ref BlockRenderCords.Vertex reference8 = ref array2[3];
			BlockRenderCords.Vertex vertex8 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f)
			};
			Vector2 bL9 = texture.BL;
			float x20 = bL9.x;
			Vector2 bL10 = texture.BL;
			vertex8.color = new Vector4(x20, bL10.y, 0f, 0f);
			vertex8.tangent = new Vector4(0f, 0f, 0f, 0f);
			reference8 = vertex8;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[0],
				v1 = array2[1],
				v2 = array2[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array2[1],
				v1 = array2[2],
				v2 = array2[3]
			});
		}
		if (properties.isTransparent())
		{
			BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
			STVector texture2 = getTextures().GetTexture(block, BlockFaces.PositiveX);
			STVector fakeAO2 = instance.GetFakeAO(block, BlockFaces.PositiveX);
			STVector sTVector = default(STVector);
			if (properties3.getTextures().TryCast<IVerticalTransition>(out var result))
			{
				sTVector = result.GetVerticalTransition(block, BlockFaces.PositiveX);
			}
			ref BlockRenderCords.Vertex reference9 = ref array3[0];
			BlockRenderCords.Vertex vertex9 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bR11 = texture2.BR;
			float x21 = bR11.x;
			Vector2 bR12 = texture2.BR;
			float y9 = bR12.y;
			Vector2 bR13 = sTVector.BR;
			float x22 = bR13.x;
			Vector2 bR14 = sTVector.BR;
			vertex9.color = new Vector4(x21, y9, x22, bR14.y);
			vertex9.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex9.uv0 = fakeAO2.TR;
			reference9 = vertex9;
			ref BlockRenderCords.Vertex reference10 = ref array3[1];
			BlockRenderCords.Vertex vertex10 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 bL11 = texture2.BL;
			float x23 = bL11.x;
			Vector2 bL12 = texture2.BL;
			float y10 = bL12.y;
			Vector2 bL13 = sTVector.BL;
			float x24 = bL13.x;
			Vector2 bL14 = sTVector.BL;
			vertex10.color = new Vector4(x23, y10, x24, bL14.y);
			vertex10.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex10.uv0 = fakeAO2.BR;
			reference10 = vertex10;
			ref BlockRenderCords.Vertex reference11 = ref array3[2];
			BlockRenderCords.Vertex vertex11 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tL11 = texture2.TL;
			float x25 = tL11.x;
			Vector2 tL12 = texture2.TL;
			float y11 = tL12.y;
			Vector2 tL13 = sTVector.TL;
			float x26 = tL13.x;
			Vector2 tL14 = sTVector.TL;
			vertex11.color = new Vector4(x25, y11, x26, tL14.y);
			vertex11.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex11.uv0 = fakeAO2.BL;
			reference11 = vertex11;
			ref BlockRenderCords.Vertex reference12 = ref array3[3];
			BlockRenderCords.Vertex vertex12 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(1f, 0f, 0f)
			};
			Vector2 tR11 = texture2.TR;
			float x27 = tR11.x;
			Vector2 tR12 = texture2.TR;
			float y12 = tR12.y;
			Vector2 tR13 = sTVector.TR;
			float x28 = tR13.x;
			Vector2 tR14 = sTVector.TR;
			vertex12.color = new Vector4(x27, y12, x28, tR14.y);
			vertex12.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex12.uv0 = fakeAO2.TL;
			reference12 = vertex12;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array3[0],
				v1 = array3[1],
				v2 = array3[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array3[1],
				v1 = array3[2],
				v2 = array3[3]
			});
		}
		if (properties4.isTransparent())
		{
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			STVector texture3 = getTextures().GetTexture(block, BlockFaces.PositiveZ);
			STVector fakeAO3 = instance.GetFakeAO(block, BlockFaces.PositiveZ);
			STVector sTVector2 = default(STVector);
			if (properties3.getTextures().TryCast<IVerticalTransition>(out var result2))
			{
				sTVector2 = result2.GetVerticalTransition(block, BlockFaces.PositiveZ);
			}
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			BlockRenderCords.Vertex vertex13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bR15 = texture3.BR;
			float x29 = bR15.x;
			Vector2 bR16 = texture3.BR;
			float y13 = bR16.y;
			Vector2 bR17 = sTVector2.BR;
			float x30 = bR17.x;
			Vector2 bR18 = sTVector2.BR;
			vertex13.color = new Vector4(x29, y13, x30, bR18.y);
			vertex13.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex13.uv0 = fakeAO3.BR;
			reference13 = vertex13;
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			BlockRenderCords.Vertex vertex14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 bL15 = texture3.BL;
			float x31 = bL15.x;
			Vector2 bL16 = texture3.BL;
			float y14 = bL16.y;
			Vector2 bL17 = sTVector2.BL;
			float x32 = bL17.x;
			Vector2 bL18 = sTVector2.BL;
			vertex14.color = new Vector4(x31, y14, x32, bL18.y);
			vertex14.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex14.uv0 = fakeAO3.BL;
			reference14 = vertex14;
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			BlockRenderCords.Vertex vertex15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tL15 = texture3.TL;
			float x33 = tL15.x;
			Vector2 tL16 = texture3.TL;
			float y15 = tL16.y;
			Vector2 tL17 = sTVector2.TL;
			float x34 = tL17.x;
			Vector2 tL18 = sTVector2.TL;
			vertex15.color = new Vector4(x33, y15, x34, tL18.y);
			vertex15.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex15.uv0 = fakeAO3.TL;
			reference15 = vertex15;
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			BlockRenderCords.Vertex vertex16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 0f, 1f)
			};
			Vector2 tR15 = texture3.TR;
			float x35 = tR15.x;
			Vector2 tR16 = texture3.TR;
			float y16 = tR16.y;
			Vector2 tR17 = sTVector2.TR;
			float x36 = tR17.x;
			Vector2 tR18 = sTVector2.TR;
			vertex16.color = new Vector4(x35, y16, x36, tR18.y);
			vertex16.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex16.uv0 = fakeAO3.TR;
			reference16 = vertex16;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array4[0],
				v1 = array4[1],
				v2 = array4[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array4[1],
				v1 = array4[2],
				v2 = array4[3]
			});
		}
		if (properties6.isTransparent())
		{
			BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
			STVector texture4 = getTextures().GetTexture(block, BlockFaces.NegativeY);
			STVector fakeAO4 = instance.GetFakeAO(block, BlockFaces.NegativeY);
			ref BlockRenderCords.Vertex reference17 = ref array5[0];
			BlockRenderCords.Vertex vertex17 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bR19 = texture4.BR;
			float x37 = bR19.x;
			Vector2 bR20 = texture4.BR;
			vertex17.color = new Vector4(x37, bR20.y, 0f, 0f);
			vertex17.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex17.uv0 = fakeAO4.BL;
			reference17 = vertex17;
			ref BlockRenderCords.Vertex reference18 = ref array5[1];
			BlockRenderCords.Vertex vertex18 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 bL19 = texture4.BL;
			float x38 = bL19.x;
			Vector2 bL20 = texture4.BL;
			vertex18.color = new Vector4(x38, bL20.y, 0f, 0f);
			vertex18.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex18.uv0 = fakeAO4.BR;
			reference18 = vertex18;
			ref BlockRenderCords.Vertex reference19 = ref array5[2];
			BlockRenderCords.Vertex vertex19 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tL19 = texture4.TL;
			float x39 = tL19.x;
			Vector2 tL20 = texture4.TL;
			vertex19.color = new Vector4(x39, tL20.y, 0f, 0f);
			vertex19.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex19.uv0 = fakeAO4.TR;
			reference19 = vertex19;
			ref BlockRenderCords.Vertex reference20 = ref array5[3];
			BlockRenderCords.Vertex vertex20 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 1f),
				normal = new Vector3(0f, -1f, 0f)
			};
			Vector2 tR19 = texture4.TR;
			float x40 = tR19.x;
			Vector2 tR20 = texture4.TR;
			vertex20.color = new Vector4(x40, tR20.y, 0f, 0f);
			vertex20.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex20.uv0 = fakeAO4.TL;
			reference20 = vertex20;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array5[0],
				v1 = array5[2],
				v2 = array5[1]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array5[0],
				v1 = array5[3],
				v2 = array5[2]
			});
		}
		if (properties11.isTransparent())
		{
			BlockRenderCords.Vertex[] array6 = new BlockRenderCords.Vertex[4];
			STVector texture5 = getTextures().GetTexture(block, BlockFaces.NegativeX);
			STVector fakeAO5 = instance.GetFakeAO(block, BlockFaces.NegativeX);
			STVector sTVector3 = default(STVector);
			if (properties3.getTextures().TryCast<IVerticalTransition>(out var result3))
			{
				sTVector3 = result3.GetVerticalTransition(block, BlockFaces.NegativeX);
			}
			ref BlockRenderCords.Vertex reference21 = ref array6[0];
			BlockRenderCords.Vertex vertex21 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bR21 = texture5.BR;
			float x41 = bR21.x;
			Vector2 bR22 = texture5.BR;
			float y17 = bR22.y;
			Vector2 bR23 = sTVector3.BR;
			float x42 = bR23.x;
			Vector2 bR24 = sTVector3.BR;
			vertex21.color = new Vector4(x41, y17, x42, bR24.y);
			vertex21.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex21.uv0 = fakeAO5.BR;
			reference21 = vertex21;
			ref BlockRenderCords.Vertex reference22 = ref array6[1];
			BlockRenderCords.Vertex vertex22 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 bL21 = texture5.BL;
			float x43 = bL21.x;
			Vector2 bL22 = texture5.BL;
			float y18 = bL22.y;
			Vector2 bL23 = sTVector3.BL;
			float x44 = bL23.x;
			Vector2 bL24 = sTVector3.BL;
			vertex22.color = new Vector4(x43, y18, x44, bL24.y);
			vertex22.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex22.uv0 = fakeAO5.TR;
			reference22 = vertex22;
			ref BlockRenderCords.Vertex reference23 = ref array6[2];
			BlockRenderCords.Vertex vertex23 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tL21 = texture5.TL;
			float x45 = tL21.x;
			Vector2 tL22 = texture5.TL;
			float y19 = tL22.y;
			Vector2 tL23 = sTVector3.TL;
			float x46 = tL23.x;
			Vector2 tL24 = sTVector3.TL;
			vertex23.color = new Vector4(x45, y19, x46, tL24.y);
			vertex23.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex23.uv0 = fakeAO5.TL;
			reference23 = vertex23;
			ref BlockRenderCords.Vertex reference24 = ref array6[3];
			BlockRenderCords.Vertex vertex24 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(-1f, 0f, 0f)
			};
			Vector2 tR21 = texture5.TR;
			float x47 = tR21.x;
			Vector2 tR22 = texture5.TR;
			float y20 = tR22.y;
			Vector2 tR23 = sTVector3.TR;
			float x48 = tR23.x;
			Vector2 tR24 = sTVector3.TR;
			vertex24.color = new Vector4(x47, y20, x48, tR24.y);
			vertex24.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex24.uv0 = fakeAO5.BL;
			reference24 = vertex24;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[0],
				v1 = array6[1],
				v2 = array6[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array6[1],
				v1 = array6[2],
				v2 = array6[3]
			});
		}
		if (properties5.isTransparent())
		{
			BlockRenderCords.Vertex[] array7 = new BlockRenderCords.Vertex[4];
			STVector texture6 = getTextures().GetTexture(block, BlockFaces.NegativeZ);
			STVector fakeAO6 = instance.GetFakeAO(block, BlockFaces.NegativeZ);
			STVector sTVector4 = default(STVector);
			if (properties3.getTextures().TryCast<IVerticalTransition>(out var result4))
			{
				sTVector4 = result4.GetVerticalTransition(block, BlockFaces.NegativeZ);
			}
			ref BlockRenderCords.Vertex reference25 = ref array7[0];
			BlockRenderCords.Vertex vertex25 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bR25 = texture6.BR;
			float x49 = bR25.x;
			Vector2 bR26 = texture6.BR;
			float y21 = bR26.y;
			Vector2 bR27 = sTVector4.BR;
			float x50 = bR27.x;
			Vector2 bR28 = sTVector4.BR;
			vertex25.color = new Vector4(x49, y21, x50, bR28.y);
			vertex25.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex25.uv0 = fakeAO6.BL;
			reference25 = vertex25;
			ref BlockRenderCords.Vertex reference26 = ref array7[1];
			BlockRenderCords.Vertex vertex26 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 bL25 = texture6.BL;
			float x51 = bL25.x;
			Vector2 bL26 = texture6.BL;
			float y22 = bL26.y;
			Vector2 bL27 = sTVector4.BL;
			float x52 = bL27.x;
			Vector2 bL28 = sTVector4.BL;
			vertex26.color = new Vector4(x51, y22, x52, bL28.y);
			vertex26.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex26.uv0 = fakeAO6.BR;
			reference26 = vertex26;
			ref BlockRenderCords.Vertex reference27 = ref array7[2];
			BlockRenderCords.Vertex vertex27 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tL25 = texture6.TL;
			float x53 = tL25.x;
			Vector2 tL26 = texture6.TL;
			float y23 = tL26.y;
			Vector2 tL27 = sTVector4.TL;
			float x54 = tL27.x;
			Vector2 tL28 = sTVector4.TL;
			vertex27.color = new Vector4(x53, y23, x54, tL28.y);
			vertex27.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex27.uv0 = fakeAO6.TR;
			reference27 = vertex27;
			ref BlockRenderCords.Vertex reference28 = ref array7[3];
			BlockRenderCords.Vertex vertex28 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 0f, -1f)
			};
			Vector2 tR25 = texture6.TR;
			float x55 = tR25.x;
			Vector2 tR26 = texture6.TR;
			float y24 = tR26.y;
			Vector2 tR27 = sTVector4.TR;
			float x56 = tR27.x;
			Vector2 tR28 = sTVector4.TR;
			vertex28.color = new Vector4(x55, y24, x56, tR28.y);
			vertex28.tangent = new Vector4(0f, 0f, 0f, 0f);
			vertex28.uv0 = fakeAO6.TL;
			reference28 = vertex28;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array7[0],
				v1 = array7[1],
				v2 = array7[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				v0 = array7[1],
				v1 = array7[2],
				v2 = array7[3]
			});
		}
		return blockRenderCords;
	}

	public override bool canUnitWalkOn()
	{
		return true;
	}
}
}
