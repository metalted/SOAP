using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPVertical : SOAPControl
    {
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPVertical(
            string windowId,
            string controlId,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
        }

        public SOAPVertical Add(SOAPControl control)
        {
            children.Add(control);
            return this;
        }

        public override void Draw(ImGui gui)
        {
            gui.BeginVertical();
            foreach (var c in children)
                c.Draw(gui);
            gui.EndVertical();
        }
    }
}
