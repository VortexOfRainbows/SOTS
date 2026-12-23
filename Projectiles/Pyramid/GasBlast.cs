using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ID;
using SOTS.NPCs.Boss.Curse;

namespace SOTS.Projectiles.Pyramid
{    
    public class GasBlast : ModProjectile 
    {	          
        public override void SetDefaults()
        {
			Projectile.width = 12;
			Projectile.height = 34;
			Projectile.friendly = true;
			Projectile.timeLeft = 80;
			Projectile.hostile = false;
			Projectile.alpha = 255;
			Projectile.penetrate = -1;
			Projectile.netImportant = true;
			Projectile.tileCollide = false;
			Projectile.hide = true;
			Projectile.DamageType = DamageClass.Magic;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = 80 * (Projectile.extraUpdates + 1); //nerf immunity ignoring to make it less overpowered on single target
		}
		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			Player player = Main.player[Projectile.owner];
			target.immune[player.whoAmI] = 0;
		}
		public override void ModifyDamageHitbox(ref Rectangle hitbox)
        {
			int width = (int)(20f * Projectile.scale);
			hitbox = new Rectangle((int)Projectile.Center.X - width / 2, (int)Projectile.Center.Y - width / 2, width, width);
		}
		bool runOnce = true;
		float Direction1 = 0;
		float Direction2 = 0;
        public override bool ShouldUpdatePosition()
        {
            return false;
        }
        public override bool PreDraw(ref Color lightColor)
        {
            return false;
        }
        public override bool PreAI()
		{
			if (runOnce)
			{
				SOTSUtils.PlaySound(SoundID.Item62, (int)Projectile.Center.X, (int)Projectile.Center.Y, 0.7f, 0.4f);
				Direction1 = Projectile.ai[1];
				Direction2 = Direction1;
				runOnce = false;
			}
			float veloMult = 1.01f;
			float rotateMod = 0.9f;
			Vector2 temp = Projectile.velocity;
			Projectile.velocity = Collision.TileCollision(Projectile.Center - new Vector2(4, 4), Projectile.velocity, 8, 8, true, true);
			Projectile.Center += Projectile.velocity;
			if (Projectile.velocity != temp)
			{
				if (Projectile.velocity.X != temp.X)
					Projectile.velocity.X = -temp.X;
				if (Projectile.velocity.Y != temp.Y)
					Projectile.velocity.Y = -temp.Y;
				Direction2 = -Direction2;
			}
			Projectile.velocity *= veloMult;
			Projectile.velocity = Projectile.velocity.RotatedBy(MathHelper.ToRadians(rotateMod * Direction2));
			return base.PreAI();
        }
        public override void OnKill(int timeLeft)
		{
			if(Main.netMode != NetmodeID.Server)
            {
                for (int j = 0; j < 24; j++)
                {
                    Vector2 rotational = new Vector2(0, -Main.rand.NextFloat(0.75f, 2f)).RotatedBy(MathHelper.ToRadians(Main.rand.NextFloat(360f))) + Projectile.velocity * 0.5f;
                    CurseHelper.UniversalPlayerFoamList.Add(new CurseFoam(Projectile.Center, rotational, 1.15f, null));
                }
            }
			//Terraria.Audio.SoundEngine.PlaySound(SoundID.Item, (int)Projectile.Center.X, (int)Projectile.Center.Y, 62, 0.9f, 0.45f);
		}
        public override void AI()
		{
			if (Main.netMode != NetmodeID.Server)
            {
                PharaohsCurse.SpawnPassiveDust(Terraria.GameContent.TextureAssets.Projectile[Projectile.type].Value, Projectile, Projectile.Center, 1.0f * Projectile.scale, CurseHelper.UniversalPlayerFoamList, 0.12f, 4, 27, Projectile.velocity.ToRotation() + MathHelper.ToRadians(90));
                for (float i = 0; i < 1; i += 0.2f)
                    CurseHelper.UniversalPlayerFoamList.Add(new CurseFoam(Projectile.Center - Projectile.velocity * i, new Vector2(Main.rand.NextFloat(-0.15f, 0.15f), Main.rand.NextFloat(-0.15f, 0.15f)), 0.45f, null));
            }
			Projectile.scale *= 0.995f; 
		}
	}
}
		