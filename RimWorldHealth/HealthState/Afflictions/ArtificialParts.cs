namespace ShadowOfRimWorldHealth;

public class RimArchotechEye : RimArtificialPartBase
{
    public RimArchotechEye(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Archotech eye";
        efficiency = 1.5f;
        descrition = "An installed archotech eye. It perceives\n" +
            "every type of electromagnetic radiation,\n" +
            "including radio waves, infrared, light,\n" +
            "x-rays, and gamma rays. Its visual acuity\n" +
            "is precise enough to read handwriting\n" +
            "from twenty meters away. It can emit\n" +
            "various wavelenghts of radiation like a\n" +
            "flashlight, and has an internal\n" +
            "subpersona AI which helps highlight\n" +
            "useful visual information. Its internal\n" +
            "workings are a mystery to the slugcat minds.\n\n" +
            "  - Part efficiency: 150%";
        //might need to change this to fit more with rain world
        //or at least get rid of some of the features it says it has so I don't have to add them
    }
}
public class RimBionicEye : RimArtificialPartBase
{
    public RimBionicEye(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic eye";
        efficiency = 1.25f;
        descrition = "An installed bionic eye. With its biogel\n" +
            "nerve-link, internal signal pre-processor,\n" +
            "and wide-spectrum sensors, it is better\n" +
            "then a biological eye in almost every\n" +
            "way. A lattice-dust healing system\n" +
            "allows it to recover from damage.\n\n" +
            "  - Part efficiency: 125%";
    }
}

public class RimBionicEar : RimArtificialPartBase
{
    public RimBionicEar(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic ear";
        efficiency = 1.25f;
        descrition = "An installed bionic ear. A collection of\n" +
            "invisible subdermal microphones\n" +
            "capture sound and transmit it to a biogel\n" +
            "nerve interface that links directly with the\n" +
            "auditory nerve. It's sensitive enough to\n" +
            "hear a slugcat before you see it, can't be\n" +
            "damaged by loud noise, and\n" +
            "automatically tunes itself to pick out\n" +
            "meaningful sounds in noisy\n" +
            "environments.\n\n" +
            "  - Part efficiency: 125%";
    }
}
public class RimCochlearImplant	: RimArtificialPartBase
{
    public RimCochlearImplant(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Cochlear implant\t";
        efficiency = 0.65f;
        descrition = "An installed cochlear implant. An\n" +
            "external microphone transmits a sound\n" +
            "signal to electrodes wrapped around the\n" +
            "inner ear's auditory sensing nerves. The\n" +
            "electrodes stimulate the nerves\n" +
            "according to the sound, creating a\n" +
            "sensation of hearing. It's not as good as\n" +
            "a natural ear, but it's a lot better than\n" +
            "being deaf.\n\n" +
            "  - Part efficiency: 65%";
    } //Operation to install this doesn't exist yet, forgot it existed.
}

public class RimDenture : RimArtificialPartBase
{
    public RimDenture(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Denture";
        efficiency = 0.8f;
        descrition = "An installed denture. Allows for some\n" +
            "basic functionality like eating and talking.\n\n" +
            "  - Part efficiency: 80%";
    }
}
public class RimBionicJaw : RimArtificialPartBase
{
    public RimBionicJaw(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic jaw";
        efficiency = 1.25f;
        descrition = "An installed bionic jaw. Made out of\n" +
            "biosynthetic bonem with plasteel tooth\n" +
            "replacements and a set of micro\n" +
            "servomotors for the full range of motion.\n\n" +
            "  - Part efficiency: 125%";
    }
}
public class RimBionicTongue : RimArtificialPartBase
{
    public RimBionicTongue(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic tongue";
        efficiency = 1.0f;
        descrition = "An installed bionic tongue. Made of\n" +
            "synthetic smooth-fibers and connected\n" +
            "through a neurogel interface, it can\n" +
            "match the performance of a natural\n" +
            "tongue in speaking, eating, and tasting.";
    }
}

public class RimArchotechArm : RimArtificialPartBase
{
    public RimArchotechArm(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Archotech arm";
        efficiency = 1.5f;
        descrition = "An installed archotech arm. It's strong\n" +
            "enough to crush a thick hardwood\n" +
            "branch in its hand, and precise enough\n" +
            "to write a sonnet on a grain of rice. It\n" +
            "looks and feels like natural flesh, but it's\n" +
            "harder to damage than plasteel. Even if\n" +
            "it is harmed, it repairs itself over time. Its\n" +
            "internal workings are a mystery to all\n" +
            "slugcat minds.\n\n" +
            "  - Part efficiency: 150%";
    }
}
public class RimBionicArm : RimArtificialPartBase
{
    public RimBionicArm(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic arm";
        efficiency = 1.25f;
        descrition = "An installed bionic arm. Silenced\n" +
            "mini-servos give great strength, while\n" +
            "the biogel nerve-link fives exquisite\n" +
            "control. A lattice-dust healing system\n" +
            "allows it to recover from damage. It is\n" +
            "better then a biological arm in almost\n" +
            "every way.\n\n" +
            "  - Part efficiency: 125%";
    }
}
public class RimProstheticArm : RimArtificialPartBase
{
    public RimProstheticArm(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Prosthetic arm";
        efficiency = 0.5f;
        descrition = "An installed prosthetic arm. While it\n" +
            "lacks a neural interface, its complex\n" +
            "arrangement of internal joints allows it to\n" +
            "mimic natural movement quite\n" +
            "convincingly. Still, it is inferior to a real\n" +
            "arm.\n\n" +
            "  - Part efficiency: 50%";
    }
}

public class RimWoodenHand : RimArtificialPartBase
{
    public RimWoodenHand(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Wooden hand";
        efficiency = 0.6f;
        descrition = "An installed wooden hand. Better than a\n" +
            "stump, but not by much.\n\n" +
            "  - Part efficiency: 60%";
    }
}

public class RimArchotechLeg : RimArtificialPartBase
{
    public RimArchotechLeg(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Archotech leg";
        efficiency = 1.5f;
        descrition = "An installed archotech leg. It looks and\n" +
            "feels like natural flesh, but a pair of\n" +
            "these can move the user as fast as a\n" +
            "waterfall, and it's harder to damage\n" +
            "than plasteel. Even if it is harmed, it\n" +
            "repairs itself over time. Its internal\n" +
            "workings are a mystery to all slugcat\n" +
            "minds.\n\n" +
            "  - Part efficiency: 150%";
        //Originally "waterfall" was "decent car". I could not think of a rain world alterative to a car.
    }
}
public class RimBionicLeg : RimArtificialPartBase
{
    public RimBionicLeg(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic leg";
        efficiency = 1.25f;
        descrition = "An installed bionic leg. With its biogel\n" +
            "nerve0link, powerful mini-servos, and\n" +
            "lattice-dust healing system, it is better\n" +
            "than a biological leg in almost every\n" +
            "way.\n\n" +
            "  - Part efficiency: 125%";
    }
}
public class RimProstheticLeg : RimArtificialPartBase
{
    public RimProstheticLeg(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Prosthetic leg";
        efficiency = 0.85f;
        descrition = "An installed prosthetic leg. While it lacks\n" +
            "a neural interface, its complex\n" +
            "arrangement of internal joints allows it to\n" +
            "mimic natural movements quite\n" +
            "convincingly. Still it is inferior to a real\n" +
            "leg.\n\n" +
            "  - Part efficiency: 85%";
    }
}
public class RimPegLeg : RimArtificialPartBase
{
    public RimPegLeg(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Peg leg";
        efficiency = 0.6f;
        descrition = "An installed peg leg. Allows the user to\n" +
            "walk again, albeit not very well\n\n" +
            "  - Part efficiency: 60%";
    }
}

public class RimWoodenFoot : RimArtificialPartBase
{
    public RimWoodenFoot(CreatureState state, RimBodyPart part, string nameOverride = "foot") : base(state, part)
    {
        name = "Wooden " + nameOverride;
        efficiency = 0.8f;
        descrition = "An installed wooden " + nameOverride + ". Restores\n" +
            "some stability to the user, but without\n" +
            "finer motor skills.\n\n" +
            "  - Part efficiency: 80%";
    }
}

public class RimBionicStomach : RimArtificialPartBase
{
    public RimBionicStomach(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic stomach";
        efficiency = 1.25f;
        descrition = "An installed bionic stomach. A creature\n" + //Replaced "person" with "creature"
            "with this has a much lower chance of\n" +
            "getting food poisoning, and is immune to\n" +
            "some stomach diseases. An integrated\n" +
            "lattice-dust healing system automatically\n" +
            "repairs any damage to the artificial\n" +
            "organ. It is better than a biological\n" +
            "stomach in almost every way.\n\n" +
            "  - Part efficiency: 125%";
            //"  - Prevents infection: Gut worms\n" leaving this out because this infection does not exist and might never exist
            //"  - Food posioning chance factor: x50%" there is no food poisoning in Rain World. Could have eating rotten foot cound as food half the time with this but I don't know
    }
}

public class RimBionicHeart : RimArtificialPartBase
{
    public RimBionicHeart(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic heart";
        efficiency = 1.25f;
        descrition = "An installed bionic heart. It has synthetic\n" +
            "muscle fibers for a realistic heartbeat,\n" +
            "plus a high-flow pump for rapid\n" +
            "circulation during high stress. It is better\n" +
            "than a biological heart in almost every\n" +
            "way.\n\n" +
            "  - Part efficiency: 125%";
    }
}
public class RimProstheticHeart : RimArtificialPartBase
{
    public RimProstheticHeart(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Prosthetic heart";
        efficiency = 0.8f;
        descrition = "An installed prosthetic heart. It contains\n" +
            "an electric motor that pumps blood\n" +
            "smoothly around the body. Users often\n" +
            "report feeling tired, but it's better than\n" +
            "the alternative\n\n" +
            "  - Part efficiency: 80%";
    }
}

public class RimBionicSpine : RimArtificialPartBase
{
    public RimBionicSpine(CreatureState state, RimBodyPart part) : base(state, part)
    {
        name = "Bionic spine";
        efficiency = 1.0f;
        descrition = "An installed bionic spine. A biogel nerve\n" +
            "bundle runs down an articulated plasteel\n" +
            "core, surrounded by a lattice-dust\n" +
            "healing system. It matches the\n" +
            "performance of a biological spine.";
    }
}