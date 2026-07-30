namespace DRIT.Mail.Pst.BTree
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    ///     A wrapper around byte arrays that provides value equality and IComparable ordering,
    ///     enabling byte array keys to be used with the generic B-tree classes.
    /// </summary>
    internal struct ByteArrayKey : IComparable<ByteArrayKey>, IEquatable<ByteArrayKey>
    {
        private readonly byte[] _bytes;

        public ByteArrayKey(byte[] bytes)
        {
            _bytes = bytes;
        }

        public byte[] Bytes
        {
            get { return _bytes; }
        }

        public int CompareTo(ByteArrayKey other)
        {
            return CompareBytes(_bytes, other._bytes);
        }

        public bool Equals(ByteArrayKey other)
        {
            return CompareBytes(_bytes, other._bytes) == 0;
        }

        public override bool Equals(object obj)
        {
            if (obj is ByteArrayKey)
            {
                return Equals((ByteArrayKey)obj);
            }
            return false;
        }

        public override int GetHashCode()
        {
            if (_bytes == null || _bytes.Length == 0)
            {
                return 0;
            }
            int hash = 17;
            foreach (var b in _bytes)
            {
                hash = hash * 31 + b;
            }
            return hash;
        }

        public static bool operator ==(ByteArrayKey left, ByteArrayKey right)
        {
            return left.Equals(right);
        }

        public static bool operator !=(ByteArrayKey left, ByteArrayKey right)
        {
            return !left.Equals(right);
        }

        private static int CompareBytes(byte[] a, byte[] b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            int len = Math.Min(a.Length, b.Length);
            for (int i = 0; i < len; i++)
            {
                int cmp = a[i].CompareTo(b[i]);
                if (cmp != 0) return cmp;
            }
            return a.Length.CompareTo(b.Length);
        }
    }
}