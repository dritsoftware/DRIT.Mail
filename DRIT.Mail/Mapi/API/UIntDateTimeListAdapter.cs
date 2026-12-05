namespace DRIT.Mail.Mapi.API
{
    using DRIT.Mail.Pst.Shared.Date;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;

    /// <summary>
    /// Provides uint date time list adapter functionality.
    /// </summary>
    public class UIntDateTimeListAdapter : IList<DateTime>
    {
        private List<uint> _innerList;

        private Action<uint> _countSetterDelegate;

        /// <summary>
        /// Initializes a new instance of the <see cref="UIntDateTimeListAdapter"/> class.
        /// </summary>
        /// <param name="innerList">The inner list used by the operation.</param>
        /// <param name="countSetterDelegate">The count setter delegate used by the operation.</param>
        public UIntDateTimeListAdapter(List<uint> innerList, Action<uint> countSetterDelegate)
        {
            this._innerList = innerList;
            this._countSetterDelegate = countSetterDelegate;
        }

        /// <summary>
        /// Gets the enumerator.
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
        /// <param name="item">The item to process.</param>
        public void Add(DateTime item)
        {
            this._innerList.Add(DateTimeExtensionMethods.ConvertToMinutesSince1601(item));
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// Processes the clear data.
        /// </summary>
        public void Clear()
        {
            this._innerList.Clear();
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// Processes the contains data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public bool Contains(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            return this._innerList.Contains(value);
        }

        /// <summary>
        /// Copies the to.
        /// </summary>
        /// <param name="array">Specifies the array value.</param>
        /// <param name="arrayIndex">The array index.</param>
        public void CopyTo(DateTime[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public bool Remove(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
            return this._innerList.Remove(value);
        }

        /// <summary>
        /// Gets or sets the count value.
        /// </summary>
        public int Count
        {
            get
            {
                return this._innerList.Count;
            }
        }

        /// <summary>
        /// Gets a value indicating whether this object is read only.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// Processes the index of data.
        /// </summary>
        /// <param name="item">The item to process.</param>
        public int IndexOf(DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            return this._innerList.IndexOf(value);
        }

        /// <summary>
        /// Processes the insert data.
        /// </summary>
        /// <param name="index">The index within the data.</param>
        /// <param name="item">The item to process.</param>
        public void Insert(int index, DateTime item)
        {
            uint value = DateTimeExtensionMethods.ConvertToMinutesSince1601(item);
            this._innerList.Insert(index, value);
            this._countSetterDelegate(Convert.ToUInt32(this._innerList.Count));
        }

        /// <summary>
        /// Removes the specified property.
        /// </summary>
        /// <param name="index">The index within the data.</param>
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
