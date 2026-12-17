// This file is a part of the Ironbrew3 obfuscation software, see LICENSE for details.

namespace Ironbrew3.Core.Obfuscator.SyntaxTree.AstVmGenerator.Generators;

public class AstVmOptions
{
    public bool MangleNames { get; set; } = false;
    public bool RandomizePcValues { get; set; } = true;
    
    /// <summary>
    /// Generate more formats of instructions.
    /// </summary>
    public bool VaryInstructionFormats { get; set; } = true;

    /// <summary>
    /// Generates fake paths.
    /// </summary>
    public int FakePathChancePct { get; set; } = 31;
    /// <summary>
    /// Generates fake statements.
    /// </summary>
    public int FakeGuardChancePct { get; set; } = 31;

    public int PcMin { get; set; } = 1;
    public int PcMax { get; set; } = 999_999_999;

    /// <summary>
    /// Encodes the PC values
    /// </summary>
    public bool EncodePc { get; set; } = true;
    public int PcKeyMax { get; set; } = 999_999_999;

    /// <summary>
    /// Usage of rolling keys to create dynamic expressions that compute PC values at runtime and can be updated to change the control flow graph shape without changing the actual code.
    /// </summary>
    public bool UseRollingKeys { get; set; } = true;
    public int RollingKeyMinN { get; set; } = 2;
    public int RollingKeyMaxN { get; set; } = 5;
    public int RollingKeyMixMaxTerms { get; set; } = 2;
    public int RollingKeyMixChancePct { get; set; } = 70;
    public int RollingKeyUpdateChancePct { get; set; } = 31;
    public int RollingKeyMaxUpdatesPerSite { get; set; } = 1;
    public int RollingKeyInitMagnitude { get; set; } = 1_000_000_000;

    /// <summary>
    /// Randomize BST pivots within the gap between adjacent PCs so pivot literals don't map directly to real PC values.
    /// </summary>
    public bool GappedPivots { get; set; } = true;

    /// <summary>
    /// Wrap random dispatch nodes in always-true predicates built from rolling-key arithmetic.
    /// </summary>
    public bool EmitOpaquePredicates { get; set; } = true;

    public int OpaquePredicateChancePct { get; set; } = 10;

    /// <summary>
    /// If true the halt sentinel is randomized per build.
    /// </summary>
    public bool IsHaltSentinel { get; set; } = true;

    /// <summary>
    /// Randomize the surface shape of the dispatch loop's outer while/break wrapper between several equivalent forms.
    /// </summary>
    public bool ChangeLoopShape { get; set; } = true;

    /// <summary>
    /// If true, the `local _PC = _PCa - _PCb` snapshot's position inside the loop is randomized between top-of-iteration (classic) and bottom-of-iteration (refresh-at-end with initial declaration outside the loop).
    /// </summary>
    public bool RandomizeSnapshotPosition { get; set; } = true;

    /// <summary>
    /// If true, the PC write at the end of a tail dispatch block is moved to a random position within the block body instead of always being last.
    /// </summary>
    public bool ShufflePcWritePosition { get; set; } = true;
    
    /// <summary>
    /// Small Optimizations
    /// </summary>
    public bool OptimizeForSpeed { get; set; } = true;
    /// <summary>
    /// Max SuperOpcode length, works if OptimizeForSpeed is true.
    /// </summary>
    public int SuperOpcodeStatementThreshold { get; set; } = 5;
    public int LinearScanThreshold { get; set; } = 3;
    public int HotBlockFastLaneCount { get; set; } = 1;
}