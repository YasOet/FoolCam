using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;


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
            prevPages.Add(current);
            current = cp;
            App.Current.MainPage = current;

            Console.Write(current);
        }

        public void LoadPrev()
        {
            if(prevPages.Count <= 1) { this.BackToHome(); return; }
            current = prevPages[prevPages.Count - 1];
            prevPages.RemoveAt(prevPages.Count - 1);
            App.Current.MainPage = current;

            //await Application.Current.MainPage.DisplayAlert("Alert",current.ToString(),"Ok");
        }

        public void BackToHome()
        {
            if (prevPages.Count == 0) return;
            current = new MainPage();
            App.Current.MainPage = current;
            prevPages.Clear();
        }

        public Page getCurrentPage()
        {
            return current;
        }
    }
}
