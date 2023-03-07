namespace BusinessTeir.Framework.DaoTier.ListPages
{
    using System;
    using System.Collections;

    [Serializable]
    public class PageDaoImpl : PageDao
    {
        private int totalSize;
        private IList currentPageData;
        private int currentOffset;
        private int currentLength;

        public PageDaoImpl()
        {
            currentPageData = new ArrayList();
            totalSize = 0;
        }

        public PageDaoImpl(int totalSize, IList currentPageData, int currentOffset, int currentLength)
        {
            this.totalSize = totalSize;
            this.currentPageData = currentPageData;
            this.currentOffset = currentOffset;
            this.currentLength = currentLength;
        }

        public IList GetCurrentPageData()
        {
            return currentPageData;
        }

        public void SetCurrentPageData(IList list)
        {
            currentPageData = list;
        }

        public int GetTotalSize()
        {
            return totalSize;
        }

        public void SetTotalSize(int totalRecords)
        {
            totalSize = totalRecords;
        }

        public int GetCurrentLength()
        {
            return currentLength;
        }

        public void SetCurrentLength(int currentLength)
        {
            this.currentLength = currentLength;
        }

        public int GetCurrentOffset()
        {
            return currentOffset;
        }

        public void SetCurrentOffset(int currentOffset)
        {
            this.currentOffset = currentOffset;
        }
    }
}