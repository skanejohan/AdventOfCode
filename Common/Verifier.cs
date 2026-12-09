using System;

namespace AdventOfCode.Common
{
    class VerifierException(string s) : Exception(s)
    {
    }

    internal static class Verifier
    {
        public static void Verify(int expected, int actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }

        public static void Verify((long, long) expected, (long, long) actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }

        public static void Verify(long expected, long actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }

        public static void Verify(ulong expected, ulong actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }

        public static void Verify(System.Numerics.BigInteger expected, System.Numerics.BigInteger actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }
        
        public static void Verify(string expected, string actual, string at)
        {
            if (expected != actual)
            {
                throw new VerifierException($"Expected {expected} but was {actual} at {at}");
            }
        }
    }
}
