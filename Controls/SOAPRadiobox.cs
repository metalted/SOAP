using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPRadiobox : SOAPControl
    {
        private int value;
        private string[] options;

        public SOAPRadiobox(string windowId, string controlId, string[] options, int initial, SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.options = options;
            value = initial;
        }

        public override void Draw(ImGui gui)
        {
            int prev = value;

            for (int i = 0; i < options.Length; i++)
            {
                if (gui.Radio(value == i, options[i]))
                    value = i;
            }

            if (value != prev)
                events.Emit(new SOAPEvent(windowId, ControlId, SOAPEventType.SelectionChanged, value));
        }
    }
}
