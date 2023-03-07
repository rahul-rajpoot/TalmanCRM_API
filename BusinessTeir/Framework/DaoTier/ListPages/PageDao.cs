namespace BusinessTeir.Framework.DaoTier.ListPages
{
    using System.Collections;

    public interface PageDao
    {
        IList GetCurrentPageData();

        int GetTotalSize();

        int GetCurrentLength();

        int GetCurrentOffset();
    }
}
