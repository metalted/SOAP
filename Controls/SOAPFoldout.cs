using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPFoldout : SOAPControl
    {
        private string label;
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPFoldout(
            string windowId,
            string controlId,
            string label,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.label = label;
        }

        public SOAPFoldout Add(SOAPControl control)
        {
            children.Add(control);
            return this;
        }

        public override void Draw(ImGui gui)
        {
            if (!gui.BeginFoldout(label))
                return;

            gui.BeginIndent();
            foreach (var c in children)
                c.Draw(gui);
            gui.EndIndent();

            gui.EndFoldout();
        }
    }
}
