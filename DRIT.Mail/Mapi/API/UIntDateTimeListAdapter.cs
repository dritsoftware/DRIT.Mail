namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Pst.Shared.Date;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Represents the UIntDateTimeListAdapter class.
    /// </summary>
    public class UIntDateTimeListAdapter : IList<DateTime>
    {
        private List<uint> _innerList;

        private Action<uint> _countSetterDelegate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIntDateTimeListAdapter"/> class.
        /// </summary>
        public UIntDateTimeListAdapter(List<uint> innerList, Action<uint> countSetterDelegate)
        {
            this._innerList = innerList;
            this._countSetterDelegate = countSetterDelegate;
        }

        /// <summary>
        /// Gets a value for the specified property.
        /// </summary>
        public IEnumerator<DateTime> GetEnumerator()
        {
            return
                this._innerList.Select(x => DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(x))
                    .GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        /// <summary>
        /// Adds the specified item.
        /// </summary>
        public void Add(DateTime item)
        {
            this._innerList.Add(DateTimeExtensionMethods.ConvertToMinutesSince1601(item));
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// The Clear method.
        /// </summary>
        public void Clear()
        {
            this._innerList.Clear();
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// The Contains method.
        /// </summary>
        public bool Contains(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            return this._innerList.Contains(value);
        }

        /// <summary>
        /// The CopyTo method.
        /// </summary>
        public void CopyTo(DateTime[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public bool Remove(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
            return this._innerList.Remove(value);
        }

        /// <summary>
        /// The Count method.
        /// </summary>
        public int Count
        {
            get
            {
                return this._innerList.Count;
            }
        }

        /// <summary>
        /// The IsReadOnly method.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// The IndexOf method.
        /// </summary>
        public int IndexOf(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            return this._innerList.IndexOf(value);
        }

        /// <summary>
        /// The Insert method.
        /// </summary>
        public void Insert(int index, DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            this._innerList.Insert(index, value);
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        public void RemoveAt(int index)
        {
            this._innerList.RemoveAt(index);
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// The this[int] method.
        /// </summary>
        public DateTime this[int index]
        {
            get
            {
                return DateTimeExtensionMethods.ConvertToDateTimeFromMinutesSince1601(this._innerList[index]);
            }

            set
            {
                this._innerList[index] = DateTimeExtensionMethods.ConvertToMinutesSince1601(value);
            }
        }
    }
}
