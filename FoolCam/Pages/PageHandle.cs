using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FoolCam.Pages
{
    public class PageHandle
    {
        private Page current;
        public List<Page> prevPages = new List<Page>();

        public PageHandle()
        {
            current = App.Current.MainPage;
        }

        public void Navgiate(Page cp)
        {
            prevPages.Add(App.Current.MainPage);
            App.Current.MainPage = cp;
            current = App.Current.MainPage;
        }

        public void LoadPrev()
        {
            if (prevPages[prevPages.Count - 1] is MainPage) { this.BackToHome();  return; }
            App.Current.MainPage = prevPages[prevPages.Count - 1];
            prevPages.RemoveAt(prevPages.Count - 1);
            current = App.Current.MainPage;

        }

        public void BackToHome()
        {
            App.Current.MainPage = new MainPage();
            prevPages.Clear();
        }

        public Page getCurrentPage()
        {
            return current;
        }
    }
}
