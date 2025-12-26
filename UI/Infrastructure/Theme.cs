using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UI.Infrastructure
{
    public static class Theme
    {
        public static class Colors
        {
            public static readonly Color Button = Color.FromArgb(52, 152, 219);
            public static readonly Color Accent = Color.FromArgb(231, 76, 60);

            public static readonly Color Background= Color.FromArgb(245, 246, 250);

            public static readonly Color TextMain = Color.FromArgb(44, 62, 80);
            public static readonly Color TextSecondary = Color.Gray;
            public static readonly Color TextOnDark = Color.White;

            public static readonly Color Border = Color.FromArgb(220, 221, 225);
        }

        public static class Fonts
        {
            private static readonly string _fontFamily = "Segoe UI";

            public static readonly Font Header = new Font(_fontFamily, 14, FontStyle.Bold);
            public static readonly Font SubHeader = new Font(_fontFamily, 12, FontStyle.Bold);
            public static readonly Font Body = new Font(_fontFamily, 10, FontStyle.Regular);
            public static readonly Font Small = new Font(_fontFamily, 9, FontStyle.Regular);
        }

    }
}
