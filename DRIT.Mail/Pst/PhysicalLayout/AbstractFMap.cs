using System.Collections.Generic;
using System.IO;
using DRIT.Mail.Pst.PhysicalLayout.Header;

namespace DRIT.Mail.Pst.PhysicalLayout
{
    internal class FMap
    {
        private IHeader _header;

        private AllocatorConfiguration _allocatorConfiguration;

        protected List<AbstractFMapPage> _pages;

        private IAllocatorFactory _allocatorFactory;

        internal FMap(IHeader header, AllocatorConfiguration allocatorConfiguration, IAllocatorFactory allocatorFactory)
        {
            _header = header;
            _allocatorConfiguration = allocatorConfiguration;
            _pages = new List<AbstractFMapPage>();
            _allocatorFactory = allocatorFactory;
        }

        public int HeaderFMapByteCoverage
        {
            get
            {
                return _header.FreeMapEntries.Length * _allocatorConfiguration.AMapPageConfiguration.ByteCoverage;
            }
        }

        public List<AbstractFMapPage> Pages
        {
            get
            {
                return _pages;
            }
        }

        private int PageDataSize
        {
            get { return _allocatorConfiguration.PstSettings.PageSize; }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        /// <remarks>
        ///     The HEADER contains an initial FMap, which is only 128 bytes, and which covers the first 32 megabytes of data.
        /// </remarks>
        public byte GetLongestNumberOfFreeSlots(int pageIndex)
        {
            if (pageIndex < 128)
            {
                return _header.FreeMapEntries[pageIndex];
            }
            int fmapPageIndex = (pageIndex - 128) / PageDataSize;
            int relativePageIndex = (pageIndex - 128) % PageDataSize;
            return Pages[fmapPageIndex].GetLongestNumberOfFreeSlots(relativePageIndex);
        }

        public void SetLongestNumberOfFreeSlots(int pageIndex, byte longestNumberOfFreeSlots)
        {
            if (pageIndex < 128)
            {
                _header.FreeMapEntries[pageIndex] = longestNumberOfFreeSlots;
            }
            else
            {
                int fmapPageIndex = (pageIndex - 128) / PageDataSize;
                int relativePageIndex = (pageIndex - 128) % PageDataSize;

                if (Pages.Count - 1 < fmapPageIndex)
                {
                    for (int i = Pages.Count - 1; i < fmapPageIndex; i++)
                    {
                        Pages.Add(_allocatorFactory.CreateFMapPage());
                    }
                }

                Pages[fmapPageIndex].SetLongestNumberOfFreeSlots(relativePageIndex, longestNumberOfFreeSlots);
            }
        }

        /// <summary>
        ///     Reads all available FMap pages.
        /// </summary>
        /// <param name="stream"></param>
        public void ReadAllPages(Stream stream)
        {
            if (stream.Length < HeaderFMapByteCoverage)
            {
                return;
            }

            stream.Position = HeaderFMapByteCoverage;

            var reader = new BinaryReader(stream);

            while (stream.Position < stream.Length)
            {
                var fmapPage = _allocatorFactory.CreateFMapPage();
                fmapPage.Read(reader);
                Pages.Add(fmapPage);
                stream.Position += PageDataSize * _allocatorConfiguration.AMapPageConfiguration.ByteCoverage;
            }
        }

        public void WriteAllPages(Stream stream)
        {
            var writer = new BinaryWriter(stream);

            int pageIndex = 0;
            foreach (var unicodeFMapPage in Pages)
            {
                if (pageIndex == 0)
                {
                    stream.Position = HeaderFMapByteCoverage;
                }
                else
                {
                    stream.Position += PageDataSize * _allocatorConfiguration.AMapPageConfiguration.ByteCoverage;
                }

                unicodeFMapPage.Write(writer);

                pageIndex++;
            }
        }
    }
}
