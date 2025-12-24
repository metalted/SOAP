using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPCheckbox : SOAPControl
    {
        private string label;
        private bool value;

        public SOAPCheckbox(
            string windowId,
            string controlId,
            string label,
            bool initialValue,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.label = label;
            value = initialValue;
        }

        public override void Draw(ImGui gui)
        {
            bool prev = value;
            gui.Checkbox(ref value, label);

            if (prev != value)
            {
                events.Emit(new SOAPEvent(
                    windowId,
                    ControlId,
                    SOAPEventType.ValueChanged,
                    value));
            }
        }
    }
}
