using System.Collections.Generic;
using Timber_and_Stone.API;
using Timber_and_Stone.Texture;
using Timber_and_Stone.Utility;
using UnityEngine;

namespace Timber_and_Stone.Blocks
{

public class BlockScaffolding : BlockProperties
{
	private ATextureGroup tex;

	public BlockScaffolding(ushort id)
		: base(id)
	{
	}

	public override string getName()
	{
		return "Scaffolding Base";
	}

	public override bool isTransparent()
	{
		return true;
	}

	public override KeyValuePair<int, uint>[] getDrops()
	{
		return new KeyValuePair<int, uint>[1]
		{
			new KeyValuePair<int, uint>(40, 1u)
		};
	}

	public override Dictionary<Resource, ushort> getConstructingResource()
	{
		if (constructionResources == null)
		{
			constructionResources = new Dictionary<Resource, ushort>();
			constructionResources.Add(AManager<ResourceManager>.getInstance().resources[40], 1);
		}
		return constructionResources;
	}

	public override bool canUnitWalkThrough()
	{
		return true;
	}

	public override float getFlamability()
	{
		return 0.9f;
	}

	public override ATextureGroup getTextures()
	{
		if (tex == null)
		{
			tex = new TextureGroupScaffolding("vanilla/scaffolding", "scaff");
		}
		return tex;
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
		bool flag = properties3.isTransparent() && !(properties3 is BlockScaffolding);
		if (flag)
		{
			BlockRenderCords.Vertex[] array = new BlockRenderCords.Vertex[4];
			STVector texture = getTextures().GetTexture(block, BlockFaces.PositiveY);
			ref BlockRenderCords.Vertex reference = ref array[0];
			BlockRenderCords.Vertex vertex = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bL = texture.BL;
			float x = bL.x;
			Vector2 bL2 = texture.BL;
			vertex.uv0 = new Vector2(x, bL2.y);
			reference = vertex;
			ref BlockRenderCords.Vertex reference2 = ref array[1];
			BlockRenderCords.Vertex vertex2 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tL = texture.TL;
			float x2 = tL.x;
			Vector2 tL2 = texture.TL;
			vertex2.uv0 = new Vector2(x2, tL2.y);
			reference2 = vertex2;
			ref BlockRenderCords.Vertex reference3 = ref array[2];
			BlockRenderCords.Vertex vertex3 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 1f),
				normal = new Vector3(0f, 1f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tR = texture.TR;
			float x3 = tR.x;
			Vector2 tR2 = texture.TR;
			vertex3.uv0 = new Vector2(x3, tR2.y);
			reference3 = vertex3;
			ref BlockRenderCords.Vertex reference4 = ref array[3];
			BlockRenderCords.Vertex vertex4 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 1f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bR = texture.BR;
			float x4 = bR.x;
			Vector2 bR2 = texture.BR;
			vertex4.uv0 = new Vector2(x4, bR2.y);
			reference4 = vertex4;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array[0],
				v1 = array[1],
				v2 = array[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array[1],
				v1 = array[2],
				v2 = array[3]
			});
			for (int i = 0; i < array.Length; i++)
			{
				array[i].normal = -array[i].normal;
			}
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array[0],
				v1 = array[3],
				v2 = array[1]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array[1],
				v1 = array[3],
				v2 = array[2]
			});
		}
		if (properties.isTransparent())
		{
			if (!(properties is BlockScaffolding) || block.coordinate.absolute.x % 2 == 0)
			{
				BlockRenderCords.Vertex[] array2 = new BlockRenderCords.Vertex[4];
				STVector texture2 = getTextures().GetTexture(block, BlockFaces.PositiveX);
				ref BlockRenderCords.Vertex reference5 = ref array2[0];
				BlockRenderCords.Vertex vertex5 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 0f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR3 = texture2.BR;
				float x5 = bR3.x;
				Vector2 bR4 = texture2.BR;
				vertex5.uv0 = new Vector2(x5, bR4.y);
				reference5 = vertex5;
				ref BlockRenderCords.Vertex reference6 = ref array2[1];
				BlockRenderCords.Vertex vertex6 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 0f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL3 = texture2.BL;
				float x6 = bL3.x;
				Vector2 bL4 = texture2.BL;
				vertex6.uv0 = new Vector2(x6, bL4.y);
				reference6 = vertex6;
				ref BlockRenderCords.Vertex reference7 = ref array2[2];
				BlockRenderCords.Vertex vertex7 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL3 = texture2.TL;
				float x7 = tL3.x;
				Vector2 tL4 = texture2.TL;
				vertex7.uv0 = new Vector2(x7, tL4.y);
				reference7 = vertex7;
				ref BlockRenderCords.Vertex reference8 = ref array2[3];
				BlockRenderCords.Vertex vertex8 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR3 = texture2.TR;
				float x8 = tR3.x;
				Vector2 tR4 = texture2.TR;
				vertex8.uv0 = new Vector2(x8, tR4.y);
				reference8 = vertex8;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array2[0],
					v1 = array2[1],
					v2 = array2[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array2[1],
					v1 = array2[2],
					v2 = array2[3]
				});
				for (int j = 0; j < array2.Length; j++)
				{
					array2[j].normal = -array2[j].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array2[0],
					v1 = array2[3],
					v2 = array2[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array2[1],
					v1 = array2[3],
					v2 = array2[2]
				});
			}
			if (flag && !(properties is BlockScaffolding) && properties.canUnitWalkThrough() && !block.relative(1, -1, 0).properties.canUnitWalkOn())
			{
				BlockRenderCords.Vertex[] array3 = new BlockRenderCords.Vertex[4];
				STVector texture3 = getTextures().GetTexture(block, (BlockFaces)66);
				ref BlockRenderCords.Vertex reference9 = ref array3[0];
				BlockRenderCords.Vertex vertex9 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR5 = texture3.BR;
				float x9 = bR5.x;
				Vector2 bR6 = texture3.BR;
				vertex9.uv0 = new Vector2(x9, bR6.y);
				reference9 = vertex9;
				ref BlockRenderCords.Vertex reference10 = ref array3[1];
				BlockRenderCords.Vertex vertex10 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL5 = texture3.BL;
				float x10 = bL5.x;
				Vector2 bL6 = texture3.BL;
				vertex10.uv0 = new Vector2(x10, bL6.y);
				reference10 = vertex10;
				ref BlockRenderCords.Vertex reference11 = ref array3[2];
				BlockRenderCords.Vertex vertex11 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 3f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL5 = texture3.TL;
				float x11 = tL5.x;
				Vector2 tL6 = texture3.TL;
				vertex11.uv0 = new Vector2(x11, tL6.y);
				reference11 = vertex11;
				ref BlockRenderCords.Vertex reference12 = ref array3[3];
				BlockRenderCords.Vertex vertex12 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 3f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR5 = texture3.TR;
				float x12 = tR5.x;
				Vector2 tR6 = texture3.TR;
				vertex12.uv0 = new Vector2(x12, tR6.y);
				reference12 = vertex12;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array3[0],
					v1 = array3[1],
					v2 = array3[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array3[1],
					v1 = array3[2],
					v2 = array3[3]
				});
				for (int k = 0; k < array3.Length; k++)
				{
					array3[k].normal = -array3[k].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array3[0],
					v1 = array3[3],
					v2 = array3[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array3[1],
					v1 = array3[3],
					v2 = array3[2]
				});
			}
		}
		if (properties11.isTransparent() && !(properties11 is BlockScaffolding))
		{
			BlockRenderCords.Vertex[] array4 = new BlockRenderCords.Vertex[4];
			STVector texture4 = getTextures().GetTexture(block, BlockFaces.NegativeX);
			ref BlockRenderCords.Vertex reference13 = ref array4[0];
			BlockRenderCords.Vertex vertex13 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 1f),
				normal = new Vector3(1f, 0f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bR7 = texture4.BR;
			float x13 = bR7.x;
			Vector2 bR8 = texture4.BR;
			vertex13.uv0 = new Vector2(x13, bR8.y);
			reference13 = vertex13;
			ref BlockRenderCords.Vertex reference14 = ref array4[1];
			BlockRenderCords.Vertex vertex14 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(1f, 0f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bL7 = texture4.BL;
			float x14 = bL7.x;
			Vector2 bL8 = texture4.BL;
			vertex14.uv0 = new Vector2(x14, bL8.y);
			reference14 = vertex14;
			ref BlockRenderCords.Vertex reference15 = ref array4[2];
			BlockRenderCords.Vertex vertex15 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(1f, 0f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tL7 = texture4.TL;
			float x15 = tL7.x;
			Vector2 tL8 = texture4.TL;
			vertex15.uv0 = new Vector2(x15, tL8.y);
			reference15 = vertex15;
			ref BlockRenderCords.Vertex reference16 = ref array4[3];
			BlockRenderCords.Vertex vertex16 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 1f),
				normal = new Vector3(1f, 0f, 0f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tR7 = texture4.TR;
			float x16 = tR7.x;
			Vector2 tR8 = texture4.TR;
			vertex16.uv0 = new Vector2(x16, tR8.y);
			reference16 = vertex16;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array4[0],
				v1 = array4[1],
				v2 = array4[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array4[1],
				v1 = array4[2],
				v2 = array4[3]
			});
			for (int l = 0; l < array4.Length; l++)
			{
				array4[l].normal = -array4[l].normal;
			}
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array4[0],
				v1 = array4[3],
				v2 = array4[1]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array4[1],
				v1 = array4[3],
				v2 = array4[2]
			});
			if (flag && !block.relative(-1, -1, 0).properties.canUnitWalkOn())
			{
				BlockRenderCords.Vertex[] array5 = new BlockRenderCords.Vertex[4];
				STVector texture5 = getTextures().GetTexture(block, (BlockFaces)72);
				ref BlockRenderCords.Vertex reference17 = ref array5[0];
				BlockRenderCords.Vertex vertex17 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 1f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR9 = texture5.BR;
				float x17 = bR9.x;
				Vector2 bR10 = texture5.BR;
				vertex17.uv0 = new Vector2(x17, bR10.y);
				reference17 = vertex17;
				ref BlockRenderCords.Vertex reference18 = ref array5[1];
				BlockRenderCords.Vertex vertex18 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 1f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL9 = texture5.BL;
				float x18 = bL9.x;
				Vector2 bL10 = texture5.BL;
				vertex18.uv0 = new Vector2(x18, bL10.y);
				reference18 = vertex18;
				ref BlockRenderCords.Vertex reference19 = ref array5[2];
				BlockRenderCords.Vertex vertex19 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 3f, 0f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL9 = texture5.TL;
				float x19 = tL9.x;
				Vector2 tL10 = texture5.TL;
				vertex19.uv0 = new Vector2(x19, tL10.y);
				reference19 = vertex19;
				ref BlockRenderCords.Vertex reference20 = ref array5[3];
				BlockRenderCords.Vertex vertex20 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 3f, 1f),
					normal = new Vector3(1f, 0f, 0f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR9 = texture5.TR;
				float x20 = tR9.x;
				Vector2 tR10 = texture5.TR;
				vertex20.uv0 = new Vector2(x20, tR10.y);
				reference20 = vertex20;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array5[0],
					v1 = array5[1],
					v2 = array5[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array5[1],
					v1 = array5[2],
					v2 = array5[3]
				});
				for (int m = 0; m < array5.Length; m++)
				{
					array5[m].normal = -array5[m].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array5[0],
					v1 = array5[3],
					v2 = array5[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array5[1],
					v1 = array5[3],
					v2 = array5[2]
				});
			}
		}
		if (properties4.isTransparent())
		{
			if (!(properties4 is BlockScaffolding) || block.coordinate.absolute.z % 2 == 0)
			{
				BlockRenderCords.Vertex[] array6 = new BlockRenderCords.Vertex[4];
				STVector texture6 = getTextures().GetTexture(block, BlockFaces.PositiveZ);
				ref BlockRenderCords.Vertex reference21 = ref array6[0];
				BlockRenderCords.Vertex vertex21 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 0f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR11 = texture6.BR;
				float x21 = bR11.x;
				Vector2 bR12 = texture6.BR;
				vertex21.uv0 = new Vector2(x21, bR12.y);
				reference21 = vertex21;
				ref BlockRenderCords.Vertex reference22 = ref array6[1];
				BlockRenderCords.Vertex vertex22 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 0f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL11 = texture6.BL;
				float x22 = bL11.x;
				Vector2 bL12 = texture6.BL;
				vertex22.uv0 = new Vector2(x22, bL12.y);
				reference22 = vertex22;
				ref BlockRenderCords.Vertex reference23 = ref array6[2];
				BlockRenderCords.Vertex vertex23 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL11 = texture6.TL;
				float x23 = tL11.x;
				Vector2 tL12 = texture6.TL;
				vertex23.uv0 = new Vector2(x23, tL12.y);
				reference23 = vertex23;
				ref BlockRenderCords.Vertex reference24 = ref array6[3];
				BlockRenderCords.Vertex vertex24 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 1f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR11 = texture6.TR;
				float x24 = tR11.x;
				Vector2 tR12 = texture6.TR;
				vertex24.uv0 = new Vector2(x24, tR12.y);
				reference24 = vertex24;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array6[0],
					v1 = array6[1],
					v2 = array6[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array6[1],
					v1 = array6[2],
					v2 = array6[3]
				});
				for (int n = 0; n < array6.Length; n++)
				{
					array6[n].normal = -array6[n].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array6[0],
					v1 = array6[3],
					v2 = array6[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array6[1],
					v1 = array6[3],
					v2 = array6[2]
				});
			}
			if (flag && !(properties4 is BlockScaffolding) && properties4.canUnitWalkThrough() && !block.relative(0, -1, 1).properties.canUnitWalkOn())
			{
				BlockRenderCords.Vertex[] array7 = new BlockRenderCords.Vertex[4];
				STVector texture7 = getTextures().GetTexture(block, (BlockFaces)68);
				ref BlockRenderCords.Vertex reference25 = ref array7[0];
				BlockRenderCords.Vertex vertex25 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 1f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR13 = texture7.BR;
				float x25 = bR13.x;
				Vector2 bR14 = texture7.BR;
				vertex25.uv0 = new Vector2(x25, bR14.y);
				reference25 = vertex25;
				ref BlockRenderCords.Vertex reference26 = ref array7[1];
				BlockRenderCords.Vertex vertex26 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL13 = texture7.BL;
				float x26 = bL13.x;
				Vector2 bL14 = texture7.BL;
				vertex26.uv0 = new Vector2(x26, bL14.y);
				reference26 = vertex26;
				ref BlockRenderCords.Vertex reference27 = ref array7[2];
				BlockRenderCords.Vertex vertex27 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 3f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL13 = texture7.TL;
				float x27 = tL13.x;
				Vector2 tL14 = texture7.TL;
				vertex27.uv0 = new Vector2(x27, tL14.y);
				reference27 = vertex27;
				ref BlockRenderCords.Vertex reference28 = ref array7[3];
				BlockRenderCords.Vertex vertex28 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 3f, 1f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR13 = texture7.TR;
				float x28 = tR13.x;
				Vector2 tR14 = texture7.TR;
				vertex28.uv0 = new Vector2(x28, tR14.y);
				reference28 = vertex28;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array7[0],
					v1 = array7[1],
					v2 = array7[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array7[1],
					v1 = array7[2],
					v2 = array7[3]
				});
				for (int num = 0; num < array7.Length; num++)
				{
					array7[num].normal = -array7[num].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array7[0],
					v1 = array7[3],
					v2 = array7[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array7[1],
					v1 = array7[3],
					v2 = array7[2]
				});
			}
		}
		if (properties5.isTransparent() && !(properties5 is BlockScaffolding))
		{
			BlockRenderCords.Vertex[] array8 = new BlockRenderCords.Vertex[4];
			STVector texture8 = getTextures().GetTexture(block, BlockFaces.NegativeZ);
			ref BlockRenderCords.Vertex reference29 = ref array8[0];
			BlockRenderCords.Vertex vertex29 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bR15 = texture8.BR;
			float x29 = bR15.x;
			Vector2 bR16 = texture8.BR;
			vertex29.uv0 = new Vector2(x29, bR16.y);
			reference29 = vertex29;
			ref BlockRenderCords.Vertex reference30 = ref array8[1];
			BlockRenderCords.Vertex vertex30 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 0f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 bL15 = texture8.BL;
			float x30 = bL15.x;
			Vector2 bL16 = texture8.BL;
			vertex30.uv0 = new Vector2(x30, bL16.y);
			reference30 = vertex30;
			ref BlockRenderCords.Vertex reference31 = ref array8[2];
			BlockRenderCords.Vertex vertex31 = new BlockRenderCords.Vertex
			{
				position = new Vector3(1f, 1f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tL15 = texture8.TL;
			float x31 = tL15.x;
			Vector2 tL16 = texture8.TL;
			vertex31.uv0 = new Vector2(x31, tL16.y);
			reference31 = vertex31;
			ref BlockRenderCords.Vertex reference32 = ref array8[3];
			BlockRenderCords.Vertex vertex32 = new BlockRenderCords.Vertex
			{
				position = new Vector3(0f, 1f, 0f),
				normal = new Vector3(0f, 0f, 1f),
				color = new Color(1f, 1f, 1f, 1f)
			};
			Vector2 tR15 = texture8.TR;
			float x32 = tR15.x;
			Vector2 tR16 = texture8.TR;
			vertex32.uv0 = new Vector2(x32, tR16.y);
			reference32 = vertex32;
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array8[0],
				v1 = array8[1],
				v2 = array8[3]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array8[1],
				v1 = array8[2],
				v2 = array8[3]
			});
			for (int num2 = 0; num2 < array8.Length; num2++)
			{
				array8[num2].normal = -array8[num2].normal;
			}
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array8[0],
				v1 = array8[3],
				v2 = array8[1]
			});
			blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
			{
				shader = 2,
				v0 = array8[1],
				v1 = array8[3],
				v2 = array8[2]
			});
			if (flag && !block.relative(0, -1, -1).properties.canUnitWalkOn())
			{
				BlockRenderCords.Vertex[] array9 = new BlockRenderCords.Vertex[4];
				STVector texture9 = getTextures().GetTexture(block, (BlockFaces)80);
				ref BlockRenderCords.Vertex reference33 = ref array9[0];
				BlockRenderCords.Vertex vertex33 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 1f, 0f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bR17 = texture9.BR;
				float x33 = bR17.x;
				Vector2 bR18 = texture9.BR;
				vertex33.uv0 = new Vector2(x33, bR18.y);
				reference33 = vertex33;
				ref BlockRenderCords.Vertex reference34 = ref array9[1];
				BlockRenderCords.Vertex vertex34 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 1f, 0f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 bL17 = texture9.BL;
				float x34 = bL17.x;
				Vector2 bL18 = texture9.BL;
				vertex34.uv0 = new Vector2(x34, bL18.y);
				reference34 = vertex34;
				ref BlockRenderCords.Vertex reference35 = ref array9[2];
				BlockRenderCords.Vertex vertex35 = new BlockRenderCords.Vertex
				{
					position = new Vector3(1f, 3f, 0f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tL17 = texture9.TL;
				float x35 = tL17.x;
				Vector2 tL18 = texture9.TL;
				vertex35.uv0 = new Vector2(x35, tL18.y);
				reference35 = vertex35;
				ref BlockRenderCords.Vertex reference36 = ref array9[3];
				BlockRenderCords.Vertex vertex36 = new BlockRenderCords.Vertex
				{
					position = new Vector3(0f, 3f, 0f),
					normal = new Vector3(0f, 0f, 1f),
					color = new Color(1f, 1f, 1f, 1f)
				};
				Vector2 tR17 = texture9.TR;
				float x36 = tR17.x;
				Vector2 tR18 = texture9.TR;
				vertex36.uv0 = new Vector2(x36, tR18.y);
				reference36 = vertex36;
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array9[0],
					v1 = array9[1],
					v2 = array9[3]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array9[1],
					v1 = array9[2],
					v2 = array9[3]
				});
				for (int num3 = 0; num3 < array9.Length; num3++)
				{
					array9[num3].normal = -array9[num3].normal;
				}
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array9[0],
					v1 = array9[3],
					v2 = array9[1]
				});
				blockRenderCords.triangles.Add(new BlockRenderCords.Triangle
				{
					shader = 2,
					v0 = array9[1],
					v1 = array9[3],
					v2 = array9[2]
				});
			}
		}
		return blockRenderCords;
	}

	public override void getPreviewBlocks(int variationIndex, out BlockProperties[,,] blocks, out IBlockData[,,][] datas)
	{
		IBlockData[][] variations = getVariations();
		IBlockData[] array = null;
		if (variations != null)
		{
			array = getVariations()[variationIndex];
		}
		blocks = new BlockProperties[4, 5, 4];
		datas = new IBlockData[4, 5, 4][];
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				for (int k = 0; k < 4; k++)
				{
					blocks[i, k, j] = this;
					datas[i, k, j] = array;
				}
			}
		}
	}
}
}
