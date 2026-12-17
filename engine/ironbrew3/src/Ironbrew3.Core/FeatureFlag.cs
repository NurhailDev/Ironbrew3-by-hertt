// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details. 
namespace Ironbrew3.Core;

public static class FeatureFlag
{
    private static readonly Dictionary<Feature, bool> Flags = new()
    {
        /* Free Version */
        { Feature.INCLUDE_WATERMARK, true },
        { Feature.FREE_VERSION_GENERATES_DEAD_VIRTUALS, true },
        { Feature.FREE_VERSION_GENERATES_SUPEROPERATORS, true },
        { Feature.FREE_VERSION_GENERATES_POLYMORPHICS, true },
        { Feature.FREE_VERSION_MODULIZE, true }, // good stuff
        { Feature.FREE_VERSION_FORNLOOP_MUTATE, false },
        
        { Feature.XOR_AND_WRAP_STRINGS, true },
        { Feature.PUSH_NUMBERS_INSIDE_VARARG, true },
        
        { Feature.FREE_VERSION_GENERATES_STATE_MACHINE_CFO, false }, // breaks for some scripts atm
        { Feature.FREE_VERSION_GENERATES_CFO, false }, // same for this (check basic.lua in validation)
        
        /* Debugging */
        { Feature.IGNORE_MINIFY_STEP, false },
        { Feature.GENERATE_STRING_INSTEAD_OF_NUMBER_INDEX, false } // TODO Make sure its false
    };

    public static bool IsEnabled(Feature feature) => Flags[feature];
}

public enum Feature
{
    /* Free Version */
    INCLUDE_WATERMARK,
    FREE_VERSION_GENERATES_DEAD_VIRTUALS, /* Generates dead virtuals */
    FREE_VERSION_GENERATES_SUPEROPERATORS, /* Generate Super Operators */
    FREE_VERSION_GENERATES_POLYMORPHICS, /* Generate Polymorphic Opcodes */
    FREE_VERSION_MODULIZE,
    FREE_VERSION_FORNLOOP_MUTATE,
    XOR_AND_WRAP_STRINGS,
    PUSH_NUMBERS_INSIDE_VARARG,
    FREE_VERSION_GENERATES_STATE_MACHINE_CFO,
    FREE_VERSION_GENERATES_CFO,
    
    /* Debugging */
    IGNORE_MINIFY_STEP,
    GENERATE_STRING_INSTEAD_OF_NUMBER_INDEX /* In IdentifierRewriter.cs for indices that are randomised it replaces them with their name in the source */
}