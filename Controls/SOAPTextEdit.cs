using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPTextEdit : SOAPControl
    {
        private string value;
        private bool multiline;
        private string hint;

        public SOAPTextEdit(
            string windowId,
            string controlId,
            string initialValue,
            SOAPEventBus events,
            bool multiline = false,
            string hint = null)
            : base(windowId, controlId, events)
        {
            value = initialValue;
            this.multiline = multiline;
            this.hint = hint;
        }

        public override void Draw(ImGui gui)
        {
            string prev = value;

            if (hint != null)
                gui.TextEdit(ref value, hint: hint, multiline: multiline);
            else
                gui.TextEdit(ref value, multiline: multiline);

            if (!ReferenceEquals(prev, value))
            {
                events.Emit(new SOAPEvent(
                    windowId,
                    ControlId,
                    SOAPEventType.TextChanged,
                    value));
            }
        }
    }
}
