using System.Windows;
using System.Windows.Media;

namespace OptionsLibrary
{
    public class OptionEventArgs : EventArgs
    {
        public int TaillePolice
        { get; set; }

        public Color BackgroundColor
        { get; set; }

        public OptionEventArgs(int t, Color c)
        {
            TaillePolice = t;
            BackgroundColor = c;
        }
    }
}
