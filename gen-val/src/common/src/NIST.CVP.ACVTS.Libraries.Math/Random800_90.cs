using System;
using System.Collections;
using System.Numerics;
using System.Security.Cryptography;
using System.Text;

namespace NIST.CVP.ACVTS.Libraries.Math;

public class Random800_90 : IRandom800_90
{
    private static readonly RandomNumberGenerator Generator = RandomNumberGenerator.Create();
        
    [ThreadStatic] 
    private static Random _local;
        
    private const string ValidStringCharacters = " !#$%&'()*+,-./0123456789:;<=>?@ABCDEFGHIJKLMNOPQRSTUVWXYZ[]^_`abcdefghijklmnopqrstuvwxyz{|}~";
    private const string ValidAlphaCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";
        
    private static Random Randy
    {
        get
        {
            if (_local != null)
            {
                return _local;
            }
                
            // Use RandomNumberGenerator as seed material for Random
            var buffer = new byte[4];
            Generator.GetBytes(buffer);
            _local = new Random(BitConverter.ToInt32(buffer, 0));

            return _local;
        }
    }
        
    public int GetRandomInt(int minInclusive, int maxExclusive) => Randy.Next(minInclusive, maxExclusive);
    public decimal GetRandomDecimal() => (decimal) Randy.NextDouble();
    public virtual int Next() => Randy.Next();

    public virtual BitString GetRandomBitString(int length)
    {
        if (length <= 0)
        {
            return new BitString(0);
        }

        int numBytes = (length + 7) / 8;

        var randomBytes = new byte[numBytes];
        Randy.NextBytes(randomBytes);

        // Kills the right most values
        var bitArray = new BitArray(randomBytes) { Length = length };

        return new BitString(bitArray);
    }

    public BitString GetDifferentBitStringOfSameSize(BitString current)
    {
        if (current == null || current.BitLength == 0)
        {
            return null;
        }
            
        var newBitString = GetRandomBitString(current.BitLength);
        while (current.Equals(newBitString))
        {
            newBitString = GetRandomBitString(current.BitLength);
        }
            
        return newBitString;
    }
        
    public BigInteger GetRandomBigInteger(BigInteger maxInclusive)
    {
        byte[] bytes = maxInclusive.ToByteArray();
        BigInteger r;

        do
        {
            Randy.NextBytes(bytes);
            bytes[^1] &= 0x7F; // Force sign bit to positive
            r = new BigInteger(bytes);
        } 
        while (r > maxInclusive);

        return r;
    }

    public BigInteger GetRandomBigInteger(BigInteger minInclusive, BigInteger maxInclusive)
    {
        if (maxInclusive < minInclusive)
        {
            throw new Exception("Cannot have max < min");
        }

        return GetRandomBigInteger(maxInclusive - minInclusive) + minInclusive;
    }
        
    public string GetRandomAlphaCharacters(int length)
    {
        var result = "";
        for (var i = 0; i < length; i++)
        {
            result += ValidAlphaCharacters[Randy.Next(ValidAlphaCharacters.Length)];
        }

        return result;
    }
        
    public string GetRandomString(int length)
    {
        var result = new StringBuilder().Append(string.Empty);

        for (var i = 0; i < length; i++)
        {
            result.Append(ValidStringCharacters[Randy.Next(ValidStringCharacters.Length)]);
        }

        return result.ToString();
    }
        
    public void NextBytes(byte[] buffer)
    {
        Randy.NextBytes(buffer);
    }
}
