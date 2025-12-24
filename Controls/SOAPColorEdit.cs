using Imui.Controls;
using Imui.Core;
using UnityEngine;

namespace SOAP.Controls
{
    public class SOAPColorEdit : SOAPControl
    {
        private Color value;

        public SOAPColorEdit(string windowId, string controlId, Color initial, SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            value = initial;
        }

        public override void Draw(ImGui gui)
        {
            Color prev = value;
            value = gui.ColorEdit(value);

            if (prev != value)
                events.Emit(new SOAPEvent(windowId, ControlId, SOAPEventType.ValueChanged, value));
        }
    }
}
