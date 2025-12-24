using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPText : SOAPControl
    {
        private string text;

        public SOAPText(
            string windowId,
            string controlId,
            string text,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.text = text;
        }

        public override void Draw(ImGui gui)
        {
            gui.Text(text);
        }
    }
}
