// SMAUG-T (KS X 3320) implementation for the NIST ACVP-Server.
//
// Written by CryptoLab Inc. (Minhyeok Kang, Seungjun Lee, Jonghyeong Lee),
// in collaboration with Seongmin Park (KISA; NIST CTG Guest Researcher).
//
// CryptoLab contributes this code to the public domain, shares it with the
// community, and agrees that NIST may modify and maintain it as needed.

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using NIST.CVP.ACVTS.Libraries.Common.ExtensionMethods;
using NIST.CVP.ACVTS.Libraries.Math;

namespace NIST.CVP.ACVTS.Libraries.Generation.SMAUG_T.KSX3320.v1_0.EncapDecap.TestCaseExpectations;

/// <summary>
/// Whether each wrong-length key of a key check group is one byte longer or one byte shorter than a valid key. Every
/// group has at least one of each, so an implementation that checks only one bound of the length cannot pass a group.
/// </summary>
public class WrongLengthDirections
{
    private readonly ConcurrentQueue<bool> _longer;

    public int Count => _longer.Count;

    /// <param name="count">The number of wrong-length keys in the group, at least 2</param>
    public WrongLengthDirections(int count)
    {
        if (count < 2)
        {
            throw new ArgumentOutOfRangeException(nameof(count), count, "A group needs at least one shorter and one longer key");
        }

        var rand = new Random800_90();
        var directions = new List<bool> { false, true };
        directions.AddRange(Enumerable.Range(0, count - 2).Select(_ => rand.GetRandomInt(0, 2) == 1));

        _longer = new ConcurrentQueue<bool>(directions.Shuffle());
    }

    /// <summary>
    /// True when the next wrong-length key should be one byte longer, false when it should be one byte shorter
    /// </summary>
    public bool GetNextIsLonger()
    {
        if (_longer.TryDequeue(out var longer))
        {
            return longer;
        }

        throw new IndexOutOfRangeException("No wrong-length directions remaining to pull");
    }
}
