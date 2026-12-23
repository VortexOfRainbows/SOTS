using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SOTS.Helpers;
using SOTS.NPCs.Boss.Curse;
using SOTS.Projectiles.Pyramid;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace SOTS
{
    public static class CurseHelper
    {
        public static readonly List<CurseFoam> UniversalPlayerFoamList = [];
        public static void FoamParticleUpdate()
        {
            for (int i = UniversalPlayerFoamList.Count - 1; i >= 0; i--)
            {
                CurseFoam particle = UniversalPlayerFoamList[i];
                particle.Update(); //First update counter!
                if (!particle.active)
                {
                    int lastIndex = UniversalPlayerFoamList.Count - 1;
                    UniversalPlayerFoamList[i] = UniversalPlayerFoamList[lastIndex];
                    UniversalPlayerFoamList.RemoveAt(lastIndex);
                }
                else
                { 
					//For some reason, there has been a second update counter in here the whole time!
					//I'm pretty sure this is intentional, after looking at some of my older code, though this is still quite weird.
					//I can't imagine why I implemented it like this, but such it is, I suppose?
                    particle.Update();
                    if (!particle.active)
                    {
                        int lastIndex = UniversalPlayerFoamList.Count - 1;
                        UniversalPlayerFoamList[i] = UniversalPlayerFoamList[lastIndex];
                        UniversalPlayerFoamList.RemoveAt(lastIndex);
                    }
                    else if (!particle.HasNoMovementOwner)
                    {
                        if (particle.ParticleMovementOwner is Projectile p)
                        {
							if(p.active)
                            {
                                if (p.ModProjectile is GasBlast)
                                    particle.position += p.velocity * 0.925f;
                                else if (p.ModProjectile is Projectiles.Minions.CursedBlade)
                                    particle.position += p.velocity * 0.975f;
                                else if (p.ModProjectile is BrachialLance)
                                {
                                    particle.scale *= 1.01f;
                                    particle.position += particle.velocity * 0.975f;
                                }
                                else
                                    particle.position += particle.ParticleMovementOwner.velocity * 0.85f;
                            }
                        }
                        else
                        {
                            particle.position += particle.ParticleMovementOwner.velocity * 0.85f;
                        }
                    }
                }
            }
            //foamParticleCounter++;
            //if (foamParticleCounter >= 1200)
            //{
            //	foamParticleCounter = 0;
            //	ResetFoamLists();
            //}
        }
        public static void DrawPlayerFoam(SpriteBatch spriteBatch)
		{
			int startAt = 2;
			if (SOTS.Config.lowFidelityMode)
				startAt = 1;
			for(int i = startAt; i >= 0; --i)
				DrawFoam(UniversalPlayerFoamList, i, spriteBatch);
		}
		public static void DrawFoam(List<CurseFoam> dustList, int layer, SpriteBatch spriteBatch)
		{
			Texture2D texture = (Texture2D)ModContent.Request<Texture2D>("SOTS/Assets/PlayerCurseFoam");
			Vector2 drawOrigin = new(texture.Width / 2, texture.Height / 6);
			for (int i = 0; i < dustList.Count; i++)
			{
				int shade = 255 - (int)(dustList[i].counter * 4f);
				if (shade < 0)
					shade = 0;
				Color color = new(shade + dustList[i].dustColorVariation, shade - dustList[i].dustColorVariation, shade - dustList[i].dustColorVariation);
				if (layer != 1 || !SOTS.Config.lowFidelityMode)
					color = Lighting.GetColor((int)dustList[i].position.X / 16, (int)dustList[i].position.Y / 16, color);
				float reduction = shade / 255f;
				if (layer == 2)
				{
					Color first = new((int)(111 * reduction), (int)(80 * reduction), (int)(154 * reduction));
					Color second = new((int)(76 * reduction), (int)(58 * reduction), (int)(101 * reduction));
					color = Color.Lerp(first, second, 0.5f + 0.5f * (float)Math.Sin(MathHelper.ToRadians(ColorHelper.SoulColorCounter * 2)));
				}
				Vector2 drawPos = dustList[i].position - Main.screenPosition;
				Rectangle frame = new(0, texture.Height / 3 * layer, texture.Width, texture.Width);
				float scale = layer == 0 ? 1.5f : 2.0f;
				spriteBatch.Draw(texture, drawPos + new Vector2(0, 0), frame, color, dustList[i].rotation, drawOrigin, dustList[i].scale * scale, SpriteEffects.None, 0);
			}
		}
		public class ColoredFireParticle
		{
			public Color color;
			public Vector2 position;
			public Vector2 velocity;
			public float rotation;
			public float nextRotation;
			public float mult;
			public ColoredFireParticle()
			{
				position = Vector2.Zero;
				velocity = Vector2.Zero;
				rotation = 0;
				nextRotation = 0;
				scale = 1;
				mult = Main.rand.NextFloat(0.9f, 1.1f);
			}
			public ColoredFireParticle(Vector2 position, Vector2 velocity, float rotation, float nextRotation, float scale, Color color)
			{
				this.position = position;
				this.velocity = velocity;
				this.rotation = rotation;
				this.nextRotation = nextRotation;
				this.scale = scale;
				this.color = color;
				mult = Main.rand.NextFloat(0.9f, 1.1f);
			}
			public float counter = 0;
			public float scale;
			public bool active = true;
			public void Update()
			{
				counter++;
				float veloMult = 0.6f + 0.4f * counter / 15f;
				if (veloMult > 1)
					veloMult = 1f;
				position += velocity * veloMult;
				for (int i = 0; i < 1 + (int)(Main.rand.NextFloat(1f) * mult); i++)
				{
					velocity.Y *= 0.98f;
					velocity.X *= 0.98f;
					scale *= 0.95f;
				}
				if (counter < 31f)
					rotation += nextRotation / 30f;
				if (scale <= 0.05f)
					active = false;
			}
		}
	}
	public static class ParticleHelper
    {
        public static Texture2D WaterParticleTexture;
        public static Texture2D WaterParticleOutline;
        public static List<WaterParticle> waterParticles;
		public static int MemoryCounter = 0;
		public static void Load()
		{
			waterParticles = new List<WaterParticle>();
			WaterParticleTexture = ModContent.Request<Texture2D>("SOTS/Assets/WaterParticle", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
            WaterParticleOutline = ModContent.Request<Texture2D>("SOTS/Assets/WaterParticleOutline", ReLogic.Content.AssetRequestMode.ImmediateLoad).Value;
        }
        public static void ReInstantiateList()
        {
            List<WaterParticle> temp = new List<WaterParticle>();
            for (int i = 0; i < waterParticles.Count; i++)
            {
                if (waterParticles[i].active && waterParticles[i] != null)
                    temp.Add(waterParticles[i]);
            }
            waterParticles = new List<WaterParticle>();
            for (int i = 0; i < temp.Count; i++)
            {
                waterParticles.Add(temp[i]);
            }
        }
        public static void Update()
		{
            for (int i = 0; i < waterParticles.Count; i++)
            {
                WaterParticle particle = waterParticles[i];
                particle.Update();
                if (!particle.active)
                {
                    waterParticles.RemoveAt(i);
                    i--;
                }
            }
            MemoryCounter++;
            if (MemoryCounter >= 900)
            {
                MemoryCounter = 0;
                ReInstantiateList();
            }
        }
		public static void DrawWaterParticles(bool outline = false)
        {
            if (waterParticles == null)
				return;
			Vector2 origin = new Vector2(16, 16);
			for(int i = 0; i < waterParticles.Count; i++)
			{
				WaterParticle particle = waterParticles[i];
				if(particle.active)
				{
					if(outline)
					{
						for(int k = 0; k < 4; k++)
                        {
                            Vector2 circular = new Vector2(3f * particle.scale * 0.5f, 0).RotatedBy(MathHelper.PiOver2 * k);
                            Main.spriteBatch.Draw(WaterParticleOutline, particle.position - Main.screenPosition + circular, null, Color.White, 0f, origin, particle.scale * 0.5f, SpriteEffects.None, 0f);
                        }
                    }
                    else
                        Main.spriteBatch.Draw(WaterParticleTexture, particle.position - Main.screenPosition, null, Color.White, 0f, origin, particle.scale * 0.5f, SpriteEffects.None, 0f);
                }
			}
		}
    }
    public class WaterParticle
    {
		public static void NewWaterParticle(Vector2 position, Vector2 velocity, float scale)
		{
			if (Main.netMode == NetmodeID.Server)
				return;
			ParticleHelper.waterParticles.Add(new WaterParticle(position, velocity, scale));
		}
        public Vector2 position;
        public Vector2 velocity;
        public WaterParticle(Vector2 position, Vector2 velocity, float scale)
        {
            this.position = position;
            this.velocity = velocity;
            this.scale = scale;
        }
        public float counter = 0;
        public float scale;
        public bool active = true;
        public void Update()
        {
            counter++;
            float veloMult = 1f;
            position += velocity * veloMult;
            velocity *= 1.0f - 0.025f * scale - 0.06f;
            scale *= 0.9535f;
            scale -= 0.0175f;
            if (scale <= 0.00f)
                active = false;
        }
    }
}