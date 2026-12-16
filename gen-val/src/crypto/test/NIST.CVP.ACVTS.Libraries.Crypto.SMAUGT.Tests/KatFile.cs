// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NIST.CVP.ACVTS.Libraries.Crypto.Common.PQC.SMAUGT;
using NIST.CVP.ACVTS.Tests.Core;

namespace NIST.CVP.ACVTS.Libraries.Crypto.SMAUGT.Tests;

/// <summary>
/// Reads the vector files in KATFiles. Each line is one JSON object and byte strings are hex.
/// The files are written by the vector generators kept with the SMAUG-T C reference implementation,
/// which call its deterministic entry points. The official KAT files (PQCkemKAT_*.rsp) are read by
/// SmaugtOfficialKatTests.
/// </summary>
internal static class KatFile
{
    public const string KemVectors = "smaugt_kem_vectors.jsonl";
    public const string InternalVectors = "smaugt_internal_vectors.jsonl";

    public static readonly SMAUGTParameterSet[] ParameterSets =
    [
        SMAUGTParameterSet.SMAUG_T_MODE_1,
        SMAUGTParameterSet.SMAUG_T_MODE_3,
        SMAUGTParameterSet.SMAUG_T_MODE_5,
        SMAUGTParameterSet.SMAUG_T_MODE_T
    ];

    /// <summary>
    /// The case IDs ("count") each parameter set has in a file. Read checks them so that a truncated or emptied file
    /// fails the tests instead of letting the loops over its vectors pass without an assertion.
    /// </summary>
    private static readonly Dictionary<string, int[]> ExpectedCounts = new()
    {
        { InternalVectors, Enumerable.Range(0, 10).ToArray() },     // 0 to 9
        { KemVectors, Enumerable.Range(-2, 27).ToArray() }          // -2 (all zero), -1 (all 0xFF), 0 to 24
    };

    /// <summary>
    /// The vectors of one parameter set in a file
    /// </summary>
    /// <exception cref="InvalidDataException">The file does not hold each expected case ID of the parameter set exactly once</exception>
    public static List<JsonElement> Read(string fileName, SMAUGTParameterSet parameterSet)
    {
        var path = Utilities.GetConsistentTestingStartPath(typeof(KatFile), $@".\KATFiles\{fileName}");
        var mode = ModeName(parameterSet);
        var vectors = new List<JsonElement>();

        foreach (var line in File.ReadLines(path))
        {
            if (line.Length == 0)
            {
                continue;
            }

            using var document = JsonDocument.Parse(line);
            if (document.RootElement.GetProperty("mode").GetString() == mode)
            {
                vectors.Add(document.RootElement.Clone());
            }
        }

        var counts = vectors.Select(v => v.Count()).OrderBy(c => c).ToArray();
        if (!counts.SequenceEqual(ExpectedCounts[fileName]))
        {
            throw new InvalidDataException($"{fileName} for {mode} has case IDs [{string.Join(", ", counts)}], expected each of " +
                                           $"{ExpectedCounts[fileName].First()} to {ExpectedCounts[fileName].Last()} once");
        }

        return vectors;
    }

    /// <summary>
    /// The algorithm name the reference implementation uses for a parameter set
    /// </summary>
    public static string ModeName(SMAUGTParameterSet parameterSet) => parameterSet switch
    {
        SMAUGTParameterSet.SMAUG_T_MODE_1 => "smaugt_mode1",
        SMAUGTParameterSet.SMAUG_T_MODE_3 => "smaugt_mode3",
        SMAUGTParameterSet.SMAUG_T_MODE_5 => "smaugt_mode5",
        SMAUGTParameterSet.SMAUG_T_MODE_T => "smaugt_modet",
        _ => throw new ArgumentException($"Invalid {nameof(SMAUGTParameterSet)} provided")
    };

    /// <summary>
    /// The case ID of a vector
    /// </summary>
    public static int Count(this JsonElement vector) => vector.GetProperty("count").GetInt32();

    /// <summary>
    /// A boolean field of a vector
    /// </summary>
    public static bool Flag(this JsonElement vector, string name) => vector.GetProperty(name).GetBoolean();

    /// <summary>
    /// A byte string field of a vector, written as hex
    /// </summary>
    public static byte[] Bytes(this JsonElement vector, string name) => Convert.FromHexString(vector.GetProperty(name).GetString()!);

    /// <summary>
    /// 16-bit values written as little-endian pairs of bytes
    /// </summary>
    public static ushort[] UInt16(this JsonElement vector, string name)
    {
        var bytes = vector.Bytes(name);
        return Enumerable.Range(0, bytes.Length / 2).Select(i => (ushort)(bytes[2 * i] | (bytes[2 * i + 1] << 8))).ToArray();
    }

    /// <summary>
    /// Small signed values written as one two's-complement byte each
    /// </summary>
    public static short[] SignedBytes(this JsonElement vector, string name)
    {
        return vector.Bytes(name).Select(b => (short)(sbyte)b).ToArray();
    }
}
