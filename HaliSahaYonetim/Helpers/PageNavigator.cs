using System.Windows.Forms;

namespace HaliSahaYonetim.Helpers
{
    /// <summary>FrmMain bu arayüzü uygular. Sayfalar FrmMain'in içerik alanında açılır.</summary>
    public interface IPageHost
    {
        void OpenPage(Form page);
        void RefreshHeader();
    }

    /// <summary>
    /// SAYFA GEÇİŞ YARDIMCISI
    /// Bir sayfa başka bir sayfayı açmak istediğinde FrmMain'i bilmeden
    /// PageNavigator.Open(new FrmReservations()) yazması yeterlidir.
    /// </summary>
    public static class PageNavigator
    {
        public static IPageHost Host { get; set; }

        public static void Open(Form page)
        {
            if (Host != null) Host.OpenPage(page);
        }

        public static void RefreshHeader()
        {
            if (Host != null) Host.RefreshHeader();
        }
    }
}
