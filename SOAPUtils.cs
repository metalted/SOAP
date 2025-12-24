using System;
using MoonSharp.Interpreter;
using UnityEngine;
using SOAP.Controls;

namespace SOAP
{
    public static class SOAPUtils
    {
        // ==================================================
        // Entry point
        // ==================================================
        public static SOAPWindow BuildWindowFromTable(Table windowTable, SOAPEventBus eventBus)
        {
            if (windowTable == null) throw new ArgumentNullException(nameof(windowTable));
            if (eventBus == null) throw new ArgumentNullException(nameof(eventBus));

            string windowId = RequireString(windowTable, "id");
            string title = RequireString(windowTable, "title");

            var window = new SOAPWindow(windowId, title);

            var controlsDyn = windowTable.Get("controls");
            if (controlsDyn.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP window '{windowId}': 'controls' must be a table");

            foreach (var dv in controlsDyn.Table.Values)
            {
                if (dv.Type != DataType.Table)
                    throw new ScriptRuntimeException($"SOAP window '{windowId}': each control entry must be a table");

                window.Add(BuildControlFromTable(windowId, dv.Table, eventBus));
            }

            return window;
        }

        // ==================================================
        // Control factory
        // ==================================================
        public static SOAPControl BuildControlFromTable(string windowId, Table controlTable, SOAPEventBus eventBus)
        {
            if (string.IsNullOrEmpty(windowId)) throw new ArgumentException("windowId is null/empty", nameof(windowId));
            if (controlTable == null) throw new ArgumentNullException(nameof(controlTable));
            if (eventBus == null) throw new ArgumentNullException(nameof(eventBus));

            string type = RequireString(controlTable, "type");
            string controlId = RequireString(controlTable, "id");

            switch (type)
            {
                case "separator":
                    return new SOAPSeparator(windowId, controlId, eventBus, OptionalString(controlTable, "label", null)
                );

                // ----------------------------
                // Basic
                // ----------------------------
                case "text":
                    return new SOAPText(windowId, controlId, RequireString(controlTable, "value"), eventBus);

                case "button":
                    return new SOAPButton(windowId, controlId, RequireString(controlTable, "label"), eventBus);

                case "checkbox":
                    return new SOAPCheckbox(windowId, controlId, RequireString(controlTable, "label"), RequireBool(controlTable, "value"), eventBus);

                case "slider":
                    return new SOAPSliderFloat(windowId, controlId,
                        RequireFloat(controlTable, "value"),
                        RequireFloat(controlTable, "min"),
                        RequireFloat(controlTable, "max"),
                        eventBus);

                case "numeric":
                    return new SOAPNumericEditInt(windowId, controlId,
                        RequireInt(controlTable, "value"),
                        RequireInt(controlTable, "min"),
                        RequireInt(controlTable, "max"),
                        eventBus);

                case "dropdown":
                    return BuildDropdown(windowId, controlId, controlTable, eventBus);

                case "radiobox":
                    return BuildRadiobox(windowId, controlId, controlTable, eventBus);

                case "vector":
                    return BuildVector(windowId, controlId, controlTable, eventBus);

                // ----------------------------
                // Color
                // ----------------------------

                case "coloredit":
                    return new SOAPColorEdit(windowId, controlId,
                        RequireColor(controlTable, "value"),
                        eventBus);

                // ----------------------------
                // Menus / Popups / Tooltips
                // ----------------------------
                case "menubar":
                    return BuildMenuBar(windowId, controlId, controlTable, eventBus);

                case "menu":
                    return BuildMenu(windowId, controlId, controlTable, eventBus);

                // ----------------------------
                // Layout / Containers
                // ----------------------------
                case "horizontal":
                    return BuildHorizontal(windowId, controlId, controlTable, eventBus);

                case "vertical":
                    return BuildVertical(windowId, controlId, controlTable, eventBus);

                case "grid":
                    return BuildGrid(windowId, controlId, controlTable, eventBus);

                case "list":
                    return BuildList(windowId, controlId, controlTable, eventBus);

                case "foldout":
                    return BuildFoldout(windowId, controlId, controlTable, eventBus);

                case "tree":
                    return BuildTree(windowId, controlId, controlTable, eventBus);

                case "tabs":
                case "tabspane":
                    return BuildTabsPane(windowId, controlId, controlTable, eventBus);

                case "table":
                    return BuildTable(windowId, controlId, controlTable, eventBus);

                default:
                    throw new ScriptRuntimeException($"SOAP control '{windowId}:{controlId}': unknown type '{type}'");
            }
        }

        // ==================================================
        // Builders - leaf controls
        // ==================================================
        private static SOAPControl BuildDropdown(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var optionsTable = RequireTable(table, "options");
            int initial = OptionalInt(table, "value", -1);

            string[] options = RequireStringArray(optionsTable, $"SOAP dropdown '{windowId}:{controlId}' options");

            string defaultLabel = null;
            var def = table.Get("default");
            if (def.Type == DataType.String) defaultLabel = def.String;
            else if (!def.IsNil())
                throw new ScriptRuntimeException($"SOAP dropdown '{windowId}:{controlId}': 'default' must be a string or nil");

            return new SOAPDropdown(windowId, controlId, options, initial, eventBus, defaultLabel);
        }

        private static SOAPControl BuildRadiobox(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var optionsTable = RequireTable(table, "options");
            int initial = OptionalInt(table, "value", 0);
            string[] options = RequireStringArray(optionsTable, $"SOAP radiobox '{windowId}:{controlId}' options");

            return new SOAPRadiobox(windowId, controlId, options, initial, eventBus);
        }

        private static SOAPControl BuildVector(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            int components = OptionalInt(table, "components", 3);
            if (components < 2 || components > 4)
                throw new ScriptRuntimeException($"SOAP vector '{windowId}:{controlId}': 'components' must be 2, 3, or 4");

            Vector4 v = RequireVector4(table, "value");
            return new SOAPVector(windowId, controlId, v, components, eventBus);
        }

        // ==================================================
        // Builders - composites / containers
        // ==================================================
        private static SOAPControl BuildHorizontal(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var children = RequireTable(table, "children");
            var layout = new SOAPHorizontal(windowId, controlId, eventBus);

            foreach (var v in children.Values)
                layout.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return layout;
        }

        private static SOAPControl BuildVertical(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var children = RequireTable(table, "children");
            var layout = new SOAPVertical(windowId, controlId, eventBus);

            foreach (var v in children.Values)
                layout.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return layout;
        }

        private static SOAPControl BuildFoldout(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            string label = RequireString(table, "label");
            var children = RequireTable(table, "children");

            var foldout = new SOAPFoldout(windowId, controlId, label, eventBus);
            foreach (var v in children.Values)
                foldout.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return foldout;
        }

        private static SOAPControl BuildTree(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            string label = RequireString(table, "label");
            var children = RequireTable(table, "children");

            var tree = new SOAPTree(windowId, controlId, label, eventBus);
            foreach (var v in children.Values)
                tree.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return tree;
        }

        private static SOAPControl BuildGrid(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            int columns = RequireInt(table, "columns");
            if (columns <= 0) throw new ScriptRuntimeException($"SOAP grid '{windowId}:{controlId}': 'columns' must be > 0");

            var children = RequireTable(table, "children");
            var grid = new SOAPGrid(windowId, controlId, columns, eventBus);

            foreach (var v in children.Values)
                grid.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return grid;
        }

        private static SOAPControl BuildList(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var children = RequireTable(table, "children");
            var list = new SOAPList(windowId, controlId, eventBus);

            foreach (var v in children.Values)
                list.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return list;
        }

        private static SOAPControl BuildTabsPane(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var tabsTable = RequireTable(table, "tabs");
            var pane = new SOAPTabsPane(windowId, controlId, eventBus);

            foreach (var dv in tabsTable.Values)
            {
                if (dv.Type != DataType.Table)
                    throw new ScriptRuntimeException($"SOAP tabs '{windowId}:{controlId}': each entry in 'tabs' must be a table");

                var tab = dv.Table;

                string label = RequireString(tab, "label");
                var children = RequireTable(tab, "children");

                var controls = new System.Collections.Generic.List<SOAPControl>(children.Length);
                foreach (var child in children.Values)
                    controls.Add(BuildChild(windowId, child, eventBus, $"{windowId}:{controlId}.{label}.children"));

                pane.AddTab(label, controls.ToArray());
            }

            return pane;
        }

        private static SOAPControl BuildTable(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            int columns = RequireInt(table, "columns");
            if (columns <= 0) throw new ScriptRuntimeException($"SOAP table '{windowId}:{controlId}': 'columns' must be > 0");

            // Accept either 'cells' or 'children' for convenience
            Table cells;
            var cellsDyn = table.Get("cells");
            if (cellsDyn.Type == DataType.Table) cells = cellsDyn.Table;
            else cells = RequireTable(table, "children");

            var t = new SOAPTable(windowId, controlId, columns, eventBus);

            foreach (var v in cells.Values)
                t.AddCell(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.cells"));

            return t;
        }

        private static SOAPControl BuildMenuBar(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            var children = RequireTable(table, "children");
            var bar = new SOAPMenuBar(windowId, controlId, eventBus);

            foreach (var v in children.Values)
                bar.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return bar;
        }

        private static SOAPControl BuildMenu(string windowId, string controlId, Table table, SOAPEventBus eventBus)
        {
            string label = RequireString(table, "label");
            var children = RequireTable(table, "children");

            var menu = new SOAPMenu(windowId, controlId, label, eventBus);
            foreach (var v in children.Values)
                menu.Add(BuildChild(windowId, v, eventBus, $"{windowId}:{controlId}.children"));

            return menu;
        }

        // ==================================================
        // Child builder w/ checks
        // ==================================================
        private static SOAPControl BuildChild(string windowId, DynValue dv, SOAPEventBus eventBus, string path)
        {
            if (dv.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP: '{path}' entries must be tables");

            return BuildControlFromTable(windowId, dv.Table, eventBus);
        }

        // ==================================================
        // Validation helpers
        // ==================================================
        private static string RequireString(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.String)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a string");
            return v.String;
        }

        private static bool RequireBool(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Boolean)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a boolean");
            return v.Boolean;
        }

        private static int RequireInt(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Number)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a number");
            return (int)v.Number;
        }

        private static float RequireFloat(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Number)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a number");
            return (float)v.Number;
        }

        private static Table RequireTable(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a table");
            return v.Table;
        }

        private static int OptionalInt(Table t, string key, int defaultValue)
        {
            var v = t.Get(key);
            if (v.Type == DataType.Number) return (int)v.Number;
            if (v.IsNil()) return defaultValue;
            throw new ScriptRuntimeException($"SOAP: '{key}' must be a number or nil");
        }

        private static Vector2 OptionalVector2(Table t, string key, Vector2 defaultValue)
        {
            var v = t.Get(key);
            if (v.IsNil()) return defaultValue;
            if (v.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a table or nil");
            return ReadVector2(v.Table, key);
        }
        private static string OptionalString(Table t, string key, string defaultValue)
        {
            var v = t.Get(key);
            if (v.Type == DataType.String) return v.String;
            if (v.IsNil()) return defaultValue;
            throw new ScriptRuntimeException($"SOAP: '{key}' must be a string or nil");
        }

        private static Vector4 RequireVector4(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a table");
            return ReadVector4(v.Table, key);
        }

        private static Color RequireColor(Table t, string key)
        {
            var v = t.Get(key);
            if (v.Type != DataType.Table)
                throw new ScriptRuntimeException($"SOAP: '{key}' must be a table (r,g,b,a)");
            return ReadColor(v.Table, key);
        }

        private static T RequireUserData<T>(Table t, string key, string err) where T : class
        {
            var v = t.Get(key);
            if (v.Type != DataType.UserData)
                throw new ScriptRuntimeException(err);

            var obj = v.UserData.Object as T;
            if (obj == null)
                throw new ScriptRuntimeException(err);

            return obj;
        }

        private static string[] RequireStringArray(Table arr, string errContext)
        {
            var result = new string[arr.Length];
            for (int i = 0; i < result.Length; i++)
            {
                var dv = arr.Get(i + 1);
                if (dv.Type != DataType.String)
                    throw new ScriptRuntimeException($"{errContext}: entries must be strings");
                result[i] = dv.String;
            }
            return result;
        }

        private static Vector2 ReadVector2(Table t, string errKey)
        {
            float x = ReadNumber2(t, "x", null, 1, 0);
            float y = ReadNumber2(t, "y", null, 2, 0);
            return new Vector2(x, y);
        }

        private static Vector4 ReadVector4(Table t, string errKey)
        {
            float x = ReadNumber2(t, "x", null, 1, 0);
            float y = ReadNumber2(t, "y", null, 2, 0);
            float z = ReadNumber2(t, "z", null, 3, 0);
            float w = ReadNumber2(t, "w", null, 4, 0);
            return new Vector4(x, y, z, w);
        }

        private static Color ReadColor(Table t, string errKey)
        {
            float r = ReadNumber2(t, "r", null, 1, 1);
            float g = ReadNumber2(t, "g", null, 2, 1);
            float b = ReadNumber2(t, "b", null, 3, 1);
            float a = ReadNumber2(t, "a", null, 4, 1);

            // Allow 0..255 too
            if (r > 1f || g > 1f || b > 1f || a > 1f)
            {
                r /= 255f; g /= 255f; b /= 255f; a /= 255f;
            }

            return new Color(r, g, b, a);
        }

        private static float ReadNumber2(Table t, string keyA, string keyB, int index, float defaultValue)
        {
            DynValue v;

            if (!string.IsNullOrEmpty(keyA))
            {
                v = t.Get(keyA);
                if (v.Type == DataType.Number) return (float)v.Number;
            }

            if (!string.IsNullOrEmpty(keyB))
            {
                v = t.Get(keyB);
                if (v.Type == DataType.Number) return (float)v.Number;
            }

            v = t.Get(index);
            if (v.Type == DataType.Number) return (float)v.Number;

            if (v.IsNil()) return defaultValue;

            throw new ScriptRuntimeException("SOAP: expected a number");
        }
    }
}
