using System.Collections.Generic;
using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPTree : SOAPControl
    {
        private string label;
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPTree(string windowId, string controlId, string label, SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.label = label;
        }

        public SOAPTree Add(SOAPControl c) { children.Add(c); return this; }

        public override void Draw(ImGui gui)
        {
            if (!gui.BeginTreeNode(label))
                return;

            foreach (var c in children)
                c.Draw(gui);

            gui.EndTreeNode();
        }
    }
}
