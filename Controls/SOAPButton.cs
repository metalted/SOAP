using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPButton : SOAPControl
    {
        private string label;

        public SOAPButton(
            string windowId,
            string controlId,
            string label,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.label = label;
        }

        public override void Draw(ImGui gui)
        {
            if (gui.Button(label))
            {
                events.Emit(new SOAPEvent(
                    windowId,
                    ControlId,
                    SOAPEventType.Click,
                    null));
            }
        }
    }
}
