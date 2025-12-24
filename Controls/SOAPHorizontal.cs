using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPHorizontal : SOAPControl
    {
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPHorizontal(
            string windowId,
            string controlId,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
        }

        public SOAPHorizontal Add(SOAPControl control)
        {
            children.Add(control);
            return this;
        }

        public override void Draw(ImGui gui)
        {
            gui.BeginHorizontal();
            foreach (var c in children)
                c.Draw(gui);
            gui.EndHorizontal();
        }
    }
}
