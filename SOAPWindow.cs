using Imui.Controls;
using Imui.Core;
using SOAP.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP
{
    public class SOAPWindow
    {
        public string WindowId { get; }
        public string Title { get; }
        public bool Open = true;

        private readonly List<SOAPControl> controls = new List<SOAPControl>();

        public SOAPWindow(string windowId, string title)
        {
            WindowId = windowId;
            Title = title;
        }

        public SOAPWindow Add(SOAPControl control)
        {
            controls.Add(control);
            return this;
        }

        public void Draw(ImGui gui)
        {
            if (!Open)
                return;

            if (!gui.BeginWindow(Title, ref Open))
                return;

            foreach (var c in controls)
                c.Draw(gui);

            gui.EndWindow();
        }
    }
}
