using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace AdoNetStoredProdecureProject
{
    public static class UIHelper
    {
        public static void SetSafeBackground(Control ctrl)
        {
            try
            {
             
                string bgPath = Path.Combine(Application.StartupPath, "hospital_background.png");
                
               
                if (!File.Exists(bgPath))
                {
                    bgPath = Path.Combine(Application.StartupPath, "..\\..\\hospital_background.png");
                }
                
               
                if (!File.Exists(bgPath))
                {
                    bgPath = Path.Combine(Application.StartupPath, "..\\..\\..\\hospital_background.png");
                }

                if (File.Exists(bgPath))
                {
                    ctrl.BackgroundImage = Image.FromFile(bgPath);
                    ctrl.BackgroundImageLayout = ImageLayout.Stretch;
                }
            }
            catch (Exception)
            {
                
            }
        }
    }
}
