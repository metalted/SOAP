using Imui.Controls;
using Imui.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace SOAP.Controls
{
    public class SOAPSliderFloat : SOAPControl
    {
        private float value;
        private float min;
        private float max;

        public SOAPSliderFloat(
            string windowId,
            string controlId,
            float initialValue,
            float min,
            float max,
            SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            value = initialValue;
            this.min = min;
            this.max = max;
        }

        public override void Draw(ImGui gui)
        {
            float prev = value;
            gui.Slider(ref value, min, max);

            if (!Mathf.Approximately(prev, value))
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
