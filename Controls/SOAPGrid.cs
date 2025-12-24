using System.Collections.Generic;
using Imui.Controls;
using Imui.Core;

namespace SOAP.Controls
{
    public class SOAPGrid : SOAPControl
    {
        private int columns;
        private List<SOAPControl> children = new List<SOAPControl>();

        public SOAPGrid(string windowId, string controlId, int columns, SOAPEventBus events)
            : base(windowId, controlId, events)
        {
            this.columns = columns;
        }

        public SOAPGrid Add(SOAPControl c) { children.Add(c); return this; }

        public override void Draw(ImGui gui)
        {
            gui.BeginTable(columns);

            int col = 0;
            gui.TableNextRow();

            foreach (var c in children)
            {
                if (col == columns)
                {
                    col = 0;
                    gui.TableNextRow();
                }

                gui.TableNextColumn();
                c.Draw(gui);
                col++;
            }

            gui.EndTable();
        }
    }
}
