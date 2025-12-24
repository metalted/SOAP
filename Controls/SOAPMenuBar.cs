using System.Collections.Generic;
using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPMenuBar : SOAPControl
    {
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPMenuBar(string windowId, string controlId, SOAPEventBus events)
            : base(windowId, controlId, events) { }

        public SOAPMenuBar Add(SOAPControl c) { children.Add(c); return this; }

        public override void Draw(ImGui gui)
        {
            gui.BeginMenuBar();
            foreach (var c in children)
                c.Draw(gui);
            gui.EndMenuBar();
        }
    }
}
