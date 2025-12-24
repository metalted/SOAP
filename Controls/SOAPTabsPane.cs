using System.Collections.Generic;
using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPTabsPane : SOAPControl
    {
        private List<(string label, List<SOAPControl>)> tabs = new List<(string label, List<SOAPControl>)>();

        public SOAPTabsPane(string windowId, string controlId, SOAPEventBus events)
            : base(windowId, controlId, events) { }

        public SOAPTabsPane AddTab(string label, params SOAPControl[] controls)
        {
            tabs.Add((label, new List<SOAPControl>(controls)));
            return this;
        }

        public override void Draw(ImGui gui)
        {
            var rect = gui.AddLayoutRect(gui.GetLayoutWidth(), gui.GetRowsHeightWithSpacing(4));
            gui.BeginTabsPane(rect);

            foreach (var tab in tabs)
            {
                if (gui.BeginTab(tab.label))
                {
                    foreach (var c in tab.Item2)
                        c.Draw(gui);
                    gui.EndTab();
                }
            }

            gui.EndTabsPane();
        }
    }
}
