using RimWorld;
using Verse;

namespace merissu
{
    public class Ability_Gotodie : Ability
    {
        private static readonly HediffDef FullPowerDef = DefDatabase<HediffDef>.GetNamed("FullPower");
        public Ability_Gotodie() : base()
        {
        }

        public Ability_Gotodie(Pawn pawn, AbilityDef def) : base(pawn, def)
        {
        }

        public override AcceptanceReport CanCast
        {
            get
            {
                Hediff fp = pawn.health.hediffSet.GetFirstHediffOfDef(FullPowerDef);

                if (fp == null || fp.Severity < 1f)
                {
                    return "符卡不足";
                }

                return base.CanCast;
            }
        }

        public override bool Activate(LocalTargetInfo target, LocalTargetInfo dest)
        {
            Hediff fp = pawn.health.hediffSet.GetFirstHediffOfDef(FullPowerDef);

            if (fp != null && fp.Severity >= 1f)
            {
                fp.Severity -= 1f;

                return base.Activate(target, dest);
            }

            return false;
        }
    }
}