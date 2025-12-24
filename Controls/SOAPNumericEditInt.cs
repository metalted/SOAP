using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOAP.Controls
{
    public class SOAPNumericEditInt : SOAPControl
    {
        private int value;
        private int min;
        private int max;

        public SOAPNumericEditInt(
            string windowId,
            string controlId,
            int initialValue,
            int min,
            int max,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            value = initialValue;
            this.min = min;
            this.max = max;
        }

        public override void Draw(ImGui gui)
        {
            int prev = value;
            gui.NumericEdit(ref value, min: min, max: max);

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
